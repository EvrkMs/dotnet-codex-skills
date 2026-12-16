# PostgreSQL ownership, query plans and transactions

## Choose by semantics

| Need | Starting point | Verify |
|---|---|---|
| Aggregate changes and relationships | EF Core tracked unit of work | Scope, generated SQL, change tracking, update conflicts, query count |
| Read projection | EF Core Select and AsNoTracking for read-only entities | Server translation, pagination order and index fit |
| Explicit SQL and small projections | Dapper with typed named parameters | Null mapping, exact cardinality, transaction, timeout and cancellation via CommandDefinition |
| Protocol-specific behavior or shared transaction | NpgsqlDataSource, connection and explicit transaction | Lifetime, reset, disposal order, pooled physical connection reuse |

Do not choose Dapper from performance claims alone. Compare identical projections, round trips, serialization and warmed pools. Avoid concurrent operations on a single DbContext. Do not let a deferred reader outlive its connection.

## Tenant isolation

Use composite keys and foreign keys where identifiers are local. Grant the application the minimum operations, separately from ownership. Verify role membership, effective role, BYPASSRLS and owner behavior, including FORCE ROW LEVEL SECURITY if owner access is relevant. Check policy composition, not just individual clauses. RLS does not turn a client-supplied tenant ID into authenticated identity.

In docs/lab/tenant.sql the non-owner role has SELECT, INSERT and UPDATE. The policy checks visible rows with USING and new values with WITH CHECK. Missing or cleared current_setting is converted to NULL, making the comparison non-true. The application must derive the bound tenant from trusted context. Never grant untrusted users arbitrary SQL on that connection.

Bind tenant inside a fresh transaction using parameterized set_config with local scope. Use the same connection and transaction in Dapper and EF via UseTransactionAsync. End the transaction before returning the connection. Test commit, rollback, exception and cancellation. A single physical backend makes stale session state observable. A successful test on fresh connections alone gives weak evidence.

## Writes and rollout

- For optimistic concurrency update by tenant, key and expected revision. Zero affected rows can mean stale state, absence or inaccessible data. Do not reveal foreign records to distinguish the cases.
- For cross-row invariants prefer declarative constraints, or choose isolation and locking that cover all participating writes. Under Read Committed two statements can see different committed states. Use a consistent lock order. For serialization failure 40001 and deadlock 40P01, retry a whole retry-safe transaction with a bounded policy. A lost response during commit requires reconciliation by durable operation ID.
- Roll out compatible additions first, backfill in bounded chunks, verify before tightening constraints, retire old readers before drops. Consider lock acquisition as well as rewrite cost. CREATE INDEX CONCURRENTLY cannot run in an ordinary transaction block. Check for invalid indexes after interrupted builds.
- Evaluate EXPLAIN with representative cardinality and skew. Compare estimated rows to actual rows per loop. Inspect residual filters, sorts, buffer hits and reads. An index scan is not automatically optimal. For writes EXPLAIN ANALYZE executes the statement. Use isolated fixtures.

## Lab interpretation

PostgreSQL 17.12 selected records_pkey on (tenant,id) for one row among 10,000. Three buffer hits describe this plan only. The A/B/A test uses maximum pool size one, checks backend identity, absence of unbound rows and matching revisions in Dapper and EF Core. It does not simulate two concurrent database writers, production skew, migrations through a production framework or failover.

[RLS](https://www.postgresql.org/docs/17/ddl-rowsecurity.html) · [Isolation](https://www.postgresql.org/docs/17/transaction-iso.html) · [Plans](https://www.postgresql.org/docs/17/using-explain.html) · [Npgsql](https://www.npgsql.org/doc/basic-usage.html) · [EF transactions](https://learn.microsoft.com/ef/core/saving/transactions) · [Dapper](https://github.com/DapperLib/Dapper)
