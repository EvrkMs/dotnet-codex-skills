# PostgreSQL workload review

Start with the invariant and SQL emitted by the real provider. Capture engine and client versions, role and RLS, pool settings, transaction lifetime, tenant distribution, schema, cache state, request count, result bytes and latency. Separate connection acquisition, server execution, network, materialization and serialization. Use a disposable instance for changes. Never enable extensions or change server-wide settings on a shared target as part of a routine review.

### Query and index decisions

1. Group normalized expensive statements by total impact, calls, mean time, rows, buffer reads, temporary writes and WAL using pg_stat_statements where already authorized. Record the measurement window and reset time. Avoid global resets, sensitive text and cross-tenant exposure. Inspect the blocking chain before treating wall time as CPU.
2. Collect representative parameter sets for small and dominant tenants. Inspect statistics age, nulls, common values, skew and column correlation. Compare estimates with actual rows per loop. Multiply actual rows by loops for repeated work. Do not sum inclusive parent and child buffer figures. Compare plan shapes under prepared and unprepared execution when skew matters. Generic and parameter-sensitive plans may differ.
3. In an isolated fixture use EXPLAIN (ANALYZE, BUFFERS, TIMING OFF) for actual plans. This executes the query. A rollback does not undo every effect, including sequence consumption and external calls. Check residual filters, join cardinalities, spills, sort methods and heap fetches. A sequential scan can be appropriate for a dominant tenant.
4. Match B-tree leading equality columns and ordered range to the access path. Test INCLUDE against its write and storage cost. Index-only plans still depend on visibility. Consider partial indexes only when predicates imply the condition, including parameterization. Compare GIN for supported containment operators, GiST for matching range/spatial operations and BRIN for correlated large heaps. Verify operator classes and real plans before adopting them.
5. For deep paging enforce a unique stable order with a tie-breaker, tenant scope and explicit null handling. Continue from the last returned tuple using the same direction. Bind the cursor to filters and authorization. Mixed directions require a matching comparison. Test insertions, deletes and mutable keys. A cursor alone cannot recreate a consistent historical snapshot.

### MVCC and concurrency

Observe two physical backends and both write orders. Hold the first transaction open until the second actually waits, using pg_blocking_pids with a timeout. Check affected rows, SQLSTATE, commit outcome and the final record. Retry classified failures at the transaction boundary only. Distinguish stale revision, authorization rejection and unknown commit. Prefer deterministic lock order. Avoid network calls during a transaction.

Check long-running snapshots, idle transactions, replication slots and cleanup progress before changing autovacuum. Compare dead tuple estimates with an isolated inspection if warranted. Standard VACUUM allows reuse and updates visibility information. It need not shrink the file. ANALYZE refreshes planner statistics. Do not copy disabled autovacuum from the synthetic fixture.

### Client measurements

Use identical DTOs, filters, ordering and results. Compare command count first, including N+1 and split-query round trips. Capture generated SQL. Warm model construction and pools separately. Reuse prepared statements on the intended physical connection. Test compiled EF queries against one model, keeping query shapes stable and inputs parameterized. Avoid sharing DbContext across concurrent commands. Track server costs separately from client CPU and memory. Per-thread allocation deltas omit other threads. Never span an await with such counters.

For ingestion compare equivalent constraints, index maintenance, batch size, transaction boundary and checksum. Explicitly complete binary COPY and dispose it before commit. Test rollback and bad rows separately. Use staging and a set-based merge when per-row conflict semantics matter. Do not infer update semantics from an insert-only test.

[Lab runner](lab/run.sh) launches a disposable PostgreSQL instance and .NET client. Run with Bash, Docker, tar and NuGet access. The [seed](lab/setup.sql) preloads statistics and enables pgstattuple only here. The [probe](lab/Program.cs) checks backend blocking, snapshots, keyset and offset, prepared and compiled projections and write paths. Use only in isolation. Pooling, concurrent HTTP load, replica failover and production RLS plans are outside this fixture.

[MVCC maintenance](https://www.postgresql.org/docs/17/routine-vacuuming.html) · [pg_stat_statements](https://www.postgresql.org/docs/17/pgstatstatements.html) · [Npgsql COPY](https://www.npgsql.org/doc/copy.html) · [Compiled queries](https://learn.microsoft.com/en-us/ef/core/performance/advanced-performance-topics) · [Pagination](https://learn.microsoft.com/en-us/ef/core/querying/pagination).
