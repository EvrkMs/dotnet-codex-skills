# .NET architecture test decision guide

## Define a falsifiable rule

Record a policy as (source owner, dependency kind, destination owner, allowed surface, exceptions). Distinguish **can reference**, **uses**, **exposes**, **resolves** and **can write**. A rule about one does not establish the others. Start with actual module inventory. Assign every production project to exactly one owner or an explicit shared category. Report unknown projects. In a single assembly map types to modules by namespace segments or attributes. Do not infer a module from a source folder alone.

In a shared assembly enumerate production types independently of the rule selectors. Require exactly one owner or explicit shared category per type. Fail on zero or multiple matches. Test a partial namespace move while other types still match the previous namespace. A nonempty selector alone misses this change.

Example policy for a modular monolith, subject to repository decisions:

| From | Allowed | Negative control |
|---|---|---|
| Orders implementation | Own internals and Stock.Contracts | Orders references Stock implementation, even unused |
| Orders.Domain | Domain values and approved primitives | Method constructs a persistence type |
| Stock.Contracts | Stable transport types | DTO exposes an ORM entity or a deferred query |
| Composition root | Explicit registration entry points | Extra handler for a single-owner port |
| Orders DB role | Own writes, approved reads | Direct UPDATE on a Stock table |

Use a module graph for extraction constraints and a type graph for intra-module layers. A cycle between modules may exist without a cycle between individual projects when callers reference separate contract assemblies. Aggregate outgoing cross-module edges by owner before detecting module cycles. Retain the original source and target as evidence. Do not count the composition root's legitimate wiring as an application module edge.

## Choose the narrowest observation

### References and compilation

- Evaluate each trusted project with `dotnet msbuild <project> -getItem:ProjectReference -p:Configuration=Release -p:TargetFramework=<tfm>` after restore where package imports matter. Repeat for supported configurations, target frameworks and relevant runtime properties. Capture FullPath and metadata. Distinguish a build-only edge (ReferenceOutputAssembly=false) from a compiler reference. Evaluation alone misses items created by executing targets. Investigate actual compiler inputs when the distinction matters. Package, binary and generated references need separate inventory.
- Use normalized full paths as keys. Reject unresolved owners. Check the direct allowlist, then walk the graph for cycles and prohibited transitive reachability separately. Use DFS with an active stack and completed set or strongly connected components. Print one concrete path per violation. The tiny fixture uses unique basenames and a path copy, unsuitable for large graphs.
- Use separate assemblies plus internal types where boundaries warrant it. Inspect InternalsVisibleTo and public registration helpers. An internal class remains accessible within the same assembly. Namespace segregation needs another guard. A negative compilation fixture must fail with the intended diagnostic, never merely a nonzero exit.
- Do not use Assembly.GetReferencedAssemblies alone for unused project edges. See [graph and compilation fixture](lab/inside.sh) and [PE metadata check](lab/Probe/Program.cs).

### Compiled type dependencies

Load explicit marker assemblies from all relevant modules, including destinations. Avoid relying on currently loaded assemblies. Verify at least one marker per module and unexpected missing types. Compare inclusion of nested namespaces, generated types and excluded test helpers. Test a sibling namespace with a common prefix. Treat failed metadata loading as a failed test.

[Probe](lab/Probe/Program.cs) uses ArchUnitNET for reusable type selections and a two-edge cycle witness. NetArchTest.Rules provides a short negative namespace rule. Both matched the same seven cases in the fixture. Prefer the library already supported by the repository. For a new rule, compare diagnostic precision, selection, load compatibility and regression cases before adding a dependency. Do not introduce both libraries to the product because this lab compares them.

### Symbols, public contracts and generated code

- Choose Roslyn for source locations, compile-time-only names or rules that should fail inside the compiler. Resolve symbols and ownership, not text. Check assembly identity as well as namespace. Define whether generated code participates. Make diagnostics deterministic under concurrent analysis. Cover aliases, generic names, attributes, extension methods, implicit calls and partial declarations when they matter.
- The [sample analyzer](lab/Analyzer/Rule.cs) is intentionally narrow. It visits explicit simple names bound to named types in one assembly and excludes generated code. It does not cover every alias, inferred operation, dynamic invocation or string. Its direct SDK references are for the pinned CLI fixture only. For distribution choose a supported compiler host and test each intended IDE/build environment.
- Inspect published types and interfaces at the boundary. Walk methods, constructors, properties, indexers, events, fields, constraints, base types, element types and generic arguments. Check reachable public DTO members using a visited set and a named DTO scope. Avoid recursion through arbitrary framework internals. Bound traversal for expanding generic shapes and report incomplete coverage. Include inherited surfaces and serializer-specific exposure where relevant. A forbidden type in a private method body is a different rule from a public contract leak.
- For ORM leakage use the actual mapped entity inventory when possible. A type suffix is insufficient. The fixture uses an example namespace, arrays and IQueryable. Its DTO recursion covers selected properties only. A DTO exposed through object or runtime polymorphism needs contract/serialization tests.

### Composition and storage

Use application registration extensions in a test host with isolated dependencies, validate scopes, create a scope and enumerate the full set for each constrained port. Verify keyed registrations, open generic closures and decorators as applicable. Distinguish deliberate multi-handler events from a single owner. Avoid starting background workers or real external connections just to inspect registration.

Run [database controls](lab/ownership.sql) only against a disposable provider. Verify effective roles, grants, inherited memberships, schema privileges and any approved procedure paths. Test allowed behavior, denied writes, unchanged state and a positive mutation proving the test can detect excessive access. An application sharing one credential across modules gives the database no independent module identity. SQL privileges, tenant RLS and authorization are distinct properties.

## Regression protocol

1. Capture the baseline with selected modules, type counts, configuration, runner and discovered tests. An empty selector is a setup error.
2. Inject one forbidden edge in a disposable fixture. Assert the rule ID and offending pair or source location. Verify the authorized counterpart passes. Restore and rerun.
3. Add test discovery and a dedicated CI job or existing test filter. Include new modules by default. For legacy debt allow only named edges with owner and expiry. Detect unused exceptions. Never suppress a whole namespace to fix one violation.
4. Report what remains invisible, including runtime string dispatch, unresolved modules, raw SQL and configurations outside the matrix.

## Reproduction

Run `bash lab/run.sh` from this guide's directory with Linux Docker, Bash, tar and registry/NuGet access. SDK and PostgreSQL images are digest-pinned. Package restore uses a committed lock file. The build container runs as UID 1654 with no capabilities. The PostgreSQL fixture uses temporary storage and trust authentication only inside a network-disabled disposable container. Never adapt its authentication settings to a shared server. Expected compiler errors CS0122 and MOD001 are asserted and followed by successful builds. The script exits nonzero on failed controls. There is no dependency on an application solution.

## Primary references

[MSBuild evaluated items](https://learn.microsoft.com/en-us/visualstudio/msbuild/evaluate-items-and-properties) · [internal](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/internal) · [nameof](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/nameof) · [Roslyn analyzers](https://learn.microsoft.com/en-us/dotnet/csharp/roslyn-sdk/tutorials/how-to-write-csharp-analyzer-code-fix) · [ArchUnitNET guide](https://archunitnet.readthedocs.io/en/latest/guide/) · [NetArchTest.Rules](https://github.com/BenMorris/NetArchTest) · [PostgreSQL privileges](https://www.postgresql.org/docs/17/ddl-priv.html).
