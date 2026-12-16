# Concurrency decision guide for C# and .NET

## Evidence levels

1. State which values must change together and which observations are legal. Name every reader and writer, including disposal and retries. Draw the ordering edges introduced by the protocol. A counterexample is one permitted schedule that violates the invariant.
2. Use the [C# variable specification](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/variables) for language guarantees and the [.NET runtime memory model](https://github.com/dotnet/runtime/blob/v10.0.0/docs/design/specs/Memory-model.md) for runtime-specific guarantees. Record bitness, alignment, runtime and execution mode. A reference read is atomic. This does not make operations on the object atomic. Avoid assuming an arbitrary struct, unaligned storage or 64-bit access on a 32-bit target is atomic.
3. Inspect compiler output and native code separately. Roslyn may emit volatile. prefixes or calls to Volatile methods. The JIT may inline calls, combine ordinary reads or use architecture-specific instructions. A plain-looking mov on x64 can implement a volatile access. Never infer ARM64, AOT, another JIT tier or general legality from a single x64 listing.
4. Validate the proof with controlled schedules, then seek additional failures with stress runs. Test timeouts protect the harness. They do not establish fairness or absence of races.

## Choose a primitive

| Invariant | Starting mechanism | Mandatory checks |
|---|---|---|
| No shared mutation needed | Per-worker state and a final merge | Associativity, overflow, cancellation, ordering, retained buffers |
| One unconditional counter update | Interlocked.Increment or Add | Use the returned value to identify this update. A second read can observe a different update. Define overflow behavior |
| Reserve a slot only if available | CAS on the observed value or a lock | Recheck on every failure. Define what returning false means. A read followed by decrement is insufficient |
| One writer, many readers of related data | Immutable object, Volatile.Write and one Volatile.Read per logical read | Construct before publication. Never mutate reachable state. Multiple writers replacing values can lose updates |
| Several fields or collections change together | Short critical section on one private readonly gate | Readers follow the same protocol. No task waits, unknown delegates, external calls or deferred enumeration after unlocking |
| Mostly reads with substantial independent work | Consider ReaderWriterLockSlim after measuring contention | Thread affinity, upgradeable mode, contention tails, writer delay, try/finally, disposal |
| Reserve asynchronous capacity | SemaphoreSlim with explicit maximum | Acquire before try, release once, cap pending demand independently, do not assume FIFO |
| Multiple producers, bounded workers | Bounded Channel with an explicit policy | Item count, byte budget, blocked writers, consumer faults, shutdown, accepted work accounting |
| One reusable result per key | ConcurrentDictionary with Lazy or a keyed coordinator | Lifetime, duplicate factories, failed task eviction, cancellation and bounded key count |
| Multiple processes or durable writes | Database constraint, transaction, durable operation identifier | Local locks cannot coordinate separate replicas. Verify uncertain commits and idempotency at the owner |

### Memory ordering and CAS

A release write orders prior work before publication. An acquire read that observes the publication orders subsequent consumption. Use matching operations on the same location. Do not promise immediate visibility, a universal total order or a fresh snapshot on demand. A later second read may observe another version. A full fence orders memory operations without granting exclusive access. [Volatile](https://learn.microsoft.com/en-us/dotnet/api/system.threading.volatile) and [Interlocked](https://learn.microsoft.com/en-us/dotnet/api/system.threading.interlocked.compareexchange).

For conditional publication use a loop like this for immutable reference state:

```csharp
while (true)
{
    var before = Volatile.Read(ref state);
    if (!CanApply(before)) return false;
    var after = BuildCandidate(before);
    var observed = Interlocked.CompareExchange(ref state, after, before);
    if (ReferenceEquals(observed, before)) return true;
}
```

Use reference identity, including when the type overloads equality. The successful exchange is the state transition. A failed attempt may allocate a discarded candidate. Never send a message or charge a resource in the retryable part. Even after success, a crash between a memory update and an external effect remains possible. To detect A → B → A transitions, avoid republishing the original reference or atomically compare a state carrying a generation. A separate generation field read independently is insufficient. Under sustained contention measure retries and tail latency. CAS does not imply starvation freedom for each caller.

### Lock protocols and progress

The [C# lock statement](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/lock) on a statically known System.Threading.Lock uses EnterScope and Dispose. On object it uses Monitor. Never mix them on the same instance or box a value as a fresh gate. Review helpers and generic parameters that erase the static type. A lock is reentrant on the owning thread. Calling callbacks halfway through a mutation can expose intermediate state even without another thread.

For nested resources use a stable ordering, handle equal keys and aliases, and document it at each call site. Reproduce a potential cycle with a rendezvous and nonblocking TryEnter, never a permanently blocked test. For [ReaderWriterLockSlim](https://learn.microsoft.com/en-us/dotnet/fundamentals/runtime-libraries/system-threading-readerwriterlockslim) enter upgradeable mode before deciding whether to write. A long upgradeable section serializes prospective upgraders. Avoid read-to-write upgrades, lock recursion by default and awaiting while holding a thread-bound lock.

Distinguish a wait cycle (deadlock), repeated responses without useful progress (livelock), one participant losing repeatedly (starvation) and thread-pool workers blocked waiting for queued work. Capture several stacks and progress metrics before diagnosing an incident. Do not use arbitrary sleeps, unrestricted spinning or larger pool limits as a general fix.

## Async ownership

```csharp
await permits.WaitAsync(token).ConfigureAwait(false);
try
{
    await HandleAsync(item, token).ConfigureAwait(false);
}
finally
{
    permits.Release();
}
```

For timed waits check the returned bool before entering the try block. [SemaphoreSlim](https://learn.microsoft.com/en-us/dotnet/api/system.threading.semaphoreslim) does not enforce ownership. The maximum count catches some over-releases, not every wrong release. Dispose only after all users finish. Bound producers as well as active handlers. Task.WhenAll aggregates work already started. Prefer a bounded producer/worker loop or Parallel.ForEachAsync with an explicit resource budget for a stream.

- With [Channel](https://learn.microsoft.com/en-us/dotnet/core/extensions/channels) Wait mode, await WriteAsync or handle failed TryWrite explicitly. DropWrite discards the incoming item, DropNewest the most recent queued item, DropOldest the oldest queued item. TryWrite may report success during loss. Count dropped items and release owned buffers exactly once. SingleReader and SingleWriter are promises about all concurrent callers.
- Separate stopping intake from canceling current processing. Nominate one completion owner. Complete after producers finish, drain accepted items until a deadline, observe every task and propagate the originating failure. Unblock producers if consumers fail. Define what happens to remaining items. In-memory acceptance is not durable.
- [Task.WaitAsync](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.waitasync) bounds one wait. Keep an observer for the producer. For cancellation, timeout and completion races choose a winner with TrySet methods and observe losing work. Use RunContinuationsAsynchronously when an inline continuation could reenter protected state. Dispose token registrations outside locks needed by callbacks.
- [GetOrAdd](https://learn.microsoft.com/en-us/dotnet/api/system.collections.concurrent.concurrentdictionary-2.getoradd) can execute competing factories. Evaluate only the returned Lazy with ExecutionAndPublication. If retrying a failed entry, condition removal on the exact entry so a later replacement survives. Decide whether failures are cached. A caller token must not own shared work accidentally. In-process deduplication is not exactly-once external delivery.

### Admission before allocation

See Admission in [Program.cs](lab/Probe/Program.cs). With Wait mode, acquire a permit before allocating the payload. Reject immediately when exhausted. If writing fails or is canceled before acceptance, the producer releases it. On successful transfer exactly one consumer releases it in finally after processing. If shutdown abandons accepted work, a designated drainer must release remaining resources. Do not reuse this protocol unchanged for drop modes. Use a byte budget for variable payloads and include allocations that happen before the handler.

WriteAsync returns ValueTask. Pass cancellation directly to WriteAsync when the pending write itself should stop. Converting once with AsTask and applying WaitAsync(token) instead can leave the original write pending. Never release the payload on a detached wait alone. Cancellation after acceptance does not retract work. Define a separate protocol if accepted jobs may be canceled.

## Context and memory

[AsyncLocal](https://learn.microsoft.com/en-us/dotnet/api/system.threading.asynclocal-1) is ambient state in ExecutionContext. ConfigureAwait(false) changes continuation scheduling preferences, not ExecutionContext flow. A mutable referenced value can remain shared. Do not capture HttpContext or credentials into background work. Pass an explicit small immutable job descriptor and establish a fresh scope. If intentionally using [SuppressFlow](https://learn.microsoft.com/en-us/dotnet/api/system.threading.executioncontext.suppressflow), scope it to synchronous scheduling and restore before awaiting. Consider lost tracing and security context.

Measure allocation per operation separately from retained objects, pooled capacity and process RSS. GC.GetAllocatedBytesForCurrentThread deltas must stay on the same thread. A WeakReference control should remove the specific root, use separate non-inlined setup, and force GC only inside an isolated fixture. For a live process collect retention paths and compare snapshots. A channel with capacity N may also retain payloads in pending writers, in-flight consumers and captured callbacks. Budget bytes and work items.

For write-heavy counters probe [false sharing](https://docs.kernel.org/kernel-hacking/false-sharing.html) with equal work, distinct locations, varied spacing, repeated alternating runs and verified sums. Prefer partitioning and local accumulation before padding. Check CPU placement, actual line alignment, topology and cache-coherence counters before attributing a difference to the hardware. Padding can increase footprint and harm locality.

## Reproduction

Run `bash lab/run.sh` from this directory on Linux with Docker and tar. [Probe](lab/Probe/Program.cs) runs deterministic interleavings and separate observational checks three times. [Ops](lab/Probe/Ops.cs) decodes the restricted instruction subset emitted by its methods and fails on unknown operands. [Sharing](lab/Probe/Sharing.cs) is a two-thread scheduling experiment. The container is network-disabled, capped at two CPU equivalents and uses a pinned SDK. Inspect FullOpts, Tier0 and actual Tier1 labels. Warm-up does not guarantee promotion. Treat synthesized PGO as distinct from a measured dynamic profile.

Run `bash lab/bench.sh` separately with NuGet access for the [BenchmarkDotNet comparisons](lab/Bench/Program.cs). The script uses a dry run, a representative default case and the default suite. Run without other heavy tasks. One writer updates an existing object under a lock or publishes a fresh immutable reference. Readers are not measured. Counter results require the same returned value. Report runtime, configuration, noise, allocation and limits. Neither script uses application data.
