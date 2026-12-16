using Npgsql;
using System.Data;
using System.Diagnostics;
using System.Threading.Channels;

const string cs="Host=127.0.0.1;Username=worker;Database=postgres;Pooling=false;Command Timeout=8";
await using var admin=new NpgsqlConnection(cs);
await admin.OpenAsync();
string stage=args.Single();
Console.WriteLine($"{stage} pid={Environment.ProcessId} backend={admin.ProcessID} runtime={Environment.Version}");
static void Assert(bool ok,string name)
{
    if(!ok) throw new Exception(name);
    Console.WriteLine("PASS "+name);
}
static NpgsqlCommand Sql(NpgsqlConnection c,string sql,params object[] values)
{
    var cmd=new NpgsqlCommand(sql,c);
    foreach(var v in values) cmd.Parameters.AddWithValue(v);
    return cmd;
}
async Task<long> Count(string sql)=>Convert.ToInt64(await Sql(admin,sql).ExecuteScalarAsync());
async Task<long> Apply(NpgsqlConnection c,int tenant,string op,int amount,Func<Task>? hold=null)
{
    await using var tx=await c.BeginTransactionAsync(IsolationLevel.ReadCommitted);
    var created=await Sql(c,"INSERT INTO receipts(tenant,op,amount) VALUES($1,$2,$3) ON CONFLICT(tenant,op) DO NOTHING RETURNING result",tenant,op,amount).ExecuteScalarAsync();
    if(created is not long id)
    {
        var replay=await Sql(c,"SELECT result FROM receipts WHERE tenant=$1 AND op=$2 AND amount=$3",tenant,op,amount).ExecuteScalarAsync();
        if(replay is not long existing) throw new InvalidOperationException("key reused with different input");
        await tx.CommitAsync();
        return existing;
    }
    await Sql(c,"INSERT INTO ledger VALUES($1,$2)",id,amount).ExecuteNonQueryAsync();
    if(hold!=null) await hold();
    await Sql(c,"INSERT INTO outbox(id,amount) VALUES($1,$2)",id,amount).ExecuteNonQueryAsync();
    if(stage=="before") Environment.Exit(81);
    await tx.CommitAsync();
    if(stage=="after") Environment.Exit(82);
    return id;
}
async Task<bool> Receive(string consumer,long id,int amount)
{
    await using var c=new NpgsqlConnection(cs);
    await c.OpenAsync();
    await using var tx=await c.BeginTransactionAsync();
    var inserted=await Sql(c,"INSERT INTO inbox VALUES($1,$2) ON CONFLICT DO NOTHING",consumer,id).ExecuteNonQueryAsync();
    if(inserted==1)
        await Sql(c,"INSERT INTO totals VALUES($1,$2) ON CONFLICT(consumer) DO UPDATE SET amount=totals.amount+excluded.amount",consumer,amount).ExecuteNonQueryAsync();
    await tx.CommitAsync();
    return inserted==1;
}
if(stage=="before" || stage=="after")
{
    if(stage=="after") Assert(await Count("SELECT (SELECT count(*) FROM receipts)+(SELECT count(*) FROM ledger)+(SELECT count(*) FROM outbox)")==0,"rollback of all three writes");
    await Apply(admin,1,"first",7);
    throw new Exception("missing cut");
}
long original=await Count("SELECT result FROM receipts WHERE tenant=1 AND op='first'");
Assert(original>0,"committed result survives restart");
if(stage=="replay")
{
    Assert(await Apply(admin,1,"first",7)==original,"same result after lost reply");
    try{await Apply(admin,1,"first",8);throw new Exception("conflicting payload accepted");}
    catch(InvalidOperationException e) when(e.Message=="key reused with different input"){Console.WriteLine("PASS conflicting payload rejected");}
    Assert(await Apply(admin,2,"first",7)!=original,"distinct tenant scope");
    var entered=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
    var release=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
    await using var c1=new NpgsqlConnection(cs);
    await using var c2=new NpgsqlConnection(cs);
    await c1.OpenAsync();await c2.OpenAsync();
    var first=Apply(c1,1,"race",11,()=>{entered.SetResult();return release.Task.WaitAsync(TimeSpan.FromSeconds(6));});
    await entered.Task.WaitAsync(TimeSpan.FromSeconds(4));
    var second=Apply(c2,1,"race",11);
    var timer=Stopwatch.StartNew();
    bool blocked=false;
    try
    {
        while(timer.ElapsedMilliseconds<3000)
        {
            if(await Count($"SELECT count(*) FROM unnest(pg_blocking_pids({c2.ProcessID})) pid WHERE pid={c1.ProcessID}")==1){blocked=true;break;}
            await Task.Delay(10);
        }
    }
    finally{release.SetResult();}
    var ids=await Task.WhenAll(first,second);
    Assert(blocked && ids[0]==ids[1],"observed competing transactions, one result");
    Assert(await Count("SELECT sum(amount) FROM ledger")==25 && await Count("SELECT count(*) FROM outbox")==3,"three effects and three durable events");
}
else if(stage=="delivered" || stage=="recover")
{
    var items=new List<(long Id,int Amount)>();
    await using(var rows=await Sql(admin,"SELECT id,amount FROM outbox WHERE NOT sent ORDER BY id").ExecuteReaderAsync())
        while(await rows.ReadAsync()) items.Add((rows.GetInt64(0),rows.GetInt32(1)));
    Assert(items.Count==3 && items[0].Id==original,"unsent outbox batch visible");
    int duplicates=0;
    foreach(var item in items)
    {
        bool applied=await Receive("projection",item.Id,item.Amount);
        if(stage=="delivered")
        {
            Assert(applied,"consumer committed before sender acknowledgement");
            Environment.Exit(83);
        }
        if(!applied) duplicates++;
        await Sql(admin,"UPDATE outbox SET sent=true WHERE id=$1",item.Id).ExecuteNonQueryAsync();
    }
    Assert(duplicates==1 && await Count("SELECT sum(amount) FROM totals")==25 && await Count("SELECT count(*) FROM inbox")==3,"one redelivery, no double effect");
    Assert(await Count("SELECT count(*) FROM outbox WHERE NOT sent")==0,"backlog drained");
    Assert(await Receive("another",original,7),"inbox keyed by consumer");
    await Policy.Run();
}
else if(stage is "unknown" or "pending" or "compensated" or "reconcile")
{
    if(stage=="unknown")
    {
        await using var tx=await admin.BeginTransactionAsync();
        await Sql(admin,"INSERT INTO reservations VALUES('job',3,'held')").ExecuteNonQueryAsync();
        await Sql(admin,"UPDATE capacity SET available=available-3 WHERE id=1").ExecuteNonQueryAsync();
        await tx.CommitAsync();
        // Independent later change. A snapshot restore would undo this change.
        await Sql(admin,"UPDATE capacity SET available=available-2 WHERE id=1").ExecuteNonQueryAsync();
        await Sql(admin,"INSERT INTO provider_calls VALUES('job','unknown')").ExecuteNonQueryAsync();
        Environment.Exit(85);
    }
    if(stage=="compensated")
        await Sql(admin,"UPDATE provider_calls SET outcome='refused' WHERE op='job' AND outcome='unknown'").ExecuteNonQueryAsync();
    var changed=await Sql(admin,"""
        WITH released AS (
          UPDATE reservations SET state='released' WHERE op='job' AND state='held'
          AND EXISTS(SELECT FROM provider_calls WHERE op='job' AND outcome='refused') RETURNING units
        )
        UPDATE capacity SET available=available+released.units FROM released WHERE id=1
        """).ExecuteNonQueryAsync();
    Assert(await Count("SELECT count(*) FROM provider_calls WHERE op='job'")==1,"one simulated external submission");
    if(stage=="pending")
    {
        Assert(changed==0 && await Count("SELECT available FROM capacity WHERE id=1")==5 &&
            await Count("SELECT count(*) FROM reservations WHERE op='job' AND state='held'")==1,
            "unknown outcome retains reservation after restart");
        return;
    }
    Assert(changed==(stage=="compensated"?1:0) && await Count("SELECT available FROM capacity WHERE id=1")==8,
        "compensation preserves unrelated update, affected="+changed);
    if(stage=="compensated") Environment.Exit(84);
}
else throw new Exception(stage);
