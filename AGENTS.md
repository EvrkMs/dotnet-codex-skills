## Choosing skills

Use the most specific applicable skill for each distinct outcome. Respect explicit requests. Read one copy of a mirrored skill, preferring the project version. Use the host's available skill reader or open SKILL.md directly. Never recursively route back to a skill already handling the same question. Load only relevant references. If an optional specialist is absent, use available tools and disclose actual gaps.

| Intent | Primary skill | Boundary |
|---|---|---|
| General architecture | architecture | modular-monolith-rules owns module contracts, data ownership and extraction |
| Executable module or layer rules | dotnet-architecture-testing | Enforce dependency graphs, contract surfaces and composition. Use dotnet-testing for behavior and msbuild for build failures |
| C# implementation | csharp-code-standards | dotnet-bcl-review for library selection. csharp-expert only for language questions or unresolved routing |
| Structural change | csharp-refactoring | dotnet-breaking-changes for external callers. Complete requested behavior changes separately in the same task with regression tests |
| Web API | aspnet-api-review | aspnet-core for UI, general hosting and other ASP.NET models |
| Defensive C# security review | dotnet-security | security-threat-model for explicitly requested threat models. security-best-practices excludes C# |
| Test design and execution | dotnet-testing | Use the repo's existing framework and actual provider where semantics matter |
| In-process synchronization and concurrent design | dotnet-concurrency | Shared-state correctness, publication, lock protocols and bounded producers. Test-only requests stay with dotnet-testing, isolated lowering with csharp-runtime-internals |
| Durable operation recovery and dependency failures | dotnet-resilience | Idempotency, unknown commits, retries, Outbox/Inbox, redelivery, Saga and compensation. Database mechanics stay with dotnet-postgres |
| CI/CD trust and release gates | dotnet-security | Build failures stay with msbuild. PostgreSQL migration mechanics stay with dotnet-postgres |
| PostgreSQL and .NET persistence | dotnet-postgres | Includes EF Core, Dapper, Npgsql, concurrency and RLS |
| Runtime incident, hang, telemetry | dotnet-diagnostics | For a specific language mechanism, use csharp-runtime-internals |
| Broad performance scan | analyzing-dotnet-performance | dotnet-optimization-review for tradeoffs, microbenchmarking for actual BenchmarkDotNet work |
| Build infrastructure or binlog | msbuild | Ordinary build/test commands do not need a specialist |
| Migrate net10.0 to net11.0 | migrate-dotnet10-to-dotnet11 | Only on explicit upgrade requests. Check actual versions, preserve pins otherwise |

Record reproducible findings during investigations. Keep raw data separate, avoid secrets. Do not start benchmarks or install dependencies merely to explain an API.

For mixed requests select by outcome, not by keywords. A deterministic race test belongs to dotnet-testing. Diagnosis of a running hang belongs to dotnet-diagnostics. Database isolation belongs to dotnet-postgres. Review of authority across layers belongs to dotnet-security. Combine specialists only for independent deliverables. For unrelated questions select no project specialist.


## Avalonia


- avalonia-ui — Implement or debug Avalonia AXAML controls, styles, themes, templates and binding paths. Exclude app composition, accessibility reviews and performance measurements.
- avalonia-architecture — Design Avalonia MVVM composition, DI scopes, commands, navigation and lifetime across windows and single-view hosts. Exclude general backend architecture.
- avalonia-threading — Resolve Avalonia UI dispatcher affinity, async command ordering, cancellation and stale completions. Exclude plain .NET synchronization and test-only tasks.
- avalonia-performance — Measure Avalonia frame cost, layout, virtualization, Skia native memory, binding allocations and UI retention. Exclude isolated CLR lowering and build size comparisons.
- avalonia-platforms — Adapt Avalonia runtime behavior to Windows, macOS, Linux X11 or Wayland, Android, iOS and browser hosts. Exclude packaging and release automation.
- avalonia-testing — Author and review Avalonia UI tests using Headless, input simulation, visual regression or native window automation. Exclude plain .NET tests and implementing production fixes.
- avalonia-deployment — Publish Avalonia artifacts, compare Native AOT versus JIT startup and size, check trimming, RID assets, installers and rollback. Exclude MSBuild import failures and CI trust policy.
- avalonia-accessibility — Audit or implement Avalonia keyboard navigation, automation peers, accessible names, screen reader behavior and focus management. Exclude web WCAG work.
