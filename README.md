# .NET skills for Codex

**English** · [Русский](README.ru.md) · [Sources](SOURCES.md) · [Validation](VALIDATION.md) · [Changelog](CHANGELOG.md)

30 Codex skills for C#, ASP.NET Core and Avalonia. Use them to review a module boundary, inspect the code a JIT actually emitted, or test what happens when a worker crashes after committing a transaction. The collection includes runnable .NET 10 examples and reference material in English and Russian.

Eight Avalonia skills cover AXAML, MVVM, threading, performance, platform integration, testing, deployment and accessibility. [Lab and audit in Russian](validation/avalonia/AUDIT.md)

## Install

Copy a complete directory from [.agents/skills](.agents/skills) into your project's `.agents/skills/` or your user directory `~/.codex/skills/`. Keep its `SKILL.md`, references and scripts together. Compare existing versions before replacing them. For the full set, merge the relevant selection rules from [AGENTS.md](AGENTS.md) into your project instructions.

## Try a question

- “Can two modules in one assembly accidentally bypass our dependency test?” Start with [architecture tests](.agents/skills/dotnet-architecture-testing/references/guide.md).
- “Why is my bounded channel retaining extra buffers?” See [concurrency](.agents/skills/dotnet-concurrency/references/guide.md).
- “The client lost the response after commit. Can I retry?” Follow the [failure matrix](.agents/skills/dotnet-resilience/references/guide.md).

## Skill directory

| Task | Skills |
|---|---|
| Architecture and module boundaries | [architecture](.agents/skills/architecture/SKILL.md), [modular-monolith-rules](.agents/skills/modular-monolith-rules/SKILL.md), [dotnet-architecture-testing](.agents/skills/dotnet-architecture-testing/SKILL.md) |
| C# language, conventions and compatibility | [csharp-expert](.agents/skills/csharp-expert/SKILL.md), [csharp-code-standards](.agents/skills/csharp-code-standards/SKILL.md), [csharp-refactoring](.agents/skills/csharp-refactoring/SKILL.md), [dotnet-breaking-changes](.agents/skills/dotnet-breaking-changes/SKILL.md) |
| Standard library and web APIs | [dotnet-bcl-review](.agents/skills/dotnet-bcl-review/SKILL.md), [aspnet-core](.agents/skills/aspnet-core/SKILL.md), [aspnet-api-review](.agents/skills/aspnet-api-review/SKILL.md) |
| IL, JIT and performance | [csharp-runtime-internals](.agents/skills/csharp-runtime-internals/SKILL.md), [analyzing-dotnet-performance](.agents/skills/analyzing-dotnet-performance/SKILL.md), [dotnet-optimization-review](.agents/skills/dotnet-optimization-review/SKILL.md), [microbenchmarking](.agents/skills/microbenchmarking/SKILL.md) |
| Concurrency, diagnostics and recovery | [dotnet-concurrency](.agents/skills/dotnet-concurrency/SKILL.md), [dotnet-diagnostics](.agents/skills/dotnet-diagnostics/SKILL.md), [dotnet-resilience](.agents/skills/dotnet-resilience/SKILL.md) |
| Data, security and testing | [dotnet-postgres](.agents/skills/dotnet-postgres/SKILL.md), [dotnet-security](.agents/skills/dotnet-security/SKILL.md), [dotnet-testing](.agents/skills/dotnet-testing/SKILL.md) |
| Builds and upgrades | [msbuild](.agents/skills/msbuild/SKILL.md), [migrate-dotnet10-to-dotnet11](.agents/skills/migrate-dotnet10-to-dotnet11/SKILL.md) |

## Third-party skills included

This repository ships nine skills from three upstream projects alongside 13 skills developed here. The nine are already in the collection. No separate download is required.

| Upstream project | Adapted here | Included unchanged |
|---|---|---|
| [dotnet/skills](https://github.com/dotnet/skills) | `analyzing-dotnet-performance`, `microbenchmarking`, `csharp-expert`, `csharp-refactoring` | `dotnet-breaking-changes`, `msbuild`, `migrate-dotnet10-to-dotnet11` |
| [managedcode/dotnet-skills](https://github.com/managedcode/dotnet-skills) | `architecture` | — |
| [openai/skills](https://github.com/openai/skills) | `aspnet-core` | — |

See [Sources and licenses](SOURCES.md) for individual source links, comparison revisions and license notices.

## What was checked

In two recorded routing runs, all **68 prompts** matched the expected skill sets in both project and global contexts. The model was explicitly asked to choose skills. The prompts were batched. These scores do not measure automatic activation or task completion.

Separate experiments covered IL and native code, allocation, concurrency, PostgreSQL plans, recovery and release checks. One finding from the recovery lab was that a consumer received an event twice after a crash, but applied its effect once.

## Run a lab

From a checkout on Linux with Bash, tar and Docker, you can run the recovery lab.

```bash
bash .agents/skills/dotnet-resilience/references/lab/run.sh
```

Read the script first. Some labs download images and NuGet packages. They use synthetic data and disposable containers. Keep their database authentication settings out of production. [Validation](VALIDATION.md) includes commands, measurements, negative controls and known limits.

## License

You may use these skills for personal and commercial projects. The [MIT License](LICENSE) lets you copy, modify and distribute original project skills, guides and labs. Include the copyright and permission notices when sharing copies or substantial portions.

For third-party skills, keep the applicable [upstream notices](SOURCES.md). This includes the [Apache 2.0 license for aspnet-core](.agents/skills/aspnet-core/LICENSE.txt). Mark modified Apache-licensed files when redistributing them.
