---
name: dotnet-diagnostics
description: Triage .NET runtime incidents, hangs, thread pool starvation, concurrency bugs, memory growth, traces and observability design. Excludes isolated language semantics and microbenchmarks.
---

# Diagnose before changing code

For nontrivial reviews and experiments load [decision table and verification protocol](references/research.md). For a narrow question use only the relevant section. Lab results describe synthetic fixtures. For reproduction in the source repository see docs/lab/run.sh and docs/skill-audit.md. Never assume those files exist in another project.

For instrumentation design only, define the user-visible signal, units, ownership and cardinality. Use ActivitySource for causal spans, Meter counters for totals, histograms for latency, gauges for current state. Do not label metrics with unique request or tenant IDs. Keep audit events separate from sampled traces.

For an incident identify runtime, build, operating system, resource quotas, period, input and baseline. Prefer existing telemetry. Protect sensitive dumps and traces. Collect only authorized, bounded evidence.

- Latency: separate queue time, CPU work, database and downstream waits. Correlate percentiles with throughput and failures. Compare like-for-like load.
- Hang: inspect thread counts, queue length and multiple stack samples. Distinguish lock cycles, sync-over-async, pool starvation and slow I/O. Trace ownership, cancellation and lock order. Reproduce races with gates, not sleeps.
- Memory: compare allocation rate, post-GC live bytes, committed heap, native memory and RSS. Use counters for trend, traces for allocation sites and a controlled heap snapshot for retention roots. Avoid forcing GC in production as a diagnostic shortcut.
- CPU: sample before optimizing. Correlate stacks with workload and tiered compilation. Use csharp-runtime-internals only if generated code is material.

For each hypothesis state an observation that would disprove it. Report evidence, uncertainty, smallest fix and regression signal. Do not claim a cause from one snapshot. [Diagnostics](https://learn.microsoft.com/dotnet/core/diagnostics/).
