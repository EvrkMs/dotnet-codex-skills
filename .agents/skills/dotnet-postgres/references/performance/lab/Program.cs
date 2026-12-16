using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Data;
using System.Diagnostics;
using NpgsqlTypes;

const string cs="Host=127.0.0.1;Database=postgres;Username=bench;Command Timeout=15;Pooling=false";
static NpgsqlConnection Open(){var c=new NpgsqlConnection(cs);c.Open();return c;}
using var a=Open(); using var b=Open(); using var observer=Open();
Console.WriteLine($"runtime={Environment.Version} EF={typeof(DbContext).Assembly.GetName().Version} Npgsql={typeof(NpgsqlConnection).Assembly.GetName().Version} backends={a.ProcessID},{b.ProcessID}");
static NpgsqlCommand Q(NpgsqlConnection c,string sql)=>new(sql,c);
static long Num(NpgsqlConnection c,string sql)=>Convert.ToInt64(Q(c,sql).ExecuteScalar());
static int Exec(NpgsqlConnection c,string sql)=>Q(c,sql).ExecuteNonQuery();
static void Check(bool success,string msg){if(!success)throw new Exception(msg);Console.WriteLine("PASS "+msg);}
foreach(var reverse in new[]{false,true})
{
    var first=reverse?b:a;var second=reverse?a:b;
    using var t1=first.BeginTransaction();using var t2=second.BeginTransaction();
    var before=Num(first,"SELECT version FROM orders WHERE id=1");
    Check(Num(second,"SELECT version FROM orders WHERE id=1")==before,"shared initial version "+before);
    string change=$"UPDATE orders SET version=version+1 WHERE id=1 AND version={before}";
    if(Exec(first,change)!=1) throw new Exception();
    var loser=Q(second,change).ExecuteNonQueryAsync();
    var sw=Stopwatch.StartNew();
    bool blocked=false;
    while(sw.ElapsedMilliseconds<4000)
        if(Num(observer,$"SELECT count(*) FROM unnest(pg_blocking_pids({second.ProcessID})) p WHERE p={first.ProcessID}")==1){blocked=true; break;}
    t1.Commit();
    int affected=loser.GetAwaiter().GetResult();
    t2.Commit();
    Check(blocked && affected==0 && Num(observer,"SELECT version FROM orders WHERE id=1")==before+1,$"lock witnessed winner={first.ProcessID} loser={second.ProcessID} stale update=0");
}
using(var tx=a.BeginTransaction(IsolationLevel.RepeatableRead))
{
    var old=Num(a,"SELECT version FROM orders WHERE id=1");
    Exec(b,"UPDATE orders SET version=version+1 WHERE id=1");
    Check(Num(a,"SELECT version FROM orders WHERE id=1")==old,"repeatable read keeps snapshot");
    try{Exec(a,"UPDATE orders SET version=version+1 WHERE id=1");throw new Exception("expected serialization failure");}
    catch(PostgresException e) when(e.SqlState=="40001"){Console.WriteLine("PASS SQLSTATE 40001");}
    tx.Rollback();
}
using(var tx=a.BeginTransaction(IsolationLevel.RepeatableRead))
{
    Check(Num(a,"SELECT sum(rev) FROM edits")==0,"old snapshot");
    Exec(b,"UPDATE edits SET rev=1");
    Exec(b,"VACUUM (ANALYZE) edits");
    var dead=Num(b,"SELECT dead_tuple_count FROM public.pgstattuple('edits'::regclass)");
    Check(Num(a,"SELECT sum(rev) FROM edits")==0 && Num(b,"SELECT sum(rev) FROM edits")==5000,"vacuum preserves visible versions, dead_tuple_count during="+dead);
    tx.Commit();
}
var prior=Num(b,"SELECT dead_tuple_count FROM public.pgstattuple('edits'::regclass)");
Exec(b,"VACUUM (ANALYZE) edits");
var after=Num(b,"SELECT dead_tuple_count FROM public.pgstattuple('edits'::regclass)");
Check(prior>0 && after==0,$"post snapshot vacuum dead tuples {prior}->{after}");

const string prefix="SELECT id,amount FROM records WHERE tenant=1 ";
static List<Pair> Query(NpgsqlCommand cmd)
{
    using var r=cmd.ExecuteReader();
    var list=new List<Pair>();
    while(r.Read())list.Add(new(r.GetInt32(0),r.GetInt32(1)));
    return list;
}
using var offset=Q(a,prefix+"ORDER BY stamp,id OFFSET 150000 LIMIT 50");
using var seek=Q(a,prefix+"AND (stamp,id)>(37500,150000) ORDER BY stamp,id LIMIT 50");
var expected=Enumerable.Range(150001,50).Select(i=>new Pair(i,i%1000)).ToList();
Check(expected.SequenceEqual(Query(offset)) && expected.SequenceEqual(Query(seek)),"identical stable page with timestamp ties");
using var unprepared=Q(a,"SELECT id,amount FROM records WHERE tenant=$1 AND id>$2 ORDER BY id LIMIT 50");
using var prepared=Q(b,unprepared.CommandText);
foreach(var cmd in new[]{unprepared,prepared}){cmd.Parameters.AddWithValue(1);cmd.Parameters.AddWithValue(150000);}
prepared.Prepare();
using var db=new Store(new DbContextOptionsBuilder<Store>().UseNpgsql(a).Options);
IQueryable<Pair> Page(int tenant,int start)=>db.Rows.AsNoTracking().Where(r=>r.Tenant==tenant && r.Id>start).OrderBy(r=>r.Id).Take(50).Select(r=>new Pair(r.Id,r.Amount));
var compiled=EF.CompileQuery((Store ctx,int tenant,int start)=>ctx.Rows.AsNoTracking().Where(r=>r.Tenant==tenant && r.Id>start).OrderBy(r=>r.Id).Take(50).Select(r=>new Pair(r.Id,r.Amount)));
Console.WriteLine(Page(1,150000).ToQueryString());
var tests=new (string name,Func<List<Pair>> call)[]{
    ("offset",()=>Query(offset)),("seek",()=>Query(seek)),("npgsql",()=>Query(unprepared)),
    ("prepared",()=>Query(prepared)),("ef",()=>Page(1,150000).ToList()),("compiled",()=>compiled(db,1,150000).ToList())};
var times=tests.Select(_=>new List<double>()).ToArray();
var bytes=tests.Select(_=>new List<double>()).ToArray();
for(int pass=-10;pass<40;pass++)
for(int j=0;j<tests.Length;j++)
{
    int i=(j+pass+12)%tests.Length;
    long start=GC.GetAllocatedBytesForCurrentThread();
    long t=Stopwatch.GetTimestamp();
    var rows=tests[i].call();
    double ms=Stopwatch.GetElapsedTime(t).TotalMilliseconds;
    long allocated=GC.GetAllocatedBytesForCurrentThread()-start;
    if(!rows.SequenceEqual(expected)) throw new Exception(tests[i].name);
    if(pass>=0){times[i].Add(ms);bytes[i].Add(allocated);}
}
static double Median(List<double> v){v.Sort();return (v[(v.Count-1)/2]+v[v.Count/2])/2;}
for(int i=0;i<tests.Length;i++)
    Console.WriteLine($"{tests[i].name} n=40 median_ms={Median(times[i]):F4} p95_ms={times[i][37]:F4} current_thread_B_per_page={Median(bytes[i])}");
var calls=Num(a,"SELECT sum(calls) FROM public.pg_stat_statements WHERE query ILIKE '%FROM records%' AND query ILIKE '%ORDER BY%'");
Check(calls>=200,"pg_stat_statements query calls="+calls);

static void Load(NpgsqlConnection conn,string table,bool copy)
{
    if(copy)
    {
        using var import=conn.BeginBinaryImport($"COPY {table}(id,value) FROM STDIN (FORMAT BINARY)");
        for(int i=0;i<5000;i++){import.StartRow();import.Write(i,NpgsqlDbType.Integer);import.Write(i%100,NpgsqlDbType.Integer);}
        import.Complete();
    }
    else
    {
        using var batch=new NpgsqlBatch(conn);
        for(int i=0;i<5000;i++)
        {
            var cmd=new NpgsqlBatchCommand($"INSERT INTO {table} VALUES ($1,$2)");
            cmd.Parameters.AddWithValue(i);cmd.Parameters.AddWithValue(i%100);batch.BatchCommands.Add(cmd);
        }
        batch.ExecuteNonQuery();
    }
}
foreach(var table in new[]{"plain","ingest"})
{
    var samples=new[]{new List<double>(),new List<double>()};
    for(int pass=0;pass<8;pass++)
    for(int j=0;j<2;j++)
    {
        int mode=(pass+j)%2;
        Exec(a,"TRUNCATE "+table);
        var timer=Stopwatch.StartNew();
        using(var tx=a.BeginTransaction()){Load(a,table,mode==1);tx.Commit();}
        timer.Stop();
        if(Num(a,$"SELECT count(*) FROM {table}")!=5000 || Num(a,$"SELECT sum(value) FROM {table}")!=247500) throw new Exception("bulk");
        if(pass>0)samples[mode].Add(timer.Elapsed.TotalMilliseconds);
    }
    foreach(int mode in new[]{0,1}) Console.WriteLine($"{table} {(mode==1?"COPY":"batch")} n=7 median_ms={Median(samples[mode]):F3} range={samples[mode].Min():F3}..{samples[mode].Max():F3}");
}
public record Pair(int Id,int Amount);
public class Row {public int Tenant{get;set;}public int Id{get;set;}public int Amount{get;set;}}
public class Store(DbContextOptions<Store> options):DbContext(options)
{
    public DbSet<Row> Rows=>Set<Row>();
    protected override void OnModelCreating(ModelBuilder builder)
    {
        var row=builder.Entity<Row>();row.ToTable("records");row.HasKey(x=>new{x.Tenant,x.Id});
        row.Property(x=>x.Tenant).HasColumnName("tenant");row.Property(x=>x.Id).HasColumnName("id");row.Property(x=>x.Amount).HasColumnName("amount");
    }
}
