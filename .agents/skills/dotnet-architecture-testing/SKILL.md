---
name: dotnet-architecture-testing
description: Design, implement or review executable architecture tests for C#/.NET module and layer boundaries, forbidden dependencies, dependency cycles, contract leaks and composition rules. Use for ArchUnitNET, NetArchTest, Roslyn boundary diagnostics or MSBuild reference policies. Exclude general architecture design, build failures and ordinary behavioral tests.
---

# Executable .NET architecture boundaries

Start with the requested invariant. Identify the caller, owner, allowed surface and exception (usually the composition root). A module can span projects or share one assembly. Inspect the actual solution, test runner, target frameworks, imports and DI roots before selecting a mechanism. Do not invent a layer policy from folder names.

- **Explain or compare:** use the [decision guide](references/guide.md). State what each observation proves, one blind spot and the cheapest falsifying example. No installation required.
- **Review:** trace one forbidden path to a source location, evaluated edge, public signature or live registration. Verify test discovery, nonempty selectors, full module coverage and the effect of exclusions. Report untested configurations separately.
- **Implement:** encode a small allowed graph, use compiler visibility first, then choose checks below. Preserve the existing runner and package policy. Add a passing control and a deliberate violation in an isolated fixture. Confirm the expected diagnostic and green recovery. Never leave the application broken.
- **Reproduce:** read the [fixture notes](references/guide.md#reproduction) before running [run.sh](references/lab/run.sh) with Bash and local Docker. Keep output outside the skill. Use only the needed slice when adapting it. The fixture deliberately compiles invalid code and grants a temporary role extra access in a disposable database.

## Select by evidence

1. For a forbidden reference even without use, evaluate ProjectReference per configuration and TFM, include imports, normalize full paths, map owners, and find cycles. For a shared assembly inspect type dependencies instead.
2. For compiled code select explicit module assemblies, test namespace segments and assert nonempty origin and target. For source-only references use Roslyn symbols. Require a separate runtime check for strings, reflection and dynamic dispatch.
3. For public contracts walk parameters, return values, arrays, generic arguments and reachable DTOs with cycle protection. Include public members, base types, interfaces and constraints relevant to the policy. Keep exposed ORM types distinct from private implementation details.
4. For composition resolve the real registration set in a scope. Verify ownership, multiplicity and lifetime. For table ownership exercise the actual non-owner role in an isolated database with both allowed and denied controls.
5. Report command, configuration, scope size, offending edge, rule ID, positive/negative outcomes and remaining gaps. Reject empty runs. Exemptions require a narrow edge, reason and removal condition.

Use modular-monolith-rules for deciding boundaries, dotnet-testing for general test execution, dotnet-postgres for database semantics and dotnet-breaking-changes for released API compatibility when those are separate requested outcomes.
