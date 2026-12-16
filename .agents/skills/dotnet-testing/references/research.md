# Test design for modular .NET applications

Start with the invariant and the smallest boundary that can falsify it. A green check at a narrower boundary cannot establish correctness at a broader one.

| Claim | Fixture | Failure oracle |
|---|---|---|
| Permission requires four independent facts | Pure function with all 16 combinations | Any acceptance outside the single all-true combination |
| Cookie status and validation | Kestrel, no automatic redirects, real authentication middleware | Wrong status, content type or handler side effect |
| Migration preserves existing rows | PostgreSQL, preseeded old schema and normal application role | Lost rows, invalid defaults, incorrect owner privileges |
| Two writes cannot win on one version | Explicit interleaving gates plus conditional update | Two successful changes or changed version after rejection |
| Tenant state cannot leak through pooling | One physical backend reused for A/B/A | Different backend invalidates reuse evidence. Visible rows before binding the next tenant fail the test |

## Procedure

1. Read the actual test runner and framework. Separate discovery, startup, assertion, teardown and infrastructure failures. Do not equate exit code zero with test discovery. For a console harness check the success marker and assertion counts.
2. Unit tests should derive expected outcomes independently. Vary one condition at a time near the boundary. Include empty, stale and duplicate data. Add a negative control by changing a fixture to violate one invariant in a disposable copy. The test should fail for that reason.
3. For HTTP pin the client behavior. Disable redirects and shared cookies for independent users. Assert both status and absence of writes. Test invalid input with an authorized caller or a preceding 403 can hide missing validation. For authentication failures use an otherwise valid DTO.
4. For migrations test fresh install and upgrade separately. Seed the prior supported version. Verify indexes, grants, defaults and old-client behavior after rollout. Transaction rollback is not evidence that an independently committed migration can be reversed. Rehearse restore on synthetic data.
5. For concurrency have both operations observe the same initial state. Gate their writes, then release in both orders. Bound all waits. Await losers and assert state and side effects. A real PostgreSQL race also needs two physical connections, separate contexts and a server timeout. A one-connection pool serializes the test. Do not infer database isolation from Interlocked.
6. Keep unrelated tests independent. Use a disposable database per suite and isolated keys per case. Do not rely on an outer transaction to undo a write through another connection. Prefer a real provider for translation, isolation and constraints.

## Evidence

In docs/lab, Program.cs forces both orderings and checks a single winning version per pair. The SQL fixture performs a stale update sequentially. The provider test covers physical reuse. WebProbe exercises 20 HTTP calls and 29 checks. These are isolated contract tests, not coverage of a production service. Use fixtures from the current project if these paths are absent.

[EF Core test strategy](https://learn.microsoft.com/en-us/ef/core/testing/choosing-a-testing-strategy) · [ASP.NET integration tests](https://learn.microsoft.com/aspnet/core/test/integration-tests)
