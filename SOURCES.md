# Sources and licenses · Источники и лицензии

[English](README.md) · [Русский](README.ru.md) · [Validation](VALIDATION.md)

## Project-authored · Разработаны в проекте

These 13 skill packages were assembled for this project. Their guides cite technical references. Authorship of a guide does not imply ownership of the referenced APIs, packages or external publications.

В проекте созданы 13 пакетов. Ссылки в справочниках ведут к технической документации и первичным материалам. Внешние библиотеки и публикации сохраняют свои условия использования.

- [modular-monolith-rules](.agents/skills/modular-monolith-rules/SKILL.md)
- [dotnet-architecture-testing](.agents/skills/dotnet-architecture-testing/SKILL.md)
- [csharp-code-standards](.agents/skills/csharp-code-standards/SKILL.md)
- [dotnet-bcl-review](.agents/skills/dotnet-bcl-review/SKILL.md)
- [aspnet-api-review](.agents/skills/aspnet-api-review/SKILL.md)
- [csharp-runtime-internals](.agents/skills/csharp-runtime-internals/SKILL.md)
- [dotnet-optimization-review](.agents/skills/dotnet-optimization-review/SKILL.md)
- [dotnet-concurrency](.agents/skills/dotnet-concurrency/SKILL.md)
- [dotnet-diagnostics](.agents/skills/dotnet-diagnostics/SKILL.md)
- [dotnet-resilience](.agents/skills/dotnet-resilience/SKILL.md)
- [dotnet-postgres](.agents/skills/dotnet-postgres/SKILL.md)
- [dotnet-security](.agents/skills/dotnet-security/SKILL.md)
- [dotnet-testing](.agents/skills/dotnet-testing/SKILL.md)

## Upstream packages · Сторонние навыки

Six skills were adapted and three imported unchanged. The links below pin comparison snapshots. Matching Git blobs establish identical content for the files compared. A comparison revision does not necessarily identify the first installation date or version.

Шесть навыков адаптированы, три перенесены без изменений. Ссылки фиксируют ревизии для сверки. Совпадение хешей Git подтверждает идентичность содержимого соответствующих файлов. Ревизия для сравнения может отличаться от версии при первой установке.

### dotnet/skills

[MIT license · Лицензия MIT](LICENSE-dotnet-skills.txt). The last column counts matching file contents in the initial public version against the linked upstream skill. Последняя колонка показывает, сколько файлов первой публичной версии совпало с исходным набором.

| Upstream · Источник | Status · Статус | Matches · Совпадения |
|---|---|---:|
| [analyzing-dotnet-performance](https://github.com/dotnet/skills/tree/39efde2d4369230af3e5f430c8c65d79e5287ea9/plugins/dotnet-diag/skills/analyzing-dotnet-performance) | Adapted · Адаптирован | 7/8 |
| [microbenchmarking](https://github.com/dotnet/skills/tree/39efde2d4369230af3e5f430c8c65d79e5287ea9/plugins/dotnet-diag/skills/microbenchmarking) | Adapted · Адаптирован | 5/6 |
| [csharp-expert](https://github.com/dotnet/skills/tree/39efde2d4369230af3e5f430c8c65d79e5287ea9/plugins/dotnet/skills/csharp-expert) | Adapted · Адаптирован | 1/2 |
| [csharp-refactoring](https://github.com/dotnet/skills/tree/39efde2d4369230af3e5f430c8c65d79e5287ea9/plugins/dotnet/skills/csharp-refactoring) | Adapted · Адаптирован | 1/2 |
| [dotnet-breaking-changes](https://github.com/dotnet/skills/tree/39efde2d4369230af3e5f430c8c65d79e5287ea9/plugins/dotnet/skills/dotnet-breaking-changes) | Unchanged · Без изменений | 5/5 |
| [msbuild](https://github.com/dotnet/skills/tree/39efde2d4369230af3e5f430c8c65d79e5287ea9/plugins/dotnet/skills/msbuild) | Unchanged · Без изменений | 17/17 |
| [migrate-dotnet10-to-dotnet11](https://github.com/dotnet/skills/tree/39efde2d4369230af3e5f430c8c65d79e5287ea9/plugins/dotnet-upgrade/skills/migrate-dotnet10-to-dotnet11) | Unchanged · Без изменений | 9/9 |

### managedcode/dotnet-skills

[architecture](https://github.com/managedcode/dotnet-skills/tree/48582730a55eac3504a0fec990aeabce958452aa/catalog/Platform/Architecture/skills/architecture) · [MIT](LICENSE-managedcode.txt). The main instructions were adapted. Both reference files, `patterns.md` and `anti-patterns.md`, match upstream.

Основная инструкция адаптирована. Оба справочника с архитектурными шаблонами и типичными ошибками совпадают с оригиналом.

### openai/skills

[aspnet-core](https://github.com/openai/skills/tree/49f948faa9258a0c61caceaf225e179651397431/skills/.curated/aspnet-core) · [Apache 2.0](.agents/skills/aspnet-core/LICENSE.txt). The routing description was edited. The public package omits the icon and its metadata entry. The license and `security-and-identity.md` match the linked revision.

Уточнено описание для выбора навыка, исключены иконка и ссылка на неё. Текст лицензии и справочник по безопасности совпадают с указанной ревизией.

## Technical references · Технические материалы

- [.NET memory model](https://github.com/dotnet/runtime/blob/v10.0.0/docs/design/specs/Memory-model.md) · [C# lock](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/lock)
- [ArchUnitNET](https://archunitnet.readthedocs.io/en/latest/guide/) · [NetArchTest](https://github.com/BenMorris/NetArchTest)
- [PostgreSQL EXPLAIN](https://www.postgresql.org/docs/17/using-explain.html) · [Npgsql COPY](https://www.npgsql.org/doc/copy.html)
- [EF Core connection resiliency](https://learn.microsoft.com/en-us/ef/core/miscellaneous/connection-resiliency) · [Transactional outbox](https://docs.aws.amazon.com/prescriptive-guidance/latest/cloud-design-patterns/transactional-outbox.html)
- [OWASP ASVS](https://owasp.org/www-project-application-security-verification-standard/) · [SLSA verification](https://slsa.dev/spec/v1.2/verifying-artifacts)

The listed licenses cover their respective components. This inventory does not assign a blanket license to the collection.

Указанные лицензии относятся к соответствующим компонентам. Единая лицензия для всего набора не назначена.
