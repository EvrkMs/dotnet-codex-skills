using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;

sealed class Ops
{
    int value;
    volatile int flag;
    readonly object gate = new();
    readonly Lock mutex = new();
    [MethodImpl(MethodImplOptions.NoInlining)] public int Plain() => value + value;
    [MethodImpl(MethodImplOptions.NoInlining)] public int Acquire() => Volatile.Read(ref value) + Volatile.Read(ref value);
    [MethodImpl(MethodImplOptions.NoInlining)] public void Release(int n) => Volatile.Write(ref value,n);
    [MethodImpl(MethodImplOptions.NoInlining)] public int UnsafeIncrement() => ++flag;
    [MethodImpl(MethodImplOptions.NoInlining)] public int Atomic() => Interlocked.Increment(ref value);
    [MethodImpl(MethodImplOptions.NoInlining)] public void Discard() => Interlocked.Increment(ref value);
    [MethodImpl(MethodImplOptions.NoInlining)] public int Cas(int n,int expected) => Interlocked.CompareExchange(ref value,n,expected);
    [MethodImpl(MethodImplOptions.NoInlining)] public void Fence() => Interlocked.MemoryBarrier();
    [MethodImpl(MethodImplOptions.NoInlining)] public int MonitorGate(){ lock(gate) return ++value; }
    [MethodImpl(MethodImplOptions.NoInlining)] public int TypedGate(){ lock(mutex) return ++value; }
}

static class Inspect
{
    public static void Warm()
    {
        var ops=new Ops();
        long checksum=0;
        for(int pass=0;pass<12;pass++)
        {
            for(int i=0;i<50000;i++)
            {
                ops.Release(i);
                checksum+=ops.Plain()+ops.Acquire()+ops.Atomic()+ops.UnsafeIncrement();
                ops.Discard();
            }
            Thread.Sleep(30); // Allow background compilation. Inspect actual tier labels.
        }
        Console.WriteLine($"warm checksum={checksum}");
    }
    public static void Run()
    {
        var ops = new Ops();
        ops.Release(1);
        if (ops.Plain()!=2 || ops.Acquire()!=2 || ops.UnsafeIncrement()!=1 || ops.Atomic()!=2)
            throw new Exception("unexpected operation");
        ops.Discard();
        ops.Fence();
        if (ops.Cas(0,3)!=3 || ops.MonitorGate()!=1 || ops.TypedGate()!=2)
            throw new Exception("unexpected lock result");
        var codes = typeof(OpCodes).GetFields().Where(f=>f.FieldType==typeof(OpCode))
            .Select(f=>(OpCode)f.GetValue(null)!).ToDictionary(c=>unchecked((ushort)c.Value));
        foreach(var method in typeof(Ops).GetMethods(BindingFlags.Instance|BindingFlags.Public|BindingFlags.DeclaredOnly))
        {
            var body=method.GetMethodBody()!;
            var bytes=body.GetILAsByteArray()!;
            Console.WriteLine($"IL {method.Name} {Convert.ToHexString(bytes)}");
            using var stream=new MemoryStream(bytes);
            using var reader=new BinaryReader(stream);
            while(stream.Position<bytes.Length)
            {
                long offset=stream.Position;
                int b=reader.ReadByte();
                var code=codes[(ushort)(b==254?0xfe00|reader.ReadByte():b)];
                string operand=code.OperandType switch
                {
                    OperandType.InlineNone=>"",
                    OperandType.InlineField or OperandType.InlineMethod or OperandType.InlineType
                        =>Name(method.Module.ResolveMember(reader.ReadInt32())!),
                    OperandType.ShortInlineVar=>reader.ReadByte().ToString(),
                    OperandType.InlineVar=>reader.ReadUInt16().ToString(),
                    OperandType.ShortInlineI=>reader.ReadSByte().ToString(),
                    OperandType.InlineI=>reader.ReadInt32().ToString(),
                    OperandType.ShortInlineBrTarget=>$"IL_{stream.Position+1+reader.ReadSByte():x4}",
                    OperandType.InlineBrTarget=>$"IL_{stream.Position+4+reader.ReadInt32():x4}",
                    _=>throw new NotSupportedException(code.Name)
                };
                Console.WriteLine($" IL_{offset:x4} {code.Name} {operand}".TrimEnd());
            }
            foreach(var clause in body.ExceptionHandlingClauses) Console.WriteLine($" EH {clause.Flags}");
        }
    }
    static string Name(MemberInfo m)=>$"{m.DeclaringType}.{m.Name}";
}
