---
name: dotnet-concurrency
description: Design, implement or review concurrent C#/.NET code. Use for memory ordering, volatile publication, Interlocked and CAS, synchronization, lock ordering, async coordination, concurrent collections, bounded work, backpressure and ExecutionContext ownership. Excludes database isolation, ordinary test design, production incident triage and standalone IL/JIT explanations.
---

# .NET concurrency

Start with the invariant, participants, ownership, lifetime, failure model and the exact point at which an operation takes effect. Identify whether the shared state crosses requests, threads, processes or replicas. Local synchronization covers only participants using the same protocol and instance.

- **Explain:** give a minimal interleaving or happens-before argument. Separate C# guarantees, .NET runtime contracts and observed machine instructions. No experiments needed for a simple API question.
- **Review:** find every read, write and escape, including callbacks, cancellation, exceptions, disposal, cache eviction and shutdown. Show a feasible failing order and the smallest fix. State which invariants remain unverified.
- **Implement:** prefer exclusive ownership, immutable snapshots or a short private lock before a custom atomic algorithm. Preserve return values, exception and cancellation semantics. Document the publication/commit point and design for bounded work.
- **Verify:** read [the decision guide](references/guide.md) for the relevant mechanism. Force the failure with gates, assert the broken control, run the fixed case in both orders, observe all workers and bound waits. Do not use timing or a green stress run as proof.
- **Measure:** [run.sh](references/lab/run.sh) runs disposable Linux Docker probes including IL, JIT, GC and contention. [bench.sh](references/lab/bench.sh) separately restores BenchmarkDotNet and measures uncontended cases. Inspect the scripts, environment and costs first. Use the application workload before recommending a performance change.

## Critical boundaries

1. Separate atomicity, ordering, mutual exclusion and progress. Volatile reads/writes and fences do not combine a read and write. Publish a fully built snapshot and read the reference once. Use CAS for a single conditional transition with retry-safe candidate construction. Check ABA and retry costs.
2. Use one private gate of a consistent static type. Establish a global order for nested locks. Avoid unknown callbacks and I/O inside locks. Never hold a thread-affine lock across await.
3. For async permits acquire before try and release exactly once in finally after successful entry. Bound pending work separately. Define full-queue policy, cancellation ownership, drain, faults and durability. Track every accepted item.
4. Keep side effects out of retryable dictionary factories. Distinguish canceling a wait from canceling a producer. Avoid retaining request state in captured ExecutionContext, queued work, delegates or registrations.
5. Report evidence and limitations. A disassembly sample cannot weaken portable semantics. Allocation rate, retained memory and process RSS answer different questions.

For separate outcomes use dotnet-testing for a test-only request, dotnet-diagnostics for a live incident, csharp-runtime-internals for isolated lowering, microbenchmarking for BenchmarkDotNet, dotnet-postgres for database isolation. Use dotnet-security for native ownership and security boundaries.
