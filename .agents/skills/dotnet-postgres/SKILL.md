---
name: dotnet-postgres
description: Review .NET persistence with PostgreSQL, Npgsql, EF Core or Dapper. Use for SQL translation, query plans, indexes, transactions, concurrency, migrations, row-level tenant isolation, MVCC, VACUUM, query statistics, keyset pagination, prepared and compiled queries, batch inserts and binary COPY.
---

# Persistence decisions

For nontrivial reviews and experiments load [decision table and verification protocol](references/research.md). For a narrow question use only the relevant section. Lab results describe synthetic fixtures. For reproduction in the source repository see docs/lab/run.sh and docs/skill-audit.md. Never assume those files exist in another project.

Check installed provider and server versions, schema ownership, actual SQL and transaction boundaries. Do not add a persistence library merely because this skill is selected.

- Use EF Core for tracked changes when useful. Project only needed fields, use no tracking for read-only results where appropriate, inspect generated SQL and round trips. Do not run overlapping operations on one DbContext. Use Dapper or Npgsql for deliberate SQL control with parameterized values. Pass the current transaction explicitly where required.
- Separate a shared data source from a per-operation connection. Dispose readers and connections, propagate cancellation, and avoid returning lazy results after disposal. Keep external waits outside transactions.
- Verify tenant filters, composite uniqueness and foreign keys. For PostgreSQL RLS check effective role, owner and BYPASSRLS behavior, USING and WITH CHECK. If using a session setting, establish it transaction-locally on the same connection before access. Verify missing context fails closed. Test pooled reuse across tenants and background jobs.
- Match indexes to predicates, ordering and selectivity. Compare representative data, statistics and actual plans in isolated fixtures. EXPLAIN ANALYZE executes the statement. Never use it blindly on live writes. Check write amplification and locking during rollout.
- Define the invariant before choosing isolation or locks. Use conditional writes or uniqueness for races. Retry a whole transaction only for classified transient failures with bounded attempts and safe effects. Reconcile uncertain commits by durable operation ID.
- Test additive migration, backfill, compatibility during mixed versions and recovery before removing columns. State what requires a real provider.

Report observed SQL, affected invariant and evidence. [PostgreSQL RLS](https://www.postgresql.org/docs/current/ddl-rowsecurity.html).

For performance and MVCC investigations follow the [workload guide](references/performance/guide.md). Capture representative skew, actual plans and blocked backends before changing indexes or timeouts. Use [the isolated fixture](references/performance/lab/run.sh) only for explicitly requested experiments. For durable replay across service restarts use dotnet-resilience.
