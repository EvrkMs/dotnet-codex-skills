using System.Diagnostics;

static class Sharing
{
    static double Trial(int stride,int count)
    {
        var cells=new long[64];
        using var ready=new CountdownEvent(2);
        using var start=new ManualResetEventSlim();
        Thread Launch(int index)
        {
            var worker=new Thread(()=>{
                ready.Signal();
                start.Wait();
                for(int i=0;i<count;i++) Interlocked.Increment(ref cells[index]);
            }){IsBackground=true};
            worker.Start();
            return worker;
        }
        var a=Launch(0);
        var b=Launch(stride);
        if(!ready.Wait(5000)) throw new TimeoutException();
        var timer=Stopwatch.StartNew();
        start.Set();
        if(!a.Join(10000) || !b.Join(10000)) throw new TimeoutException();
        timer.Stop();
        if(cells[0]!=count || cells[stride]!=count) throw new Exception("lost increments");
        return timer.Elapsed.TotalMilliseconds;
    }
    public static void Run()
    {
        Trial(1,10000); Trial(16,10000);
        for(int i=0;i<6;i++)
        {
            int stride=i%2==0?1:16;
            foreach(int gap in new[]{stride,17-stride})
                Console.WriteLine(FormattableString.Invariant($"spacing={gap*8}B increments=2x1000000 ms={Trial(gap,1000000):F3}"));
        }
    }
}
