using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

if (args is ["check"])
{
    var c=new Counters();
    var p=new Publication();
    if(c.Atomic()!=1 || c.MonitorGate()!=2 || c.TypedLock()!=3 ||
       p.Locked()!=1 || p.CopyOnWrite()!=1) throw new InvalidOperationException();
    return;
}
BenchmarkSwitcher.FromAssembly(typeof(Counters).Assembly).Run(args);

[MemoryDiagnoser]
public class Counters
{
    private int value;
    private readonly object gate=new();
    private readonly Lock mutex=new();
    [Benchmark(Baseline=true)] public int Atomic()=>Interlocked.Increment(ref value);
    [Benchmark] public int MonitorGate(){ lock(gate) return ++value; }
    [Benchmark] public int TypedLock(){ lock(mutex) return ++value; }
}

[MemoryDiagnoser]
public class Publication
{
    // One writer, two related fields. Readers must use the matching protocol.
    private sealed record Pair(int X,int Y);
    private Pair snapshot=new(0,0);
    private int x,y;
    private readonly Lock gate=new();
    [Benchmark(Baseline=true)] public int Locked()
    {
        lock(gate){ x++; y=x; return y; }
    }
    [Benchmark] public int CopyOnWrite()
    {
        var next=Volatile.Read(ref snapshot).X+1;
        Volatile.Write(ref snapshot,new Pair(next,next));
        return next;
    }
}
