# Failure matrix for a .NET modular monolith

## Command ownership

Identify who can accept a command, when the client may consider it committed and which record is authoritative. A request ID for tracing, an idempotency key for a logical operation, an aggregate revision and a message ID serve different purposes. Keep the same operation key across attempts. Verify current authorization before replaying data. Scope uniqueness by tenant, operation and relevant caller or resource. Keep a versioned semantic input fingerprint, status, result or durable result reference, and retention policy. Never store raw secrets for comparison.

| Interruption | Recovery decision | Test oracle |
|---|---|---|
| Before commit | Roll back claim, effect and outbox together. Allow a later safe attempt | No partial records |
| Concurrent identical calls | Let a unique constraint arbitrate. Bound the wait or expose an in-progress result | One mutation and one stable result |
| Key reused with different semantic input | Reject without side effects. Keep the first result | Conflicting request cannot overwrite or retrieve another outcome |
| Commit sent, outcome unknown | Reconcile against authoritative storage using the original key, with a fresh transaction. If still uncertain return pending and reconcile later | A timeout never triggers an unconditional second debit or compensation |
| Reply lost after commit | Authorize and replay the recorded outcome | Same result ID across processes |
| Worker crashes after send | Retry with stable event ID. Consumer commits inbox and local mutation together | Duplicate delivery, one consumer effect |
| External effect without a transaction | Use provider idempotency or query by durable reference. Escalate unresolved cases | No blind repeat when the provider cannot confirm |
| Deduplication expired | Define the maximum replay horizon including delayed queues, disaster recovery and support replays | Old retries are rejected or reconciled deliberately |

The [fixture](lab/Program.cs) uses a single operation type and one integer as its complete input. In PostgreSQL Read Committed a conflicting insert can wait for another transaction. A following statement gets a new snapshot. When no row can be found after a conflict, distinguish deletion, expiry, authorization and stale reads explicitly. Do not generalize this branch to other isolation levels. Avoid check-then-insert, process-only locks, or independent transactions for the claim and effect. With EF Core review execution strategies and transaction replay as one unit. Do not put an external side effect in a replayable delegate.

## Durable work

- Persist event ID, aggregate identity and version, tenant, payload schema and next attempt alongside the business change. Keep storage owned by the originating module. Use a short claim transaction with a bounded batch, stable ordering and lease expiry for multiple publishers. Release database locks before network calls. Only the current lease holder may mark completion. Preserve per-aggregate order when required. Never infer commit order from sequence values.
- Record an inbox key per consumer and event. Distinguish duplicate, out-of-order and unknown schema. Acknowledge after commit. A second external effect needs its own durable intent or provider deduplication. Reconcile poison messages through bounded attempts, quarantine, audited replay and schema handling. Bound retention using the replay horizon.
- Monitor backlog count, oldest unfinished age, retry exhaustion, duplicate ratio, unknown results, open circuits and drain time. Keep operation IDs in protected logs or traces rather than metric labels.

## Budget and isolation

Choose an end-to-end deadline from the caller SLA. Reserve time for queueing, cleanup and responding. Use monotonic time for elapsed budgets. Each attempt including backoff must fit the remaining budget. Respect caller cancellation and applicable Retry-After. Bound attempts and randomize backoff, for example uniform delay from zero to min(cap, base × 2^retryIndex) with saturating arithmetic. Avoid layered retries. Three total attempts at each of three layers can produce 27 calls. Inspect the configured .NET HTTP resilience handler and SDK before adding a policy. Disable retries for unsafe operations unless replay safety is established. Hedging duplicates work in parallel and needs the same proof.

A breaker protects a failure domain. Set a sampling window, failure ratio and minimum sample size against traffic, classify errors, limit half-open probes and measure recovery. Do not count business rejection as dependency outage. Bulkheads partition connection and concurrency budgets by dependency. Bound queues and reject overload without unbounded waiting. Per-process limits multiply across replicas. Fallback data needs a defined freshness contract. Never bypass authorization on dependency failure.

Stop new work before shutdown. Drain with an independent bounded token. Persist progress before claiming success. Forced process termination may skip StopAsync. Reacquire expired leases and reconcile ambiguous sends. A durable workflow spans restarts. A local channel alone cannot provide this guarantee.

## Saga and compensation

Use a Saga for independent owners whose local commits cannot be made atomic and where intermediate states are acceptable. Persist step transitions, retry and compensation keys, deadlines, point of no return, and manual reconciliation. An unknown outcome requires evidence before compensation. Reverse a specific reservation conditionally, preserving concurrent work. Never restore an old aggregate snapshot over newer updates. Compensation can also time out, so it must be idempotent and observable. If no acceptable intermediate state or compensation exists, revisit ownership before extraction.

## Lab

From the guide directory run `bash lab/run.sh` in Linux with Docker, tar, registry and NuGet access. The SDK publishes into a temporary volume. PostgreSQL uses temporary storage and trust only in a network-disabled container. Test clients share its network namespace. The runner verifies expected exit codes 81–85, database effects, actual blocked concurrent requests, repeated delivery and compensation. A simulated provider remains unknown across a restart. Require a held reservation and one submission until an explicit refusal authorizes compensation. It uses separate transactions in one database, one dispatcher, a simulated acknowledgement gap and a deterministic [policy model](lab/Policy.cs). It does not exercise a broker, a real lost COMMIT packet, live HTTP resilience middleware, multiple dispatchers or production credentials.

[EF Core unknown commit](https://learn.microsoft.com/en-us/ef/core/miscellaneous/connection-resiliency) · [Outbox](https://docs.aws.amazon.com/prescriptive-guidance/latest/cloud-design-patterns/transactional-outbox.html) · [HTTP resilience](https://learn.microsoft.com/en-us/dotnet/core/resilience/http-resilience) · [Jitter](https://aws.amazon.com/builders-library/timeouts-retries-and-backoff-with-jitter/) · [Saga](https://learn.microsoft.com/en-us/azure/architecture/patterns/saga) · [Bulkhead](https://learn.microsoft.com/en-us/azure/architecture/patterns/bulkhead).
