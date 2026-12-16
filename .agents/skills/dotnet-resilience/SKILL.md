---
name: dotnet-resilience
description: Design, implement or review reliable .NET operations across timeouts, retries, restarts and redelivery. Use for idempotency keys, unknown commit outcomes, transactional Outbox/Inbox, fault isolation, retry budgets, circuit breakers, durable shutdown, Saga and compensation. Exclude local synchronization, SQL tuning and ordinary API binding.
---

# Reliable operations in .NET

Start with the business invariant, authorization scope, irreversible effect, durable evidence and owner of recovery. Trace the operation from acceptance to the last external effect. Separate an absent reply from confirmed failure. Prefer one local transaction for one owner. Do not introduce a broker or Saga without a boundary that requires it.

- **Explain or design:** draw the state transitions and decide what the caller sees on duplicate, conflicting input, concurrent execution, cancellation, timeout after commit and permanent failure. Use the [failure matrix](references/guide.md).
- **Review:** inspect actual schema constraints, transaction enlistment, durable operation IDs, token ownership, middleware, SDK and worker retries. Report a concrete failing sequence, observable impact, smallest repair and verification. Identify the retry owner and calculate worst-case attempts across layers.
- **Implement:** bind operation identity to authenticated scope, semantic request and retention window. Reserve it atomically, write state and outbox together, then replay an authorized stored outcome. Acknowledge only after durable handoff. Deduplicate each consumer effect in its own transaction. Do not promise exactly-once transport.
- **Protect dependencies:** enforce one end-to-end budget, bounded retries with jitter only for transient replay-safe work, partition capacity and isolate slow dependencies. Bound pending work. Stop admission, drain within the shutdown grace period and recover unfinished leases on restart.
- **Verify:** force conflicts with separate connections and interrupt before commit, after commit before response, and after consumer commit before acknowledgement. Restart using the same store. Assert actual effects and returned IDs, not just status codes. For isolated reproduction see [run.sh](references/lab/run.sh) and the [lab constraints](references/guide.md#lab). Never run fault injection against shared data.

Use dotnet-postgres for SQL-level isolation, dotnet-concurrency for in-process synchronization, dotnet-testing for test-only requests and dotnet-diagnostics for live incident triage. Preserve existing library versions and deployment assumptions.
