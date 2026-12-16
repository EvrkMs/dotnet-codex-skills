---
name: dotnet-testing
description: Design, write, run or review .NET tests for C# behavior, HTTP contracts, real database integration, migrations and deterministic concurrency. Excludes BenchmarkDotNet and build infrastructure failures.
---

# Test behavior

For nontrivial reviews and experiments load [decision table and verification protocol](references/research.md). For a narrow question use only the relevant section. Lab results describe synthetic fixtures. For reproduction in the source repository see docs/lab/run.sh and docs/skill-audit.md. Never assume those files exist in another project.

Inspect existing test projects, SDK, target frameworks, runner, fixtures and CI commands. Preserve existing framework. For a test plan only, state the oracle and isolation required. For a bug fix, reproduce before changing code when feasible.

- Unit: isolate the decision. Include the ordinary input, boundary and a counterexample. Prefer TimeProvider and controlled task completion over wall-clock sleeps. Assert observable state, not call choreography.
- HTTP: use existing WebApplicationFactory or isolated Kestrel. Disable redirects when verifying authentication. Assert status, headers, body and absence of writes on rejection. Include two synthetic tenants and the same local ID.
- Database: use a disposable instance of the production provider for SQL translation, transactions, migrations, uniqueness and RLS. Check clean creation and upgrade from the previous schema. Use the application role. Never apply destructive fixtures to shared databases.
- Races: coordinate independent participants with explicit gates. Exercise both completion orders, cancellation and repeated delivery. Bound the wait, observe all tasks and verify final invariants. Test rollback and the unknown-result case after commit.
- Regression: run the narrowest relevant tests first, then affected suites for each target. Confirm tests were discovered and count skipped cases. Distinguish failed assertions from infrastructure failures. Do not silently substitute an in-memory provider or weaken assertions.

Return command, environment, counts, untested paths and changes needed for reproducibility. [Provider selection](https://learn.microsoft.com/ef/core/testing/choosing-a-testing-strategy).
