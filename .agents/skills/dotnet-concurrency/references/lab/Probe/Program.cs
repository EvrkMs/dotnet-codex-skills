using System.Collections.Concurrent;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Channels;

Console.WriteLine($"{RuntimeInformation.FrameworkDescription} {RuntimeInformation.ProcessArchitecture} CPU={Environment.ProcessorCount} ServerGC={System.Runtime.GCSettings.IsServerGC}");
if(args is ["il"]){ Inspect.Run(); return; }
if(args is ["warm"]){ Inspect.Warm(); return; }
await Cases.Run();

static class Cases
{
    static readonly TimeSpan Limit=TimeSpan.FromSeconds(8);
    static readonly AsyncLocal<byte[]?> Local=new();
    static int passed;
    static void Check(bool ok,string name)
    {
        if(!ok) throw new Exception(name);
        passed++;
        Console.WriteLine("PASS "+name);
    }
    static void Meet(Barrier gate)
    {
        if(!gate.SignalAndWait(Limit)) throw new TimeoutException();
    }
    static Task<T> Worker<T>(Func<T> work)=>Task.Factory.StartNew(work,CancellationToken.None,
        TaskCreationOptions.LongRunning,TaskScheduler.Default);
    static async Task Both(Action action)=>await Task.WhenAll(
        Worker(()=>{action(); return 1;}),Worker(()=>{action(); return 2;})).WaitAsync(Limit);
    static async Task<bool> Canceled(Task task)
    {
        try{ await task.WaitAsync(Limit); return false; }
        catch(OperationCanceledException){ return task.IsCanceled; }
    }
    static async Task Races()
    {
        using var gate=new Barrier(2);
        int n=0;
        await Both(()=>{ int old=Volatile.Read(ref n); Meet(gate); Interlocked.MemoryBarrier(); Volatile.Write(ref n,old+1); });
        Check(n==1,"split increment loses one even with fence");
        n=0;
        await Both(()=>{ Meet(gate); Interlocked.Increment(ref n); });
        Check(n==2,"atomic increment");
        int quota=1,wins=0;
        await Both(()=>{
            int old=Volatile.Read(ref quota);
            Meet(gate);
            if(old>0 && Interlocked.CompareExchange(ref quota,old-1,old)==old) Interlocked.Increment(ref wins);
        });
        Check(wins==1 && quota==0,"conditional CAS single winner");
        int attemptsMade=0, commits=0;
        Snapshot latest=new(0,~0);
        await Both(()=>{
            bool first=true;
            while(true)
            {
                var previous=Volatile.Read(ref latest);
                int version=previous.Version+1;
                var next=new Snapshot(version,~version);
                Interlocked.Increment(ref attemptsMade);
                if(first){first=false;Meet(gate);}
                if(ReferenceEquals(Interlocked.CompareExchange(ref latest,next,previous),previous))
                {
                    Interlocked.Increment(ref commits);
                    break;
                }
            }
        });
        Check(attemptsMade==3 && commits==2 && latest.Version==2,"CAS retry creates three candidates for two commits");
        object original=new(), slot=original;
        var expected=slot;
        Interlocked.Exchange(ref slot,new object());
        Interlocked.Exchange(ref slot,original);
        Check(ReferenceEquals(Interlocked.CompareExchange(ref slot,new object(),expected),expected),"ABA identity misses intervening changes");
        int calls=0;
        var dict=new ConcurrentDictionary<int,object>();
        object Factory(int key){ Interlocked.Increment(ref calls); Meet(gate); return new(); }
        var values=await Task.WhenAll(Worker(()=>dict.GetOrAdd(1,Factory)),Worker(()=>dict.GetOrAdd(1,Factory))).WaitAsync(Limit);
        Check(calls==2 && ReferenceEquals(values[0],values[1]),"GetOrAdd two factories one result");
        int builds=0;
        var lazy=new ConcurrentDictionary<int,Lazy<object>>();
        await Both(()=>{ Meet(gate); _=lazy.GetOrAdd(1,_=>new Lazy<object>(()=>{Interlocked.Increment(ref builds);return new();})).Value; });
        Check(builds==1,"Lazy one build for retained entry");
        var mutex=new Lock();
#pragma warning disable CS9216 // Negative control: same object, deliberately different locking protocols.
        object other=(object)mutex;
#pragma warning restore CS9216
        using var held=new ManualResetEventSlim();
        using var done=new ManualResetEventSlim();
        var owner=Worker(()=>{ lock(mutex){held.Set(); return done.Wait(Limit);} });
        if(!held.Wait(Limit)) throw new TimeoutException();
        bool acquired=Monitor.TryEnter(other);
        if(acquired) Monitor.Exit(other);
        bool same=mutex.TryEnter();
        if(same) mutex.Exit();
        done.Set();
        Check(await owner && acquired && !same,"Monitor and typed Lock do not synchronize");
        using var rw=new ReaderWriterLockSlim();
        rw.EnterReadLock();
        bool rejected=false;
        try{rw.EnterWriteLock();rw.ExitWriteLock();}catch(LockRecursionException){rejected=true;}
        finally{rw.ExitReadLock();}
        rw.EnterUpgradeableReadLock();
        try {rw.EnterWriteLock();rw.ExitWriteLock();} finally{rw.ExitUpgradeableReadLock();}
        Check(rejected,"read to write rejected, upgradeable works");
        using var a=new ManualResetEventSlim();
        using var b=new ManualResetEventSlim();
        object x=new(),y=new();
        bool Order(object first,object second,ManualResetEventSlim mine,ManualResetEventSlim theirs)
        {
            lock(first){
                mine.Set(); if(!theirs.Wait(Limit)) throw new TimeoutException();
                bool got=Monitor.TryEnter(second);
                if(got) Monitor.Exit(second);
                Meet(gate);
                return got;
            }
        }
        var attempts=await Task.WhenAll(Worker(()=>Order(x,y,a,b)),Worker(()=>Order(y,x,b,a))).WaitAsync(Limit);
        Check(attempts.All(v=>!v),"opposite lock order detected without deadlock");
    }

    sealed record Snapshot(int Version,int Complement);
    static async Task Publication()
    {
        Snapshot? current=null;
        var reader=Worker(()=>{
            var sw=Stopwatch.StartNew();
            while(true){
                var snap=Volatile.Read(ref current);
                if(snap!=null && snap.Version!=~snap.Complement) return false;
                if(snap?.Version==50000) return true;
                if(sw.Elapsed>Limit) throw new TimeoutException();
            }
        });
        for(int i=1;i<=50000;i++) Volatile.Write(ref current,new Snapshot(i,~i));
        Check(await reader.WaitAsync(Limit),"immutable publication to final version");
        var old=Volatile.Read(ref current)!;
        Volatile.Write(ref current,new Snapshot(50001,~50001));
        Check(old.Version!=~Volatile.Read(ref current)!.Complement,"mixing versions breaks a pair");
    }
    static async Task Admission()
    {
        var queue=Channel.CreateBounded<int>(1);
        await queue.Writer.WriteAsync(1);
        using var token=new CancellationTokenSource();
        var original=queue.Writer.WriteAsync(2).AsTask();
        var detached=original.WaitAsync(token.Token);
        token.Cancel();
        Check(await Canceled(detached) && !original.IsCompleted,"wait canceled while original write is pending");
        if(await queue.Reader.ReadAsync()!=1) throw new Exception();
        await original.WaitAsync(Limit);
        Check(await queue.Reader.ReadAsync()==2,"original write delivered after waiter left");
        await queue.Writer.WriteAsync(3);
        using var early=new CancellationTokenSource();
        var canceled=queue.Writer.WriteAsync(4,early.Token).AsTask();
        early.Cancel();
        Check(await Canceled(canceled) && await queue.Reader.ReadAsync()==3 && !queue.Reader.TryRead(out _),
            "cancel actual pending write before freeing space");
        using var late=new CancellationTokenSource();
        await queue.Writer.WriteAsync(5,late.Token);
        late.Cancel();
        Check(await queue.Reader.ReadAsync()==5,"late cancellation cannot retract accepted work");
        queue.Writer.Complete();

        using var budget=new SemaphoreSlim(2,2);
        var jobs=Channel.CreateBounded<byte[]>(1);
        int allocated=0;
        async Task<bool> Offer(CancellationToken ct)
        {
            if(!budget.Wait(0)) return false;
            bool transferred=false;
            try
            {
                var data=new byte[1024*1024];
                Interlocked.Increment(ref allocated);
                await jobs.Writer.WriteAsync(data,ct);
                transferred=true;
                return true;
            }
            finally {if(!transferred) budget.Release();}
        }
        using var abort=new CancellationTokenSource();
        if(!await Offer(default)) throw new Exception();
        var waiting=Offer(abort.Token);
        Check(!waiting.IsCompleted && !await Offer(default) && allocated==2,"reject before allocating a third payload");
        abort.Cancel();
        if(!await Canceled(waiting)) throw new Exception();
        jobs.Writer.Complete();
        await foreach(var item in jobs.Reader.ReadAllAsync())
        {
            try {if(item.Length!=1024*1024) throw new Exception();}
            finally {budget.Release();}
        }
        Check(budget.CurrentCount==2,"failed producer and successful consumer return one permit each");
    }
    static async Task AsyncCases()
    {
        using var sem=new SemaphoreSlim(1,1);
        async Task Use(CancellationToken token){
            await sem.WaitAsync(token);
            try { throw new ApplicationException(); } finally { sem.Release(); }
        }
        await sem.WaitAsync();
        using var cancel=new CancellationTokenSource();
        var pending=Use(cancel.Token);
        cancel.Cancel();
        Check(await Canceled(pending) && sem.CurrentCount==0,"cancel queued wait no extra release");
        sem.Release();
        try{await Use(default);}catch(ApplicationException){}
        Check(sem.CurrentCount==1,"exception returns permit");
        using var slots=new SemaphoreSlim(2,2);
        var release=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        int active=0,completed=0,overLimit=0;
        async Task Enter()
        {
            await slots.WaitAsync();
            try
            {
                if(Interlocked.Increment(ref active)>2) Interlocked.Exchange(ref overLimit,1);
                await release.Task.WaitAsync(Limit);
                Interlocked.Increment(ref completed);
            }
            finally {Interlocked.Decrement(ref active);slots.Release();}
        }
        var batch=Enumerable.Range(0,12).Select(_=>Enter()).ToArray();
        Check(active==2 && completed==0,"two active ten pending despite concurrency limit");
        release.SetResult();
        await Task.WhenAll(batch).WaitAsync(Limit);
        Check(active==0 && completed==12 && overLimit==0 && slots.CurrentCount==2,"bounded workers release both permits");
        var shared=new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
        var wait=shared.Task.WaitAsync(cancel.Token);
        bool stopped=await Canceled(wait);
        shared.SetResult(7);
        Check(stopped && await shared.Task==7,"cancel waiter not shared producer");
        var channel=Channel.CreateBounded<int>(1);
        await channel.Writer.WriteAsync(1);
        var blocked=channel.Writer.WriteAsync(2).AsTask();
        Check(!blocked.IsCompleted && !channel.Writer.TryWrite(3),"bounded wait");
        channel.Writer.Complete();
        bool closed=false;
        try{await blocked.WaitAsync(Limit);}catch(ChannelClosedException){closed=true;}
        Check(closed && await channel.Reader.ReadAsync()==1,"shutdown rejects pending write drains accepted item");
        await channel.Reader.Completion.WaitAsync(Limit);
        foreach(var mode in new[]{BoundedChannelFullMode.DropWrite,BoundedChannelFullMode.DropOldest,BoundedChannelFullMode.DropNewest})
        {
            var dropped=new List<int>();
            var q=Channel.CreateBounded<int>(new BoundedChannelOptions(2){FullMode=mode},dropped.Add);
            bool accepted=q.Writer.TryWrite(1)&&q.Writer.TryWrite(2)&&q.Writer.TryWrite(3);
            int lost=mode==BoundedChannelFullMode.DropWrite?3:mode==BoundedChannelFullMode.DropOldest?1:2;
            q.Writer.Complete();
            var kept=new List<int>();
            await foreach(var item in q.Reader.ReadAllAsync()) kept.Add(item);
            Check(accepted && dropped.SequenceEqual(new[]{lost}) && kept.SequenceEqual(Enumerable.Range(1,3).Where(i=>i!=lost)),mode+" reports success, dropped "+lost);
        }
        Local.Value=new byte[1];
        var signal=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        async Task<byte[]?> Observe(){await signal.Task.ConfigureAwait(false);return Local.Value;}
        var observation=Observe(); signal.SetResult();
        Check(ReferenceEquals(Local.Value,await observation),"ConfigureAwait false preserves AsyncLocal");
        Task<byte[]?> child;
        using(ExecutionContext.SuppressFlow()) child=Task.Run<byte[]?>(()=>Local.Value);
        Check(await child==null && Local.Value!=null,"suppression only during scheduling");
        Local.Value=null;
    }
    static ExecutionContext? retained;
    [MethodImpl(MethodImplOptions.NoInlining)]
    static WeakReference Capture()
    {
        Local.Value=new byte[1024*1024];
        var weak=new WeakReference(Local.Value);
        retained=ExecutionContext.Capture();
        Local.Value=null;
        return weak;
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static bool Alive(WeakReference w){GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect();return w.IsAlive;}
    static void Retention()
    {
        var weak=Capture();
        Check(Alive(weak),"captured context roots 1 MiB payload");
        GC.KeepAlive(retained);
        retained=null;
        Check(!Alive(weak),"payload collectible after context released");
        var q=Channel.CreateBounded<byte[]>(1);
        var pending=Fill(q,out var writer);
        Check(!writer.IsCompleted && Alive(pending),"capacity one also retains blocked writer payload");
        q.Writer.Complete();
        try{writer.GetAwaiter().GetResult();throw new Exception("pending write accepted");}
        catch(ChannelClosedException){}
        Check(q.Reader.TryRead(out var first) && first.Length==1,"previously accepted item survived shutdown");
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static WeakReference Fill(Channel<byte[]> q,out Task writer)
    {
        if(!q.Writer.TryWrite(new byte[1])) throw new Exception();
        var payload=new byte[1024*1024];
        writer=q.Writer.WriteAsync(payload).AsTask();
        return new WeakReference(payload);
    }
    public static async Task Run()
    {
        await Races();
        await Publication();
        await AsyncCases();
        await Admission();
        Retention();
        Sharing.Run();
        Console.WriteLine($"PASS total={passed}");
    }
}
