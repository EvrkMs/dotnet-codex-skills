using System.Threading.Channels;
static class Policy
{
    // Deterministic model in milliseconds. No real network calls or clocks.
    static (int attempts,int elapsed) Retry(int budget,bool replaySafe,int status)
    {
        var random=new Random(42);
        int tries=0,elapsed=0;
        while(tries<4 && elapsed+30<=budget)
        {
            elapsed+=30; tries++;
            if(!replaySafe || status!=503 || tries==4) break;
            int delay=random.Next(0,Math.Min(100,20<<(tries-1))+1);
            if(elapsed+delay+30>budget) break;
            elapsed+=delay;
        }
        return (tries,elapsed);
    }
    sealed class Circuit
    {
        int failures,until;
        bool probing;
        public bool Admit(int now)
        {
            if(failures<2) return true;
            if(now<until || probing) return false;
            probing=true;
            return true;
        }
        public void Record(int now,bool ok)
        {
            probing=false;
            failures=ok?0:failures+1;
            if(failures>=2) until=now+50;
        }
    }
    public static async Task Run()
    {
        var r=Retry(100,true,503);
        if(r.attempts<2 || r.attempts>3 || r.elapsed>100 || Retry(300,false,503).attempts!=1
            || Retry(300,true,400).attempts!=1 || Retry(1000,true,503).attempts!=4) throw new Exception("budget");
        Console.WriteLine($"PASS bounded jitter simulation {r.attempts} attempts {r.elapsed}/100 ms");
        var b=new Circuit();
        b.Record(0,false);b.Record(5,false);
        if(b.Admit(54) || !b.Admit(55) || b.Admit(55)) throw new Exception("breaker");
        b.Record(56,false);
        if(b.Admit(105) || !b.Admit(106)) throw new Exception("reopen");
        b.Record(107,true);
        if(!b.Admit(108)) throw new Exception("recovery");
        Console.WriteLine("PASS circuit open, single probe, reopen, recovery");
        using var a=new SemaphoreSlim(1,1);
        using var other=new SemaphoreSlim(1,1);
        await a.WaitAsync();
        if(a.Wait(0)||!other.Wait(0)) throw new Exception("isolation");
        a.Release();other.Release();
        var queue=Channel.CreateBounded<int>(2);
        await queue.Writer.WriteAsync(1);await queue.Writer.WriteAsync(2);
        queue.Writer.Complete();
        if(queue.Writer.TryWrite(3)) throw new Exception("intake");
        using var deadline=new CancellationTokenSource(3000);
        int total=0;
        await foreach(int value in queue.Reader.ReadAllAsync(deadline.Token)) total+=value;
        if(total!=3) throw new Exception("drain");
        Console.WriteLine("PASS isolated limits and shutdown drain");
    }
}
