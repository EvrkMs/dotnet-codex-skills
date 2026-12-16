# Runtime diagnosis and observability

Record deployment, runtime, CPU quota, GC mode, input distribution and timestamps. Start with a user-visible symptom. Keep a comparable baseline. Do not collect memory dumps from customer processes without explicit authorization and protected storage.

## Evidence ladder

| Observation | Candidate explanation | Next test | Counterexample |
|---|---|---|---|
| High allocation rate and stable live heap | Temporary churn | Allocation trace by type and call stack | High RSS alone does not establish churn |
| Live bytes rise after comparable full collections | Retention | Compare object counts and root chains at equal workload | Bounded cache still warming |
| RSS grows while live heap stays flat | Native buffers, committed pages, stacks, mappings | Compare GC committed bytes with process and OS data | GC counters omit native allocations |
| Queue grows, throughput stalls, CPU below quota | ThreadPool starvation | Compare thread growth and repeated blocked stacks | Backlog may live in a downstream connection pool |
| Two operations never finish | Wait cycle or abandoned signal | Trace ownership and continuations across multiple snapshots | A slow dependency may still make progress |
| p99 rises with stable CPU | Queueing, remote service, retries or pool waits | Trace acquisition, actual execution and response separately | One averaged duration conceals the tail |

## Capture procedure

1. Start with available counters. For a local process use dotnet-counters monitor --process-id PID --counters System.Runtime when installed. Record allocation, collections, heap, queue, worker count and throughput over the same interval. Confirm actual metric names for the tool version.
2. For hangs compare several dotnet-stack report --process-id PID snapshots. Build a wait graph. Include locks held across callbacks, semaphore permits, synchronous waits and queue completion. A single stack sample cannot distinguish slow progress from a deadlock.
3. For CPU or allocation sites collect a short authorized trace using dotnet-trace with the appropriate provider. Check sampling and dropped events. For retained objects prefer comparable snapshots. A gcdump collection itself can pause a process. For root analysis use an authorized dump and gcroot. Avoid forcing GC in service code.
4. Design a deterministic reproduction. Stop both participants after reading the same state and release writes in both orders. Use RunContinuationsAsynchronously to prevent inline continuation surprises, a bounded wait, cancellation and finally cleanup. Do not change minimum worker counts without evidence.
5. Replay the same mix and concurrency after one change. Compare completed work, latency distribution, failures and resource cost. Include cold start separately. Do not declare improvement from a single mean.

## Instrumentation contract

Use ActivitySource for causal work and Meter for aggregates. Record histograms with explicit units. Count accepted, completed, rejected and retried operations separately. Track queue age and depth. Restrict dimensions to bounded sets such as route template and outcome. Keep raw user IDs, SQL text and credentials out of metric labels. An absent listener can produce a null Activity. Monitoring must not control business behavior.

In docs/lab the MeterListener observes two wins across two controlled interleavings. A strong list root keeps a byte array alive across a forced collection. After removal the weak reference dies. The current-thread allocation delta includes bookkeeping, not just payload. A single queue sample is a smoke check, not starvation evidence. No live-service latency or incident is claimed.

[Starvation](https://learn.microsoft.com/dotnet/core/diagnostics/debug-threadpool-starvation) · [Retention](https://learn.microsoft.com/dotnet/core/diagnostics/debug-memory-leak) · [Metrics](https://learn.microsoft.com/dotnet/core/diagnostics/metrics-instrumentation) · [Tracing](https://learn.microsoft.com/dotnet/core/diagnostics/distributed-tracing-instrumentation-walkthroughs)
