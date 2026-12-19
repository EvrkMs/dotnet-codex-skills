# Sources and licenses · Источники и лицензии

[English](README.md) · [Русский](README.ru.md) · [Validation](VALIDATION.md)

## Project-authored · Разработаны в проекте

These 21 skill packages were assembled for this project. Their guides cite technical references. Authorship of a guide does not imply ownership of the referenced APIs, packages or external publications.

В проекте создан 21 пакет. Ссылки в справочниках ведут к технической документации и первичным материалам. Внешние библиотеки и публикации сохраняют свои условия использования.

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

- [avalonia-accessibility](.agents/skills/avalonia-accessibility/SKILL.md)
- [avalonia-architecture](.agents/skills/avalonia-architecture/SKILL.md)
- [avalonia-deployment](.agents/skills/avalonia-deployment/SKILL.md)
- [avalonia-performance](.agents/skills/avalonia-performance/SKILL.md)
- [avalonia-platforms](.agents/skills/avalonia-platforms/SKILL.md)
- [avalonia-testing](.agents/skills/avalonia-testing/SKILL.md)
- [avalonia-threading](.agents/skills/avalonia-threading/SKILL.md)
- [avalonia-ui](.agents/skills/avalonia-ui/SKILL.md)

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
## Technical references · Источники исследований

The index groups **662 distinct URLs** by topic. It covers external technical links recorded in the skill packages and project research, including API catalogs and material inherited from upstream. Each URL appears once in the index. Version-specific links are kept separate. The lists exclude sample addresses, license boilerplate and unexpanded URL templates.

В указателе **662 разных URL** из пакетов навыков и материалов исследований. Включены каталоги API и ссылки из заимствованных инструкций. Одинаковые адреса объединены, ссылки на разные версии сохранены. Адреса из учебных примеров, тексты лицензий и незаполненные шаблоны URL в подсчёт не входят.

Links after a source point to the files that cite it. “Research notes” marks additional references from the preparation work. Community posts helped frame questions. The experiments and their limitations are documented in [VALIDATION.md](VALIDATION.md). Inclusion does not mean every linked API was tested or that every remote page is still available.

После источника указаны файлы, где он упоминается. Пометка «Материалы исследования» обозначает дополнительные ссылки из работы над набором. Обсуждения сообщества помогли сформулировать вопросы. Результаты экспериментов и ограничения приведены в [VALIDATION.md](VALIDATION.md). Перечень ссылок не означает, что каждый API протестирован или каждая страница по-прежнему доступна.

### Local evidence · Собственные эксперименты

[Architecture](.agents/skills/dotnet-architecture-testing/references/lab) · [IL/JIT](.agents/skills/dotnet-concurrency/references/lab/Probe/Ops.cs) · [BenchmarkDotNet](.agents/skills/dotnet-concurrency/references/lab/Bench/Program.cs) · [Concurrency](.agents/skills/dotnet-concurrency/references/lab/Probe/Program.cs) · [PostgreSQL](.agents/skills/dotnet-postgres/references/performance/lab) · [Recovery](.agents/skills/dotnet-resilience/references/lab) · [Security](.agents/skills/dotnet-security/references/lab) · [Delivery](.agents/skills/dotnet-security/references/delivery/lab) · [Routing](validation)

### External sources · Внешние источники

<details>
<summary>Architecture and testing · Архитектура и тесты (21)</summary>

- [laputan.org/mud/](http://www.laputan.org/mud/) — [architecture/anti-patterns.md](.agents/skills/architecture/references/anti-patterns.md)
- [archunitnet.readthedocs.io/en/latest/guide/](https://archunitnet.readthedocs.io/en/latest/guide/) — [dotnet-architecture-testing/guide.md](.agents/skills/dotnet-architecture-testing/references/guide.md)
- [blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html) — [architecture/patterns.md](.agents/skills/architecture/references/patterns.md)
- [BenMorris/NetArchTest](https://github.com/BenMorris/NetArchTest) — [dotnet-architecture-testing/guide.md](.agents/skills/dotnet-architecture-testing/references/guide.md)
- [aspnet/core/test/integration-tests](https://learn.microsoft.com/aspnet/core/test/integration-tests) — [aspnet-core/testing-performance-and-operations.md](.agents/skills/aspnet-core/references/testing-performance-and-operations.md), [dotnet-testing/research.md](.agents/skills/dotnet-testing/references/research.md)
- [ef/core/testing/choosing-a-testing-strategy](https://learn.microsoft.com/ef/core/testing/choosing-a-testing-strategy) — [dotnet-testing/SKILL.md](.agents/skills/dotnet-testing/SKILL.md)
- [system.reflection.metadata.metadatareader.assemblyreferences](https://learn.microsoft.com/en-us/dotnet/api/system.reflection.metadata.metadatareader.assemblyreferences) · Research notes / Материалы исследования
- [dotnet/architecture/](https://learn.microsoft.com/en-us/dotnet/architecture/) — [architecture/patterns.md](.agents/skills/architecture/references/patterns.md)
- [dotnet/core/extensions/dependency-injection/service-registration](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/service-registration) · Research notes / Материалы исследования
- [dotnet/csharp/language-reference/keywords/internal](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/internal) — [dotnet-architecture-testing/guide.md](.agents/skills/dotnet-architecture-testing/references/guide.md)
- [dotnet/csharp/language-reference/operators/nameof](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/nameof) — [dotnet-architecture-testing/guide.md](.agents/skills/dotnet-architecture-testing/references/guide.md)
- [dotnet/csharp/roslyn-sdk/tutorials/how-to-write-csharp-analyzer-code-fix](https://learn.microsoft.com/en-us/dotnet/csharp/roslyn-sdk/tutorials/how-to-write-csharp-analyzer-code-fix) — [dotnet-architecture-testing/guide.md](.agents/skills/dotnet-architecture-testing/references/guide.md)
- [ef/core/testing/choosing-a-testing-strategy](https://learn.microsoft.com/en-us/ef/core/testing/choosing-a-testing-strategy) — [dotnet-testing/research.md](.agents/skills/dotnet-testing/references/research.md)
- [visualstudio/msbuild/evaluate-items-and-properties](https://learn.microsoft.com/en-us/visualstudio/msbuild/evaluate-items-and-properties) — [dotnet-architecture-testing/guide.md](.agents/skills/dotnet-architecture-testing/references/guide.md)
- [samnewman.io/blog/2015/04/07/microservices-for-greenfield/](https://samnewman.io/blog/2015/04/07/microservices-for-greenfield/) — [architecture/anti-patterns.md](.agents/skills/architecture/references/anti-patterns.md)
- [domainlanguage.com/ddd/reference/](https://www.domainlanguage.com/ddd/reference/) — [architecture/patterns.md](.agents/skills/architecture/references/patterns.md)
- [jimmybogard.com/vertical-slice-architecture/](https://www.jimmybogard.com/vertical-slice-architecture/) — [architecture/patterns.md](.agents/skills/architecture/references/patterns.md)
- [nuget.org/packages/NetArchTest.Rules](https://www.nuget.org/packages/NetArchTest.Rules) · Research notes / Материалы исследования
- [nuget.org/packages/NetArchTest.Rules/1.3.2](https://www.nuget.org/packages/NetArchTest.Rules/1.3.2) · Research notes / Материалы исследования
- [nuget.org/packages/TngTech.ArchUnitNET](https://www.nuget.org/packages/TngTech.ArchUnitNET) · Research notes / Материалы исследования
- [nuget.org/packages/TngTech.ArchUnitNET/0.13.5](https://www.nuget.org/packages/TngTech.ArchUnitNET/0.13.5) · Research notes / Материалы исследования

</details>

<details>
<summary>IL, JIT, GC and performance · IL, JIT, GC и производительность (11)</summary>

- [devblogs.microsoft.com/dotnet/performance-improvements-in-net-10/](https://devblogs.microsoft.com/dotnet/performance-improvements-in-net-10/) — [dotnet-optimization-review/research.md](.agents/skills/dotnet-optimization-review/references/research.md)
- [devblogs.microsoft.com/dotnet/performance-improvements-in-net-8/](https://devblogs.microsoft.com/dotnet/performance-improvements-in-net-8/) — [dotnet-optimization-review/research.md](.agents/skills/dotnet-optimization-review/references/research.md)
- [devblogs.microsoft.com/dotnet/understanding-the-cost-of-csharp-delegates/](https://devblogs.microsoft.com/dotnet/understanding-the-cost-of-csharp-delegates/) — [dotnet-optimization-review/research.md](.agents/skills/dotnet-optimization-review/references/research.md)
- [devblogs.microsoft.com/dotnet/understanding-the-whys-whats-and-whens-of-valuetask/](https://devblogs.microsoft.com/dotnet/understanding-the-whys-whats-and-whens-of-valuetask/) — [dotnet-optimization-review/research.md](.agents/skills/dotnet-optimization-review/references/research.md)
- [devblogs.microsoft.com/premier-developer/managed-object-internals-part-4-fields-layout/](https://devblogs.microsoft.com/premier-developer/managed-object-internals-part-4-fields-layout/) — [dotnet-optimization-review/research.md](.agents/skills/dotnet-optimization-review/references/research.md)
- [dotnet/runtime/blob/v10.0.0/src/libraries/System.Private.CoreLib/src/System/Runtime/InteropServices/CollectionsMarshal.cs](https://github.com/dotnet/runtime/blob/v10.0.0/src/libraries/System.Private.CoreLib/src/System/Runtime/InteropServices/CollectionsMarshal.cs) — [dotnet-optimization-review/research.md](.agents/skills/dotnet-optimization-review/references/research.md)
- [Maoni0/mem-doc](https://github.com/Maoni0/mem-doc) — [dotnet-optimization-review/research.md](.agents/skills/dotnet-optimization-review/references/research.md)
- [dotnet/core/extensions/logger-message-generator](https://learn.microsoft.com/dotnet/core/extensions/logger-message-generator) — [dotnet-optimization-review/research.md](.agents/skills/dotnet-optimization-review/references/research.md)
- [system.gc.getallocatedbytesforcurrentthread](https://learn.microsoft.com/en-us/dotnet/api/system.gc.getallocatedbytesforcurrentthread) · Research notes / Материалы исследования
- [dotnet/core/runtime-config/compilation](https://learn.microsoft.com/en-us/dotnet/core/runtime-config/compilation) — [dotnet-optimization-review/research.md](.agents/skills/dotnet-optimization-review/references/research.md)
- [dotnet/standard/serialization/system-text-json/reflection-vs-source-generation](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/reflection-vs-source-generation) — [dotnet-bcl-review/services.md](.agents/skills/dotnet-bcl-review/references/services.md), [dotnet-optimization-review/research.md](.agents/skills/dotnet-optimization-review/references/research.md)

</details>

<details>
<summary>Concurrency and memory ordering · Конкурентность и модель памяти (22)</summary>

- [docs.kernel.org/kernel-hacking/false-sharing.html](https://docs.kernel.org/kernel-hacking/false-sharing.html) — [dotnet-concurrency/guide.md](.agents/skills/dotnet-concurrency/references/guide.md)
- [dotnet/runtime/blob/main/docs/design/specs/Memory-model.md](https://github.com/dotnet/runtime/blob/main/docs/design/specs/Memory-model.md) · Research notes / Материалы исследования
- [dotnet/runtime/blob/v10.0.0/docs/design/specs/Memory-model.md](https://github.com/dotnet/runtime/blob/v10.0.0/docs/design/specs/Memory-model.md) — [dotnet-concurrency/guide.md](.agents/skills/dotnet-concurrency/references/guide.md)
- [system.threading.lock?view=net-10.0](https://learn.microsoft.com/dotnet/api/system.threading.lock?view=net-10.0) — [dotnet-bcl-review/async.md](.agents/skills/dotnet-bcl-review/references/async.md)
- [system.threading.tasks.task?view=net-10.0](https://learn.microsoft.com/dotnet/api/system.threading.tasks.task?view=net-10.0) — [dotnet-bcl-review/async.md](.agents/skills/dotnet-bcl-review/references/async.md)
- [system.collections.concurrent.concurrentdictionary-2.getoradd](https://learn.microsoft.com/en-us/dotnet/api/system.collections.concurrent.concurrentdictionary-2.getoradd) — [dotnet-concurrency/guide.md](.agents/skills/dotnet-concurrency/references/guide.md)
- [system.threading.asynclocal-1](https://learn.microsoft.com/en-us/dotnet/api/system.threading.asynclocal-1) — [dotnet-concurrency/guide.md](.agents/skills/dotnet-concurrency/references/guide.md)
- [system.threading.executioncontext.suppressflow](https://learn.microsoft.com/en-us/dotnet/api/system.threading.executioncontext.suppressflow) — [dotnet-concurrency/guide.md](.agents/skills/dotnet-concurrency/references/guide.md)
- [system.threading.interlocked.compareexchange](https://learn.microsoft.com/en-us/dotnet/api/system.threading.interlocked.compareexchange) — [dotnet-concurrency/guide.md](.agents/skills/dotnet-concurrency/references/guide.md)
- [system.threading.lock](https://learn.microsoft.com/en-us/dotnet/api/system.threading.lock) · Research notes / Материалы исследования
- [system.threading.semaphoreslim](https://learn.microsoft.com/en-us/dotnet/api/system.threading.semaphoreslim) — [dotnet-concurrency/guide.md](.agents/skills/dotnet-concurrency/references/guide.md)
- [system.threading.semaphoreslim?view=net-10.0](https://learn.microsoft.com/en-us/dotnet/api/system.threading.semaphoreslim?view=net-10.0) · Research notes / Материалы исследования
- [system.threading.tasks.task.configureawait](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.configureawait) · Research notes / Материалы исследования
- [system.threading.tasks.task.waitasync](https://learn.microsoft.com/en-us/dotnet/api/system.threading.tasks.task.waitasync) — [dotnet-concurrency/guide.md](.agents/skills/dotnet-concurrency/references/guide.md)
- [system.threading.volatile](https://learn.microsoft.com/en-us/dotnet/api/system.threading.volatile) — [dotnet-concurrency/guide.md](.agents/skills/dotnet-concurrency/references/guide.md)
- [dotnet/core/extensions/channels](https://learn.microsoft.com/en-us/dotnet/core/extensions/channels) — [dotnet-bcl-review/async.md](.agents/skills/dotnet-bcl-review/references/async.md), [dotnet-concurrency/guide.md](.agents/skills/dotnet-concurrency/references/guide.md)
- [dotnet/csharp/language-reference/keywords/volatile](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/volatile) · Research notes / Материалы исследования
- [dotnet/csharp/language-reference/language-specification/variables](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-specification/variables) — [dotnet-concurrency/guide.md](.agents/skills/dotnet-concurrency/references/guide.md)
- [dotnet/csharp/language-reference/statements/lock](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/lock) — [dotnet-concurrency/guide.md](.agents/skills/dotnet-concurrency/references/guide.md)
- [dotnet/fundamentals/runtime-libraries/system-threading-readerwriterlockslim](https://learn.microsoft.com/en-us/dotnet/fundamentals/runtime-libraries/system-threading-readerwriterlockslim) — [dotnet-concurrency/guide.md](.agents/skills/dotnet-concurrency/references/guide.md)
- [raw.githubusercontent.com/dotnet/runtime/v10.0.0/docs/design/specs/Memory-model.md](https://raw.githubusercontent.com/dotnet/runtime/v10.0.0/docs/design/specs/Memory-model.md) · Research notes / Материалы исследования
- [raw.githubusercontent.com/dotnet/runtime/v10.0.0/src/libraries/System.Threading.Channels/src/System/Threading/Channels/BoundedChannel.cs](https://raw.githubusercontent.com/dotnet/runtime/v10.0.0/src/libraries/System.Threading.Channels/src/System/Threading/Channels/BoundedChannel.cs) · Research notes / Материалы исследования

</details>

<details>
<summary>PostgreSQL and data access · PostgreSQL и доступ к данным (17)</summary>

- [DapperLib/Dapper](https://github.com/DapperLib/Dapper) — [dotnet-postgres/research.md](.agents/skills/dotnet-postgres/references/research.md)
- [ef/core/saving/transactions](https://learn.microsoft.com/ef/core/saving/transactions) — [dotnet-postgres/research.md](.agents/skills/dotnet-postgres/references/research.md)
- [ef/core/performance/advanced-performance-topics](https://learn.microsoft.com/en-us/ef/core/performance/advanced-performance-topics) — [dotnet-postgres/guide.md](.agents/skills/dotnet-postgres/references/performance/guide.md)
- [ef/core/querying/pagination](https://learn.microsoft.com/en-us/ef/core/querying/pagination) — [dotnet-postgres/guide.md](.agents/skills/dotnet-postgres/references/performance/guide.md)
- [npgsql.org/doc/basic-usage.html](https://www.npgsql.org/doc/basic-usage.html) — [dotnet-postgres/research.md](.agents/skills/dotnet-postgres/references/research.md)
- [npgsql.org/doc/copy.html](https://www.npgsql.org/doc/copy.html) — [dotnet-postgres/guide.md](.agents/skills/dotnet-postgres/references/performance/guide.md)
- [npgsql.org/doc/performance.html](https://www.npgsql.org/doc/performance.html) · Research notes / Материалы исследования
- [postgresql.org/docs/17/ddl-alter.html](https://www.postgresql.org/docs/17/ddl-alter.html) · Research notes / Материалы исследования
- [postgresql.org/docs/17/ddl-priv.html](https://www.postgresql.org/docs/17/ddl-priv.html) — [dotnet-architecture-testing/guide.md](.agents/skills/dotnet-architecture-testing/references/guide.md)
- [postgresql.org/docs/17/ddl-rowsecurity.html](https://www.postgresql.org/docs/17/ddl-rowsecurity.html) — [dotnet-postgres/research.md](.agents/skills/dotnet-postgres/references/research.md)
- [postgresql.org/docs/17/explicit-locking.html](https://www.postgresql.org/docs/17/explicit-locking.html) · Research notes / Материалы исследования
- [postgresql.org/docs/17/indexes-multicolumn.html](https://www.postgresql.org/docs/17/indexes-multicolumn.html) · Research notes / Материалы исследования
- [postgresql.org/docs/17/pgstatstatements.html](https://www.postgresql.org/docs/17/pgstatstatements.html) — [dotnet-postgres/guide.md](.agents/skills/dotnet-postgres/references/performance/guide.md)
- [postgresql.org/docs/17/routine-vacuuming.html](https://www.postgresql.org/docs/17/routine-vacuuming.html) — [dotnet-postgres/guide.md](.agents/skills/dotnet-postgres/references/performance/guide.md)
- [postgresql.org/docs/17/transaction-iso.html](https://www.postgresql.org/docs/17/transaction-iso.html) — [dotnet-postgres/research.md](.agents/skills/dotnet-postgres/references/research.md)
- [postgresql.org/docs/17/using-explain.html](https://www.postgresql.org/docs/17/using-explain.html) — [dotnet-postgres/research.md](.agents/skills/dotnet-postgres/references/research.md)
- [postgresql.org/docs/current/ddl-rowsecurity.html](https://www.postgresql.org/docs/current/ddl-rowsecurity.html) — [dotnet-postgres/SKILL.md](.agents/skills/dotnet-postgres/SKILL.md)

</details>

<details>
<summary>Failure recovery · Восстановление после сбоев (9)</summary>

- [aws.amazon.com/builders-library/timeouts-retries-and-backoff-with-jitter/](https://aws.amazon.com/builders-library/timeouts-retries-and-backoff-with-jitter/) — [dotnet-resilience/guide.md](.agents/skills/dotnet-resilience/references/guide.md)
- [docs.aws.amazon.com/prescriptive-guidance/latest/cloud-design-patterns/transactional-outbox.html](https://docs.aws.amazon.com/prescriptive-guidance/latest/cloud-design-patterns/transactional-outbox.html) — [dotnet-resilience/guide.md](.agents/skills/dotnet-resilience/references/guide.md)
- [aspnet/core/fundamentals/host/hosted-services](https://learn.microsoft.com/aspnet/core/fundamentals/host/hosted-services) — [aspnet-core/realtime-grpc-and-background-work.md](.agents/skills/aspnet-core/references/realtime-grpc-and-background-work.md)
- [aspnet/core/fundamentals/host/hosted-services](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/host/hosted-services) · Research notes / Материалы исследования
- [aspnet/core/fundamentals/host/hosted-services?view=aspnetcore-10.0](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/host/hosted-services?view=aspnetcore-10.0) — [aspnet-api-review/operations.md](.agents/skills/aspnet-api-review/references/operations.md)
- [azure/architecture/patterns/bulkhead](https://learn.microsoft.com/en-us/azure/architecture/patterns/bulkhead) — [dotnet-resilience/guide.md](.agents/skills/dotnet-resilience/references/guide.md)
- [azure/architecture/patterns/saga](https://learn.microsoft.com/en-us/azure/architecture/patterns/saga) — [dotnet-resilience/guide.md](.agents/skills/dotnet-resilience/references/guide.md)
- [dotnet/core/resilience/http-resilience](https://learn.microsoft.com/en-us/dotnet/core/resilience/http-resilience) — [dotnet-resilience/guide.md](.agents/skills/dotnet-resilience/references/guide.md)
- [ef/core/miscellaneous/connection-resiliency](https://learn.microsoft.com/en-us/ef/core/miscellaneous/connection-resiliency) — [dotnet-resilience/guide.md](.agents/skills/dotnet-resilience/references/guide.md)

</details>

<details>
<summary>Security and delivery · Безопасность и выпуск (39)</summary>

- [cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html](https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html) — [dotnet-security/research.md](.agents/skills/dotnet-security/references/research.md)
- [docs.docker.com/build/building/best-practices/](https://docs.docker.com/build/building/best-practices/) — [dotnet-security/research.md](.agents/skills/dotnet-security/references/research.md)
- [docs.docker.com/build/building/secrets/](https://docs.docker.com/build/building/secrets/) — [dotnet-security/guide.md](.agents/skills/dotnet-security/references/delivery/guide.md), [dotnet-security/research.md](.agents/skills/dotnet-security/references/research.md)
- [docs.github.com/en/actions/reference/security/secure-use](https://docs.github.com/en/actions/reference/security/secure-use) — [dotnet-security/guide.md](.agents/skills/dotnet-security/references/delivery/guide.md)
- [OWASP/ASVS/releases/download/latest/OWASP_Application_Security_Verification_Standard_5.0.0_en.csv](https://github.com/OWASP/ASVS/releases/download/latest/OWASP_Application_Security_Verification_Standard_5.0.0_en.csv) · Research notes / Материалы исследования
- [kubernetes.io/docs/concepts/security/pod-security-standards/](https://kubernetes.io/docs/concepts/security/pod-security-standards/) — [dotnet-security/research.md](.agents/skills/dotnet-security/references/research.md)
- [kubernetes.io/docs/concepts/services-networking/network-policies/](https://kubernetes.io/docs/concepts/services-networking/network-policies/) — [dotnet-security/research.md](.agents/skills/dotnet-security/references/research.md)
- [aspnet/core/blazor/security/](https://learn.microsoft.com/aspnet/core/blazor/security/) — [aspnet-core/ui-blazor.md](.agents/skills/aspnet-core/references/ui-blazor.md)
- [aspnet/core/security/](https://learn.microsoft.com/aspnet/core/security/) — [aspnet-core/security-and-identity.md](.agents/skills/aspnet-core/references/security-and-identity.md)
- [aspnet/core/security/anti-request-forgery](https://learn.microsoft.com/aspnet/core/security/anti-request-forgery) — [dotnet-security/SKILL.md](.agents/skills/dotnet-security/SKILL.md), [dotnet-security/research.md](.agents/skills/dotnet-security/references/research.md)
- [aspnet/core/security/authentication/identity](https://learn.microsoft.com/aspnet/core/security/authentication/identity) — [aspnet-core/security-and-identity.md](.agents/skills/aspnet-core/references/security-and-identity.md)
- [aspnet/core/security/authorization/introduction](https://learn.microsoft.com/aspnet/core/security/authorization/introduction) — [aspnet-core/security-and-identity.md](.agents/skills/aspnet-core/references/security-and-identity.md)
- [aspnet/core/security/authorization/resourcebased](https://learn.microsoft.com/aspnet/core/security/authorization/resourcebased) — [dotnet-security/SKILL.md](.agents/skills/dotnet-security/SKILL.md), [dotnet-security/research.md](.agents/skills/dotnet-security/references/research.md)
- [aspnet/core/security/data-protection/configuration/overview](https://learn.microsoft.com/aspnet/core/security/data-protection/configuration/overview) — [dotnet-security/research.md](.agents/skills/dotnet-security/references/research.md)
- [aspnet/core/security/anti-request-forgery?view=aspnetcore-10.0](https://learn.microsoft.com/en-us/aspnet/core/security/anti-request-forgery?view=aspnetcore-10.0) — [aspnet-api-review/access.md](.agents/skills/aspnet-api-review/references/access.md)
- [aspnet/core/security/authentication/api-endpoint-auth?view=aspnetcore-10.0](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/api-endpoint-auth?view=aspnetcore-10.0) — [aspnet-api-review/http.md](.agents/skills/aspnet-api-review/references/http.md), [aspnet-api-review/tests.md](.agents/skills/aspnet-api-review/references/tests.md)
- [aspnet/core/security/authentication/cookie?view=aspnetcore-10.0](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/cookie?view=aspnetcore-10.0) — [aspnet-api-review/access.md](.agents/skills/aspnet-api-review/references/access.md)
- [aspnet/core/security/authentication/identity-api-authorization?view=aspnetcore-10.0](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity-api-authorization?view=aspnetcore-10.0) — [aspnet-api-review/access.md](.agents/skills/aspnet-api-review/references/access.md), [aspnet-api-review/features.md](.agents/skills/aspnet-api-review/references/features.md)
- [aspnet/core/security/authorization/iauthorizationpolicyprovider?view=aspnetcore-10.0](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/iauthorizationpolicyprovider?view=aspnetcore-10.0) — [aspnet-api-review/access.md](.agents/skills/aspnet-api-review/references/access.md)
- [aspnet/core/security/authorization/policies?view=aspnetcore-10.0](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/policies?view=aspnetcore-10.0) — [aspnet-api-review/access.md](.agents/skills/aspnet-api-review/references/access.md), [aspnet-api-review/tests.md](.agents/skills/aspnet-api-review/references/tests.md)
- [aspnet/core/security/authorization/resourcebased?view=aspnetcore-10.0](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/resourcebased?view=aspnetcore-10.0) — [aspnet-api-review/access.md](.agents/skills/aspnet-api-review/references/access.md)
- [aspnet/core/security/cors?view=aspnetcore-10.0](https://learn.microsoft.com/en-us/aspnet/core/security/cors?view=aspnetcore-10.0) — [aspnet-api-review/access.md](.agents/skills/aspnet-api-review/references/access.md)
- [aspnet/core/security/data-protection/configuration/overview?view=aspnetcore-10.0](https://learn.microsoft.com/en-us/aspnet/core/security/data-protection/configuration/overview?view=aspnetcore-10.0) — [aspnet-api-review/access.md](.agents/skills/aspnet-api-review/references/access.md), [dotnet-security/research.md](.agents/skills/dotnet-security/references/research.md)
- [microsoft.aspnetcore.identity.passwordhasher-1?view=aspnetcore-10.0](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.identity.passwordhasher-1?view=aspnetcore-10.0) — [dotnet-security/research.md](.agents/skills/dotnet-security/references/research.md)
- [system.security.cryptography.aesgcm.encrypt?view=net-10.0](https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.aesgcm.encrypt?view=net-10.0) — [dotnet-security/research.md](.agents/skills/dotnet-security/references/research.md)
- [dotnet/core/tools/dotnet-publish](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-publish) · Research notes / Материалы исследования
- [dotnet/standard/native-interop/best-practices](https://learn.microsoft.com/en-us/dotnet/standard/native-interop/best-practices) — [dotnet-security/research.md](.agents/skills/dotnet-security/references/research.md)
- [dotnet/standard/serialization/binaryformatter-security-guide](https://learn.microsoft.com/en-us/dotnet/standard/serialization/binaryformatter-security-guide) — [dotnet-security/research.md](.agents/skills/dotnet-security/references/research.md)
- [dotnet/standard/serialization/system-text-json/polymorphism](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/polymorphism) — [dotnet-security/research.md](.agents/skills/dotnet-security/references/research.md)
- [dotnet/standard/unsafe-code/best-practices](https://learn.microsoft.com/en-us/dotnet/standard/unsafe-code/best-practices) — [dotnet-security/research.md](.agents/skills/dotnet-security/references/research.md)
- [ef/core/managing-schemas/migrations/applying](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying) — [dotnet-security/guide.md](.agents/skills/dotnet-security/references/delivery/guide.md)
- [nuget/concepts/auditing-packages](https://learn.microsoft.com/en-us/nuget/concepts/auditing-packages) — [dotnet-security/research.md](.agents/skills/dotnet-security/references/research.md)
- [nuget/consume-packages/package-source-mapping](https://learn.microsoft.com/en-us/nuget/consume-packages/package-source-mapping) — [dotnet-security/research.md](.agents/skills/dotnet-security/references/research.md)
- [nuget/concepts/auditing-packages](https://learn.microsoft.com/nuget/concepts/auditing-packages) — [dotnet-security/research.md](.agents/skills/dotnet-security/references/research.md)
- [owasp.org/Top10/2025/](https://owasp.org/Top10/2025/) — [dotnet-security/research.md](.agents/skills/dotnet-security/references/research.md)
- [owasp.org/www-project-application-security-verification-standard/](https://owasp.org/www-project-application-security-verification-standard/) — [dotnet-security/research.md](.agents/skills/dotnet-security/references/research.md)
- [pages.nist.gov/800-63-4/sp800-63b.html](https://pages.nist.gov/800-63-4/sp800-63b.html) — [dotnet-security/research.md](.agents/skills/dotnet-security/references/research.md)
- [slsa.dev/spec/v1.2/](https://slsa.dev/spec/v1.2/) — [dotnet-security/research.md](.agents/skills/dotnet-security/references/research.md)
- [slsa.dev/spec/v1.2/verifying-artifacts](https://slsa.dev/spec/v1.2/verifying-artifacts) — [dotnet-security/guide.md](.agents/skills/dotnet-security/references/delivery/guide.md)

</details>

<details>
<summary>ASP.NET Core and HTTP · ASP.NET Core и HTTP (51)</summary>

- [dotnet/AspNetCore.Docs/tree/main/aspnetcore](https://github.com/dotnet/AspNetCore.Docs/tree/main/aspnetcore) — [aspnet-core/source-map.md](.agents/skills/aspnet-core/references/source-map.md)
- [dotnet/AspNetCore.Docs/tree/main/aspnetcore/breaking-changes](https://github.com/dotnet/AspNetCore.Docs/tree/main/aspnetcore/breaking-changes) — [aspnet-core/versioning-and-upgrades.md](.agents/skills/aspnet-core/references/versioning-and-upgrades.md)
- [aspnet/core/](https://learn.microsoft.com/aspnet/core/) — [aspnet-core/source-map.md](.agents/skills/aspnet-core/references/source-map.md), [aspnet-core/stack-selection.md](.agents/skills/aspnet-core/references/stack-selection.md)
- [aspnet/core/blazor/](https://learn.microsoft.com/aspnet/core/blazor/) — [aspnet-core/stack-selection.md](.agents/skills/aspnet-core/references/stack-selection.md), [aspnet-core/ui-blazor.md](.agents/skills/aspnet-core/references/ui-blazor.md)
- [aspnet/core/blazor/fundamentals/](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/) — [aspnet-core/ui-blazor.md](.agents/skills/aspnet-core/references/ui-blazor.md)
- [aspnet/core/data/](https://learn.microsoft.com/aspnet/core/data/) — [aspnet-core/data-state-and-services.md](.agents/skills/aspnet-core/references/data-state-and-services.md)
- [aspnet/core/fundamentals/](https://learn.microsoft.com/aspnet/core/fundamentals/) — [aspnet-core/program-and-pipeline.md](.agents/skills/aspnet-core/references/program-and-pipeline.md)
- [aspnet/core/fundamentals/app-state](https://learn.microsoft.com/aspnet/core/fundamentals/app-state) — [aspnet-core/data-state-and-services.md](.agents/skills/aspnet-core/references/data-state-and-services.md)
- [aspnet/core/fundamentals/configuration/](https://learn.microsoft.com/aspnet/core/fundamentals/configuration/) — [aspnet-core/program-and-pipeline.md](.agents/skills/aspnet-core/references/program-and-pipeline.md)
- [aspnet/core/fundamentals/dependency-injection](https://learn.microsoft.com/aspnet/core/fundamentals/dependency-injection) — [aspnet-core/data-state-and-services.md](.agents/skills/aspnet-core/references/data-state-and-services.md)
- [aspnet/core/fundamentals/error-handling-api](https://learn.microsoft.com/aspnet/core/fundamentals/error-handling-api) — [aspnet-core/apis-minimal-and-controllers.md](.agents/skills/aspnet-core/references/apis-minimal-and-controllers.md)
- [aspnet/core/fundamentals/http-requests](https://learn.microsoft.com/aspnet/core/fundamentals/http-requests) — [aspnet-core/data-state-and-services.md](.agents/skills/aspnet-core/references/data-state-and-services.md)
- [aspnet/core/fundamentals/middleware/](https://learn.microsoft.com/aspnet/core/fundamentals/middleware/) — [aspnet-core/program-and-pipeline.md](.agents/skills/aspnet-core/references/program-and-pipeline.md)
- [aspnet/core/fundamentals/minimal-apis](https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis) — [aspnet-core/apis-minimal-and-controllers.md](.agents/skills/aspnet-core/references/apis-minimal-and-controllers.md), [aspnet-core/stack-selection.md](.agents/skills/aspnet-core/references/stack-selection.md)
- [aspnet/core/fundamentals/minimal-apis/webapplication](https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis/webapplication) — [aspnet-core/program-and-pipeline.md](.agents/skills/aspnet-core/references/program-and-pipeline.md)
- [aspnet/core/grpc/](https://learn.microsoft.com/aspnet/core/grpc/) — [aspnet-core/realtime-grpc-and-background-work.md](.agents/skills/aspnet-core/references/realtime-grpc-and-background-work.md)
- [aspnet/core/host-and-deploy/](https://learn.microsoft.com/aspnet/core/host-and-deploy/) — [aspnet-core/testing-performance-and-operations.md](.agents/skills/aspnet-core/references/testing-performance-and-operations.md)
- [aspnet/core/host-and-deploy/health-checks](https://learn.microsoft.com/aspnet/core/host-and-deploy/health-checks) — [aspnet-core/testing-performance-and-operations.md](.agents/skills/aspnet-core/references/testing-performance-and-operations.md)
- [aspnet/core/mvc/controllers/](https://learn.microsoft.com/aspnet/core/mvc/controllers/) — [aspnet-core/ui-mvc.md](.agents/skills/aspnet-core/references/ui-mvc.md)
- [aspnet/core/mvc/overview](https://learn.microsoft.com/aspnet/core/mvc/overview) — [aspnet-core/stack-selection.md](.agents/skills/aspnet-core/references/stack-selection.md), [aspnet-core/ui-mvc.md](.agents/skills/aspnet-core/references/ui-mvc.md)
- [aspnet/core/mvc/views/](https://learn.microsoft.com/aspnet/core/mvc/views/) — [aspnet-core/ui-mvc.md](.agents/skills/aspnet-core/references/ui-mvc.md)
- [aspnet/core/performance/](https://learn.microsoft.com/aspnet/core/performance/) — [aspnet-core/testing-performance-and-operations.md](.agents/skills/aspnet-core/references/testing-performance-and-operations.md)
- [aspnet/core/razor-pages/](https://learn.microsoft.com/aspnet/core/razor-pages/) — [aspnet-core/stack-selection.md](.agents/skills/aspnet-core/references/stack-selection.md), [aspnet-core/ui-razor-pages.md](.agents/skills/aspnet-core/references/ui-razor-pages.md)
- [aspnet/core/release-notes/](https://learn.microsoft.com/aspnet/core/release-notes/) — [aspnet-core/versioning-and-upgrades.md](.agents/skills/aspnet-core/references/versioning-and-upgrades.md)
- [aspnet/core/release-notes/aspnetcore-10.0](https://learn.microsoft.com/aspnet/core/release-notes/aspnetcore-10.0) — [aspnet-core/versioning-and-upgrades.md](.agents/skills/aspnet-core/references/versioning-and-upgrades.md)
- [aspnet/core/release-notes/aspnetcore-9.0](https://learn.microsoft.com/aspnet/core/release-notes/aspnetcore-9.0) — [aspnet-core/versioning-and-upgrades.md](.agents/skills/aspnet-core/references/versioning-and-upgrades.md)
- [aspnet/core/signalr/introduction](https://learn.microsoft.com/aspnet/core/signalr/introduction) — [aspnet-core/realtime-grpc-and-background-work.md](.agents/skills/aspnet-core/references/realtime-grpc-and-background-work.md)
- [aspnet/core/tutorials/razor-pages/](https://learn.microsoft.com/aspnet/core/tutorials/razor-pages/) — [aspnet-core/ui-razor-pages.md](.agents/skills/aspnet-core/references/ui-razor-pages.md)
- [aspnet/core/web-api/](https://learn.microsoft.com/aspnet/core/web-api/) — [aspnet-core/apis-minimal-and-controllers.md](.agents/skills/aspnet-core/references/apis-minimal-and-controllers.md), [aspnet-core/stack-selection.md](.agents/skills/aspnet-core/references/stack-selection.md)
- [aspnet/core/fundamentals/best-practices?view=aspnetcore-10.0](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/best-practices?view=aspnetcore-10.0) — [aspnet-api-review/host.md](.agents/skills/aspnet-api-review/references/host.md)
- [aspnet/core/fundamentals/configuration/options?view=aspnetcore-10.0](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration/options?view=aspnetcore-10.0) — [aspnet-api-review/host.md](.agents/skills/aspnet-api-review/references/host.md)
- [aspnet/core/fundamentals/dependency-injection?view=aspnetcore-10.0](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/dependency-injection?view=aspnetcore-10.0) — [aspnet-api-review/host.md](.agents/skills/aspnet-api-review/references/host.md)
- [aspnet/core/fundamentals/error-handling-api?view=aspnetcore-10.0](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling-api?view=aspnetcore-10.0) — [aspnet-api-review/http.md](.agents/skills/aspnet-api-review/references/http.md)
- [aspnet/core/fundamentals/http-requests?view=aspnetcore-10.0](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/http-requests?view=aspnetcore-10.0) — [aspnet-api-review/operations.md](.agents/skills/aspnet-api-review/references/operations.md)
- [aspnet/core/fundamentals/middleware?view=aspnetcore-10.0](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/middleware?view=aspnetcore-10.0) — [aspnet-api-review/host.md](.agents/skills/aspnet-api-review/references/host.md)
- [aspnet/core/fundamentals/minimal-apis?view=aspnetcore-10.0](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis?view=aspnetcore-10.0) — [aspnet-api-review/features.md](.agents/skills/aspnet-api-review/references/features.md)
- [aspnet/core/fundamentals/minimal-apis/parameter-binding?view=aspnetcore-10.0](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/parameter-binding?view=aspnetcore-10.0) — [aspnet-api-review/http.md](.agents/skills/aspnet-api-review/references/http.md)
- [aspnet/core/fundamentals/minimal-apis/responses?view=aspnetcore-10.0](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/responses?view=aspnetcore-10.0) — [aspnet-api-review/http.md](.agents/skills/aspnet-api-review/references/http.md)
- [aspnet/core/fundamentals/openapi/overview?view=aspnetcore-10.0](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/overview?view=aspnetcore-10.0) — [aspnet-api-review/features.md](.agents/skills/aspnet-api-review/references/features.md)
- [aspnet/core/host-and-deploy/health-checks?view=aspnetcore-10.0](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/health-checks?view=aspnetcore-10.0) — [aspnet-api-review/operations.md](.agents/skills/aspnet-api-review/references/operations.md)
- [aspnet/core/host-and-deploy/proxy-load-balancer?view=aspnetcore-10.0](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/proxy-load-balancer?view=aspnetcore-10.0) — [aspnet-api-review/host.md](.agents/skills/aspnet-api-review/references/host.md)
- [aspnet/core/mvc/models/validation?view=aspnetcore-10.0](https://learn.microsoft.com/en-us/aspnet/core/mvc/models/validation?view=aspnetcore-10.0) — [aspnet-api-review/http.md](.agents/skills/aspnet-api-review/references/http.md)
- [aspnet/core/performance/caching/memory?view=aspnetcore-10.0](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/memory?view=aspnetcore-10.0) — [aspnet-api-review/operations.md](.agents/skills/aspnet-api-review/references/operations.md)
- [aspnet/core/performance/caching/middleware?view=aspnetcore-10.0](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/middleware?view=aspnetcore-10.0) — [aspnet-api-review/operations.md](.agents/skills/aspnet-api-review/references/operations.md)
- [aspnet/core/performance/caching/output?view=aspnetcore-10.0](https://learn.microsoft.com/en-us/aspnet/core/performance/caching/output?view=aspnetcore-10.0) — [aspnet-api-review/operations.md](.agents/skills/aspnet-api-review/references/operations.md)
- [aspnet/core/performance/rate-limit?view=aspnetcore-10.0](https://learn.microsoft.com/en-us/aspnet/core/performance/rate-limit?view=aspnetcore-10.0) — [aspnet-api-review/operations.md](.agents/skills/aspnet-api-review/references/operations.md)
- [aspnet/core/performance/timeouts?view=aspnetcore-10.0](https://learn.microsoft.com/en-us/aspnet/core/performance/timeouts?view=aspnetcore-10.0) — [aspnet-api-review/operations.md](.agents/skills/aspnet-api-review/references/operations.md)
- [aspnet/core/release-notes/aspnetcore-10.0?view=aspnetcore-10.0](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0?view=aspnetcore-10.0) — [aspnet-api-review/features.md](.agents/skills/aspnet-api-review/references/features.md), [aspnet-api-review/http.md](.agents/skills/aspnet-api-review/references/http.md)
- [aspnet/core/signalr/groups?view=aspnetcore-10.0](https://learn.microsoft.com/en-us/aspnet/core/signalr/groups?view=aspnetcore-10.0) — [aspnet-api-review/operations.md](.agents/skills/aspnet-api-review/references/operations.md)
- [aspnet/core/web-api/?view=aspnetcore-10.0](https://learn.microsoft.com/en-us/aspnet/core/web-api/?view=aspnetcore-10.0) — [aspnet-api-review/features.md](.agents/skills/aspnet-api-review/references/features.md)
- [raw.githubusercontent.com/dotnet/AspNetCore.Docs/main/aspnetcore/toc.yml](https://raw.githubusercontent.com/dotnet/AspNetCore.Docs/main/aspnetcore/toc.yml) — [aspnet-core/source-map.md](.agents/skills/aspnet-core/references/source-map.md)

</details>

<details>
<summary>C# and the BCL · C# и стандартная библиотека (26)</summary>

- [dotnet/skills/blob/main/plugins/dotnet/lsp.json](https://github.com/dotnet/skills/blob/main/plugins/dotnet/lsp.json) — [csharp-refactoring/SKILL.md](.agents/skills/csharp-refactoring/SKILL.md)
- [?view=net-10.0](https://learn.microsoft.com/dotnet/api/?view=net-10.0) — [dotnet-bcl-review/README.md](.agents/skills/dotnet-bcl-review/references/README.md)
- [system.data.common.dbcommand?view=net-10.0](https://learn.microsoft.com/dotnet/api/system.data.common.dbcommand?view=net-10.0) — [dotnet-bcl-review/services.md](.agents/skills/dotnet-bcl-review/references/services.md)
- [system.linq.enumerable?view=net-10.0](https://learn.microsoft.com/dotnet/api/system.linq.enumerable?view=net-10.0) — [dotnet-bcl-review/collections.md](.agents/skills/dotnet-bcl-review/references/collections.md)
- [dotnet/standard/generics/math](https://learn.microsoft.com/dotnet/standard/generics/math) — [dotnet-bcl-review/values.md](.agents/skills/dotnet-bcl-review/references/values.md)
- [dotnet/core/diagnostics/distributed-tracing-instrumentation-walkthroughs](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/distributed-tracing-instrumentation-walkthroughs) — [dotnet-bcl-review/services.md](.agents/skills/dotnet-bcl-review/references/services.md)
- [dotnet/core/diagnostics/metrics-instrumentation](https://learn.microsoft.com/en-us/dotnet/core/diagnostics/metrics-instrumentation) — [dotnet-bcl-review/services.md](.agents/skills/dotnet-bcl-review/references/services.md)
- [dotnet/core/whats-new/dotnet-10/libraries](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-10/libraries) — [dotnet-bcl-review/alternatives.md](.agents/skills/dotnet-bcl-review/references/alternatives.md), [dotnet-bcl-review/io.md](.agents/skills/dotnet-bcl-review/references/io.md), [dotnet-bcl-review/values.md](.agents/skills/dotnet-bcl-review/references/values.md)
- [dotnet/csharp/language-reference/keywords/method-parameters](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/method-parameters) · Research notes / Материалы исследования
- [dotnet/csharp/language-reference/operators/collection-expressions](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/collection-expressions) · Research notes / Материалы исследования
- [dotnet/fundamentals/code-analysis/quality-rules/ca1851](https://learn.microsoft.com/en-us/dotnet/fundamentals/code-analysis/quality-rules/ca1851) — [dotnet-bcl-review/design.md](.agents/skills/dotnet-bcl-review/references/design.md)
- [dotnet/fundamentals/networking/http/httpclient-guidelines](https://learn.microsoft.com/en-us/dotnet/fundamentals/networking/http/httpclient-guidelines) — [dotnet-bcl-review/io.md](.agents/skills/dotnet-bcl-review/references/io.md)
- [dotnet/standard/asynchronous-programming-patterns/consuming-the-task-based-asynchronous-pattern](https://learn.microsoft.com/en-us/dotnet/standard/asynchronous-programming-patterns/consuming-the-task-based-asynchronous-pattern) — [dotnet-bcl-review/async.md](.agents/skills/dotnet-bcl-review/references/async.md)
- [dotnet/standard/base-types/best-practices-regex](https://learn.microsoft.com/en-us/dotnet/standard/base-types/best-practices-regex) — [dotnet-bcl-review/values.md](.agents/skills/dotnet-bcl-review/references/values.md)
- [dotnet/standard/base-types/best-practices-strings](https://learn.microsoft.com/en-us/dotnet/standard/base-types/best-practices-strings) — [dotnet-bcl-review/values.md](.agents/skills/dotnet-bcl-review/references/values.md)
- [dotnet/standard/collections/selecting-a-collection-class](https://learn.microsoft.com/en-us/dotnet/standard/collections/selecting-a-collection-class) — [dotnet-bcl-review/collections.md](.agents/skills/dotnet-bcl-review/references/collections.md)
- [dotnet/standard/collections/thread-safe/how-to-add-and-remove-items](https://learn.microsoft.com/en-us/dotnet/standard/collections/thread-safe/how-to-add-and-remove-items) — [dotnet-bcl-review/collections.md](.agents/skills/dotnet-bcl-review/references/collections.md)
- [dotnet/standard/datetime/choosing-between-datetime](https://learn.microsoft.com/en-us/dotnet/standard/datetime/choosing-between-datetime) — [dotnet-bcl-review/values.md](.agents/skills/dotnet-bcl-review/references/values.md)
- [dotnet/standard/design-guidelines/exceptions-and-performance](https://learn.microsoft.com/en-us/dotnet/standard/design-guidelines/exceptions-and-performance) — [dotnet-bcl-review/design.md](.agents/skills/dotnet-bcl-review/references/design.md)
- [dotnet/standard/design-guidelines/parameter-design](https://learn.microsoft.com/en-us/dotnet/standard/design-guidelines/parameter-design) — [dotnet-bcl-review/design.md](.agents/skills/dotnet-bcl-review/references/design.md)
- [dotnet/standard/garbage-collection/implementing-dispose](https://learn.microsoft.com/en-us/dotnet/standard/garbage-collection/implementing-dispose) — [dotnet-bcl-review/design.md](.agents/skills/dotnet-bcl-review/references/design.md)
- [dotnet/standard/io/how-to-read-text-from-a-file](https://learn.microsoft.com/en-us/dotnet/standard/io/how-to-read-text-from-a-file) — [dotnet-bcl-review/io.md](.agents/skills/dotnet-bcl-review/references/io.md)
- [dotnet/standard/io/pipelines](https://learn.microsoft.com/en-us/dotnet/standard/io/pipelines) — [dotnet-bcl-review/io.md](.agents/skills/dotnet-bcl-review/references/io.md)
- [dotnet/standard/linq/intermediate-materialization](https://learn.microsoft.com/en-us/dotnet/standard/linq/intermediate-materialization) — [dotnet-bcl-review/collections.md](.agents/skills/dotnet-bcl-review/references/collections.md)
- [dotnet/standard/memory-and-spans/memory-t-usage-guidelines](https://learn.microsoft.com/en-us/dotnet/standard/memory-and-spans/memory-t-usage-guidelines) — [dotnet-bcl-review/io.md](.agents/skills/dotnet-bcl-review/references/io.md)
- [dotnet/standard/serialization/system-text-json/overview](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/overview) — [dotnet-bcl-review/io.md](.agents/skills/dotnet-bcl-review/references/io.md)

</details>

<details>
<summary>Tools, builds and diagnostics · Инструменты, сборка и диагностика (9)</summary>

- [dotnet/skills/tree/39efde2d4369230af3e5f430c8c65d79e5287ea9](https://github.com/dotnet/skills/tree/39efde2d4369230af3e5f430c8c65d79e5287ea9) · Research notes / Материалы исследования
- [dotnet/core/diagnostics/](https://learn.microsoft.com/dotnet/core/diagnostics/) — [dotnet-diagnostics/SKILL.md](.agents/skills/dotnet-diagnostics/SKILL.md)
- [dotnet/core/diagnostics/debug-memory-leak](https://learn.microsoft.com/dotnet/core/diagnostics/debug-memory-leak) — [dotnet-diagnostics/research.md](.agents/skills/dotnet-diagnostics/references/research.md)
- [dotnet/core/diagnostics/debug-threadpool-starvation](https://learn.microsoft.com/dotnet/core/diagnostics/debug-threadpool-starvation) — [dotnet-diagnostics/research.md](.agents/skills/dotnet-diagnostics/references/research.md)
- [dotnet/core/diagnostics/distributed-tracing-instrumentation-walkthroughs](https://learn.microsoft.com/dotnet/core/diagnostics/distributed-tracing-instrumentation-walkthroughs) — [dotnet-diagnostics/research.md](.agents/skills/dotnet-diagnostics/references/research.md)
- [dotnet/core/diagnostics/metrics-instrumentation](https://learn.microsoft.com/dotnet/core/diagnostics/metrics-instrumentation) — [dotnet-diagnostics/research.md](.agents/skills/dotnet-diagnostics/references/research.md)
- [system.collections.concurrent.concurrentdictionary-2.getoradd?view=net-10.0](https://learn.microsoft.com/en-us/dotnet/api/system.collections.concurrent.concurrentdictionary-2.getoradd?view=net-10.0) · Research notes / Материалы исследования
- [nuget/concepts/msbuild-props-and-targets](https://learn.microsoft.com/en-us/nuget/concepts/msbuild-props-and-targets) — [msbuild/extension-points.md](.agents/skills/msbuild/references/extension-points.md)
- [nuget/consume-packages/central-package-management](https://learn.microsoft.com/en-us/nuget/consume-packages/central-package-management) — [msbuild/msbuild-antipatterns.md](.agents/skills/msbuild/references/msbuild-antipatterns.md)

</details>

<details>
<summary>Compatibility and migration · Совместимость и миграция (115)</summary>

- [builds.dotnet.microsoft.com/dotnet/release-metadata/10.0/releases.json](https://builds.dotnet.microsoft.com/dotnet/release-metadata/10.0/releases.json) — [dotnet-bcl-review/versions.md](.agents/skills/dotnet-bcl-review/references/versions.md)
- [dotnet.microsoft.com/en-us/platform/support/policy](https://dotnet.microsoft.com/en-us/platform/support/policy) — [dotnet-bcl-review/versions.md](.agents/skills/dotnet-bcl-review/references/versions.md)
- [dotnet/aspnetcore/pull/64964](https://github.com/dotnet/aspnetcore/pull/64964) — [migrate-dotnet10-to-dotnet11/aspnetcore-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/aspnetcore-dotnet10to11.md)
- [dotnet/aspnetcore/pull/65415](https://github.com/dotnet/aspnetcore/pull/65415) — [migrate-dotnet10-to-dotnet11/aspnetcore-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/aspnetcore-dotnet10to11.md)
- [dotnet/aspnetcore/pull/67176](https://github.com/dotnet/aspnetcore/pull/67176) — [migrate-dotnet10-to-dotnet11/aspnetcore-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/aspnetcore-dotnet10to11.md)
- [dotnet/aspnetcore/pull/67228](https://github.com/dotnet/aspnetcore/pull/67228) — [migrate-dotnet10-to-dotnet11/aspnetcore-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/aspnetcore-dotnet10to11.md)
- [dotnet/aspnetcore/pull/67324](https://github.com/dotnet/aspnetcore/pull/67324) — [migrate-dotnet10-to-dotnet11/aspnetcore-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/aspnetcore-dotnet10to11.md)
- [dotnet/aspnetcore/pull/67662](https://github.com/dotnet/aspnetcore/pull/67662) — [migrate-dotnet10-to-dotnet11/aspnetcore-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/aspnetcore-dotnet10to11.md)
- [dotnet/aspnetcore/pull/67900](https://github.com/dotnet/aspnetcore/pull/67900) — [migrate-dotnet10-to-dotnet11/aspnetcore-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/aspnetcore-dotnet10to11.md)
- [dotnet/core/blob/main/release-notes/10.0/10.0.0/10.0.0.md](https://github.com/dotnet/core/blob/main/release-notes/10.0/10.0.0/10.0.0.md) — [dotnet-bcl-review/versions.md](.agents/skills/dotnet-bcl-review/references/versions.md)
- [dotnet/core/blob/main/release-notes/10.0/10.0.1/10.0.1.md](https://github.com/dotnet/core/blob/main/release-notes/10.0/10.0.1/10.0.1.md) — [dotnet-bcl-review/versions.md](.agents/skills/dotnet-bcl-review/references/versions.md)
- [dotnet/core/blob/main/release-notes/10.0/10.0.10/10.0.10.md](https://github.com/dotnet/core/blob/main/release-notes/10.0/10.0.10/10.0.10.md) — [dotnet-bcl-review/versions.md](.agents/skills/dotnet-bcl-review/references/versions.md)
- [dotnet/core/blob/main/release-notes/10.0/10.0.11/10.0.11.md](https://github.com/dotnet/core/blob/main/release-notes/10.0/10.0.11/10.0.11.md) — [dotnet-bcl-review/versions.md](.agents/skills/dotnet-bcl-review/references/versions.md)
- [dotnet/core/blob/main/release-notes/10.0/10.0.12/10.0.12.md](https://github.com/dotnet/core/blob/main/release-notes/10.0/10.0.12/10.0.12.md) — [dotnet-bcl-review/versions.md](.agents/skills/dotnet-bcl-review/references/versions.md)
- [dotnet/core/blob/main/release-notes/10.0/10.0.13/10.0.13.md](https://github.com/dotnet/core/blob/main/release-notes/10.0/10.0.13/10.0.13.md) — [dotnet-bcl-review/versions.md](.agents/skills/dotnet-bcl-review/references/versions.md)
- [dotnet/core/blob/main/release-notes/10.0/10.0.14/10.0.14.md](https://github.com/dotnet/core/blob/main/release-notes/10.0/10.0.14/10.0.14.md) — [dotnet-bcl-review/versions.md](.agents/skills/dotnet-bcl-review/references/versions.md)
- [dotnet/core/blob/main/release-notes/10.0/10.0.15/10.0.15.md](https://github.com/dotnet/core/blob/main/release-notes/10.0/10.0.15/10.0.15.md) — [dotnet-bcl-review/versions.md](.agents/skills/dotnet-bcl-review/references/versions.md)
- [dotnet/core/blob/main/release-notes/10.0/10.0.16/10.0.16.md](https://github.com/dotnet/core/blob/main/release-notes/10.0/10.0.16/10.0.16.md) — [dotnet-bcl-review/versions.md](.agents/skills/dotnet-bcl-review/references/versions.md)
- [dotnet/core/blob/main/release-notes/10.0/10.0.2/10.0.2.md](https://github.com/dotnet/core/blob/main/release-notes/10.0/10.0.2/10.0.2.md) — [dotnet-bcl-review/versions.md](.agents/skills/dotnet-bcl-review/references/versions.md)
- [dotnet/core/blob/main/release-notes/10.0/10.0.3/10.0.3.md](https://github.com/dotnet/core/blob/main/release-notes/10.0/10.0.3/10.0.3.md) — [dotnet-bcl-review/versions.md](.agents/skills/dotnet-bcl-review/references/versions.md)
- [dotnet/core/blob/main/release-notes/10.0/10.0.4/10.0.4.md](https://github.com/dotnet/core/blob/main/release-notes/10.0/10.0.4/10.0.4.md) — [dotnet-bcl-review/versions.md](.agents/skills/dotnet-bcl-review/references/versions.md)
- [dotnet/core/blob/main/release-notes/10.0/10.0.5/10.0.5.md](https://github.com/dotnet/core/blob/main/release-notes/10.0/10.0.5/10.0.5.md) — [dotnet-bcl-review/versions.md](.agents/skills/dotnet-bcl-review/references/versions.md)
- [dotnet/core/blob/main/release-notes/10.0/10.0.6/10.0.6.md](https://github.com/dotnet/core/blob/main/release-notes/10.0/10.0.6/10.0.6.md) — [dotnet-bcl-review/versions.md](.agents/skills/dotnet-bcl-review/references/versions.md)
- [dotnet/core/blob/main/release-notes/10.0/10.0.7/10.0.7.md](https://github.com/dotnet/core/blob/main/release-notes/10.0/10.0.7/10.0.7.md) — [dotnet-bcl-review/versions.md](.agents/skills/dotnet-bcl-review/references/versions.md)
- [dotnet/core/blob/main/release-notes/10.0/10.0.8/10.0.8.md](https://github.com/dotnet/core/blob/main/release-notes/10.0/10.0.8/10.0.8.md) — [dotnet-bcl-review/versions.md](.agents/skills/dotnet-bcl-review/references/versions.md)
- [dotnet/core/blob/main/release-notes/10.0/10.0.9/10.0.9.md](https://github.com/dotnet/core/blob/main/release-notes/10.0/10.0.9/10.0.9.md) — [dotnet-bcl-review/versions.md](.agents/skills/dotnet-bcl-review/references/versions.md)
- [dotnet/csharplang/issues/9750](https://github.com/dotnet/csharplang/issues/9750) — [migrate-dotnet10-to-dotnet11/csharp-compiler-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/csharp-compiler-dotnet10to11.md)
- [dotnet/efcore/issues/37059](https://github.com/dotnet/efcore/issues/37059) — [migrate-dotnet10-to-dotnet11/efcore-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/efcore-dotnet10to11.md)
- [dotnet/efcore/pull/37829](https://github.com/dotnet/efcore/pull/37829) — [migrate-dotnet10-to-dotnet11/efcore-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/efcore-dotnet10to11.md)
- [dotnet/efcore/pull/37949](https://github.com/dotnet/efcore/pull/37949) — [migrate-dotnet10-to-dotnet11/efcore-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/efcore-dotnet10to11.md)
- [dotnet/roslyn/blob/main/docs/compilers/CSharp/Compiler Breaking Changes - DotNet 10.md](https://github.com/dotnet/roslyn/blob/main/docs/compilers/CSharp/Compiler%20Breaking%20Changes%20-%20DotNet%2010.md) — [dotnet-bcl-review/versions.md](.agents/skills/dotnet-bcl-review/references/versions.md)
- [dotnet/roslyn/blob/main/docs/compilers/CSharp/Compiler Breaking Changes - DotNet 11.md](https://github.com/dotnet/roslyn/blob/main/docs/compilers/CSharp/Compiler%20Breaking%20Changes%20-%20DotNet%2011.md) — [dotnet-bcl-review/versions.md](.agents/skills/dotnet-bcl-review/references/versions.md)
- [dotnet/roslyn/issues/80954](https://github.com/dotnet/roslyn/issues/80954) — [migrate-dotnet10-to-dotnet11/csharp-compiler-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/csharp-compiler-dotnet10to11.md)
- [dotnet/roslyn/issues/81837](https://github.com/dotnet/roslyn/issues/81837) — [migrate-dotnet10-to-dotnet11/csharp-compiler-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/csharp-compiler-dotnet10to11.md)
- [dotnet/roslyn/issues/82251](https://github.com/dotnet/roslyn/issues/82251) — [migrate-dotnet10-to-dotnet11/csharp-compiler-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/csharp-compiler-dotnet10to11.md)
- [dotnet/runtime/pull/114545](https://github.com/dotnet/runtime/pull/114545) — [migrate-dotnet10-to-dotnet11/core-libraries-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/core-libraries-dotnet10to11.md)
- [dotnet/runtime/pull/120328](https://github.com/dotnet/runtime/pull/120328) — [migrate-dotnet10-to-dotnet11/core-libraries-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/core-libraries-dotnet10to11.md)
- [dotnet/runtime/pull/123874](https://github.com/dotnet/runtime/pull/123874) — [migrate-dotnet10-to-dotnet11/core-libraries-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/core-libraries-dotnet10to11.md)
- [dotnet/runtime/pull/124611](https://github.com/dotnet/runtime/pull/124611) — [migrate-dotnet10-to-dotnet11/runtime-jit-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/runtime-jit-dotnet10to11.md)
- [dotnet/runtime/pull/124766](https://github.com/dotnet/runtime/pull/124766) — [migrate-dotnet10-to-dotnet11/core-libraries-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/core-libraries-dotnet10to11.md)
- [dotnet/runtime/pull/125049](https://github.com/dotnet/runtime/pull/125049) — [migrate-dotnet10-to-dotnet11/cryptography-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/cryptography-dotnet10to11.md)
- [dotnet/sdk/pull/52333](https://github.com/dotnet/sdk/pull/52333) — [migrate-dotnet10-to-dotnet11/sdk-msbuild-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/sdk-msbuild-dotnet10to11.md)
- [dotnet/sdk/pull/52810](https://github.com/dotnet/sdk/pull/52810) — [migrate-dotnet10-to-dotnet11/sdk-msbuild-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/sdk-msbuild-dotnet10to11.md)
- [microsoft/OpenAPI.NET/blob/main/docs/upgrade-guide-3.md](https://github.com/microsoft/OpenAPI.NET/blob/main/docs/upgrade-guide-3.md) — [migrate-dotnet10-to-dotnet11/aspnetcore-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/aspnetcore-dotnet10to11.md)
- [aspnet/core/breaking-changes/11/blazor-custom-event-name-collision](https://learn.microsoft.com/en-us/aspnet/core/breaking-changes/11/blazor-custom-event-name-collision) — [migrate-dotnet10-to-dotnet11/aspnetcore-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/aspnetcore-dotnet10to11.md)
- [aspnet/core/breaking-changes/11/blazor-enhanced-nav-preloading-disabled](https://learn.microsoft.com/en-us/aspnet/core/breaking-changes/11/blazor-enhanced-nav-preloading-disabled) — [migrate-dotnet10-to-dotnet11/aspnetcore-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/aspnetcore-dotnet10to11.md)
- [aspnet/core/breaking-changes/11/blazor-obsolete-apis-removed](https://learn.microsoft.com/en-us/aspnet/core/breaking-changes/11/blazor-obsolete-apis-removed) — [migrate-dotnet10-to-dotnet11/aspnetcore-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/aspnetcore-dotnet10to11.md)
- [aspnet/core/breaking-changes/11/blazor-server-side-rendering-deferred-cross-site-request-forgery-protection](https://learn.microsoft.com/en-us/aspnet/core/breaking-changes/11/blazor-server-side-rendering-deferred-cross-site-request-forgery-protection) — [migrate-dotnet10-to-dotnet11/aspnetcore-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/aspnetcore-dotnet10to11.md)
- [aspnet/core/breaking-changes/11/concurrencylimiter-removed](https://learn.microsoft.com/en-us/aspnet/core/breaking-changes/11/concurrencylimiter-removed) — [migrate-dotnet10-to-dotnet11/aspnetcore-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/aspnetcore-dotnet10to11.md)
- [aspnet/core/breaking-changes/11/http-activity-otel-semconv](https://learn.microsoft.com/en-us/aspnet/core/breaking-changes/11/http-activity-otel-semconv) — [migrate-dotnet10-to-dotnet11/aspnetcore-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/aspnetcore-dotnet10to11.md)
- [aspnet/core/breaking-changes/11/kestrel-strict-protocol-compliance](https://learn.microsoft.com/en-us/aspnet/core/breaking-changes/11/kestrel-strict-protocol-compliance) — [migrate-dotnet10-to-dotnet11/aspnetcore-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/aspnetcore-dotnet10to11.md)
- [aspnet/core/breaking-changes/11/mvc-compatibility-options-removed](https://learn.microsoft.com/en-us/aspnet/core/breaking-changes/11/mvc-compatibility-options-removed) — [migrate-dotnet10-to-dotnet11/aspnetcore-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/aspnetcore-dotnet10to11.md)
- [aspnet/core/breaking-changes/11/openapi-multiple-produces-per-status](https://learn.microsoft.com/en-us/aspnet/core/breaking-changes/11/openapi-multiple-produces-per-status) — [migrate-dotnet10-to-dotnet11/aspnetcore-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/aspnetcore-dotnet10to11.md)
- [aspnet/core/breaking-changes/11/openapi-server-url-trailing-slash](https://learn.microsoft.com/en-us/aspnet/core/breaking-changes/11/openapi-server-url-trailing-slash) — [migrate-dotnet10-to-dotnet11/aspnetcore-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/aspnetcore-dotnet10to11.md)
- [aspnet/core/breaking-changes/11/openapi-version-default-3-2](https://learn.microsoft.com/en-us/aspnet/core/breaking-changes/11/openapi-version-default-3-2) — [migrate-dotnet10-to-dotnet11/aspnetcore-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/aspnetcore-dotnet10to11.md)
- [aspnet/core/breaking-changes/11/overview](https://learn.microsoft.com/en-us/aspnet/core/breaking-changes/11/overview) — [migrate-dotnet10-to-dotnet11/aspnetcore-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/aspnetcore-dotnet10to11.md)
- [aspnet/core/breaking-changes/11/passkey-signin-enforces-confirmation-lockout](https://learn.microsoft.com/en-us/aspnet/core/breaking-changes/11/passkey-signin-enforces-confirmation-lockout) — [migrate-dotnet10-to-dotnet11/aspnetcore-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/aspnetcore-dotnet10to11.md)
- [aspnet/core/breaking-changes/11/response-compression-always-vary](https://learn.microsoft.com/en-us/aspnet/core/breaking-changes/11/response-compression-always-vary) — [migrate-dotnet10-to-dotnet11/aspnetcore-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/aspnetcore-dotnet10to11.md)
- [aspnet/core/migration/100-to-110](https://learn.microsoft.com/en-us/aspnet/core/migration/100-to-110) — [migrate-dotnet10-to-dotnet11/aspnetcore-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/aspnetcore-dotnet10to11.md)
- [aspnet/core/migration/100-to-110#quickgrid-adopts-url-based-pagination-and-sorting](https://learn.microsoft.com/en-us/aspnet/core/migration/100-to-110#quickgrid-adopts-url-based-pagination-and-sorting) — [migrate-dotnet10-to-dotnet11/aspnetcore-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/aspnetcore-dotnet10to11.md)
- [aspnet/core/security/anti-request-forgery](https://learn.microsoft.com/en-us/aspnet/core/security/anti-request-forgery) — [migrate-dotnet10-to-dotnet11/aspnetcore-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/aspnetcore-dotnet10to11.md)
- [microsoft.aspnetcore.components.forms.editcontext.validate?view=aspnetcore-11.0](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.components.forms.editcontext.validate?view=aspnetcore-11.0) — [migrate-dotnet10-to-dotnet11/aspnetcore-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/aspnetcore-dotnet10to11.md)
- [dotnet/core/compatibility/11](https://learn.microsoft.com/en-us/dotnet/core/compatibility/11) — [migrate-dotnet10-to-dotnet11/core-libraries-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/core-libraries-dotnet10to11.md), [migrate-dotnet10-to-dotnet11/cryptography-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/cryptography-dotnet10to11.md), [migrate-dotnet10-to-dotnet11/mobile-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/mobile-dotnet10to11.md), [migrate-dotnet10-to-dotnet11/runtime-jit-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/runtime-jit-dotnet10to11.md), [migrate-dotnet10-to-dotnet11/sdk-msbuild-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/sdk-msbuild-dotnet10to11.md)
- [dotnet/core/compatibility/core-libraries/10.0/csharp-overload-resolution](https://learn.microsoft.com/en-us/dotnet/core/compatibility/core-libraries/10.0/csharp-overload-resolution) — [dotnet-bcl-review/alternatives.md](.agents/skills/dotnet-bcl-review/references/alternatives.md), [dotnet-bcl-review/versions.md](.agents/skills/dotnet-bcl-review/references/versions.md)
- [dotnet/core/compatibility/core-libraries/11/cbor-max-depth](https://learn.microsoft.com/en-us/dotnet/core/compatibility/core-libraries/11/cbor-max-depth) — [migrate-dotnet10-to-dotnet11/core-libraries-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/core-libraries-dotnet10to11.md)
- [dotnet/core/compatibility/core-libraries/11/dateonly-timeonly-tryparse-argumentexception](https://learn.microsoft.com/en-us/dotnet/core/compatibility/core-libraries/11/dateonly-timeonly-tryparse-argumentexception) — [migrate-dotnet10-to-dotnet11/core-libraries-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/core-libraries-dotnet10to11.md)
- [dotnet/core/compatibility/core-libraries/11/decimal-biginteger-floating-point-conversions](https://learn.microsoft.com/en-us/dotnet/core/compatibility/core-libraries/11/decimal-biginteger-floating-point-conversions) — [migrate-dotnet10-to-dotnet11/core-libraries-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/core-libraries-dotnet10to11.md)
- [dotnet/core/compatibility/core-libraries/11/deflatestream-gzipstream-empty-payload](https://learn.microsoft.com/en-us/dotnet/core/compatibility/core-libraries/11/deflatestream-gzipstream-empty-payload) — [migrate-dotnet10-to-dotnet11/core-libraries-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/core-libraries-dotnet10to11.md)
- [dotnet/core/compatibility/core-libraries/11/environment-getcommandlineargs-apphost-invocation-name](https://learn.microsoft.com/en-us/dotnet/core/compatibility/core-libraries/11/environment-getcommandlineargs-apphost-invocation-name) — [migrate-dotnet10-to-dotnet11/core-libraries-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/core-libraries-dotnet10to11.md)
- [dotnet/core/compatibility/core-libraries/11/environment-tickcount-windows-behavior](https://learn.microsoft.com/en-us/dotnet/core/compatibility/core-libraries/11/environment-tickcount-windows-behavior) — [migrate-dotnet10-to-dotnet11/core-libraries-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/core-libraries-dotnet10to11.md)
- [dotnet/core/compatibility/core-libraries/11/math-round-digits](https://learn.microsoft.com/en-us/dotnet/core/compatibility/core-libraries/11/math-round-digits) — [migrate-dotnet10-to-dotnet11/core-libraries-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/core-libraries-dotnet10to11.md)
- [dotnet/core/compatibility/core-libraries/11/named-mutexes-unix-default-scope](https://learn.microsoft.com/en-us/dotnet/core/compatibility/core-libraries/11/named-mutexes-unix-default-scope) — [migrate-dotnet10-to-dotnet11/core-libraries-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/core-libraries-dotnet10to11.md)
- [dotnet/core/compatibility/core-libraries/11/nullable-getunderlyingtype-throws](https://learn.microsoft.com/en-us/dotnet/core/compatibility/core-libraries/11/nullable-getunderlyingtype-throws) — [migrate-dotnet10-to-dotnet11/core-libraries-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/core-libraries-dotnet10to11.md)
- [dotnet/core/compatibility/core-libraries/11/obsolete-apis](https://learn.microsoft.com/en-us/dotnet/core/compatibility/core-libraries/11/obsolete-apis) — [migrate-dotnet10-to-dotnet11/core-libraries-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/core-libraries-dotnet10to11.md)
- [dotnet/core/compatibility/core-libraries/11/tar-checksum-validation](https://learn.microsoft.com/en-us/dotnet/core/compatibility/core-libraries/11/tar-checksum-validation) — [migrate-dotnet10-to-dotnet11/core-libraries-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/core-libraries-dotnet10to11.md)
- [dotnet/core/compatibility/core-libraries/11/ziparchive-createasync-eager-load](https://learn.microsoft.com/en-us/dotnet/core/compatibility/core-libraries/11/ziparchive-createasync-eager-load) — [migrate-dotnet10-to-dotnet11/core-libraries-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/core-libraries-dotnet10to11.md)
- [dotnet/core/compatibility/cryptography/11/aia-fetch-limit-linux](https://learn.microsoft.com/en-us/dotnet/core/compatibility/cryptography/11/aia-fetch-limit-linux) — [migrate-dotnet10-to-dotnet11/cryptography-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/cryptography-dotnet10to11.md)
- [dotnet/core/compatibility/cryptography/11/hkdf-windows-cng](https://learn.microsoft.com/en-us/dotnet/core/compatibility/cryptography/11/hkdf-windows-cng) — [migrate-dotnet10-to-dotnet11/cryptography-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/cryptography-dotnet10to11.md)
- [dotnet/core/compatibility/cryptography/11/obsolete-apis](https://learn.microsoft.com/en-us/dotnet/core/compatibility/cryptography/11/obsolete-apis) — [migrate-dotnet10-to-dotnet11/cryptography-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/cryptography-dotnet10to11.md)
- [dotnet/core/compatibility/extensions/11/chained-configuration-empty-string](https://learn.microsoft.com/en-us/dotnet/core/compatibility/extensions/11/chained-configuration-empty-string) — [migrate-dotnet10-to-dotnet11/core-libraries-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/core-libraries-dotnet10to11.md)
- [dotnet/core/compatibility/extensions/11/changetoken-onchange-async-overloads-rebind-callbacks](https://learn.microsoft.com/en-us/dotnet/core/compatibility/extensions/11/changetoken-onchange-async-overloads-rebind-callbacks) — [migrate-dotnet10-to-dotnet11/core-libraries-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/core-libraries-dotnet10to11.md)
- [dotnet/core/compatibility/extensions/11/dependency-injection-disposal-exceptions](https://learn.microsoft.com/en-us/dotnet/core/compatibility/extensions/11/dependency-injection-disposal-exceptions) — [migrate-dotnet10-to-dotnet11/core-libraries-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/core-libraries-dotnet10to11.md)
- [dotnet/core/compatibility/extensions/11/extensions-in-shared-framework](https://learn.microsoft.com/en-us/dotnet/core/compatibility/extensions/11/extensions-in-shared-framework) — [migrate-dotnet10-to-dotnet11/core-libraries-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/core-libraries-dotnet10to11.md)
- [dotnet/core/compatibility/extensions/11/fileconfigurationprovider-reload-token-load-failure](https://learn.microsoft.com/en-us/dotnet/core/compatibility/extensions/11/fileconfigurationprovider-reload-token-load-failure) — [migrate-dotnet10-to-dotnet11/core-libraries-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/core-libraries-dotnet10to11.md)
- [dotnet/core/compatibility/extensions/11/fileconfigurationsource-onloadexception-io-errors](https://learn.microsoft.com/en-us/dotnet/core/compatibility/extensions/11/fileconfigurationsource-onloadexception-io-errors) — [migrate-dotnet10-to-dotnet11/core-libraries-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/core-libraries-dotnet10to11.md)
- [dotnet/core/compatibility/extensions/11/ihost-runasync-stopasync-throw-backgroundservice-failure](https://learn.microsoft.com/en-us/dotnet/core/compatibility/extensions/11/ihost-runasync-stopasync-throw-backgroundservice-failure) — [migrate-dotnet10-to-dotnet11/core-libraries-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/core-libraries-dotnet10to11.md)
- [dotnet/core/compatibility/extensions/11/options-validator-explicit-validate](https://learn.microsoft.com/en-us/dotnet/core/compatibility/extensions/11/options-validator-explicit-validate) — [migrate-dotnet10-to-dotnet11/core-libraries-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/core-libraries-dotnet10to11.md)
- [dotnet/core/compatibility/globalization/11/japanese-calendar-min-date](https://learn.microsoft.com/en-us/dotnet/core/compatibility/globalization/11/japanese-calendar-min-date) — [migrate-dotnet10-to-dotnet11/core-libraries-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/core-libraries-dotnet10to11.md)
- [dotnet/core/compatibility/jit/11/fp-to-small-integer](https://learn.microsoft.com/en-us/dotnet/core/compatibility/jit/11/fp-to-small-integer) — [migrate-dotnet10-to-dotnet11/runtime-jit-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/runtime-jit-dotnet10to11.md)
- [dotnet/core/compatibility/jit/11/minimum-hardware-requirements](https://learn.microsoft.com/en-us/dotnet/core/compatibility/jit/11/minimum-hardware-requirements) — [migrate-dotnet10-to-dotnet11/runtime-jit-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/runtime-jit-dotnet10to11.md)
- [dotnet/core/compatibility/maui/11/android-minimum-api-level](https://learn.microsoft.com/en-us/dotnet/core/compatibility/maui/11/android-minimum-api-level) — [migrate-dotnet10-to-dotnet11/mobile-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/mobile-dotnet10to11.md)
- [dotnet/core/compatibility/maui/11/android-x86-unsupported](https://learn.microsoft.com/en-us/dotnet/core/compatibility/maui/11/android-x86-unsupported) — [migrate-dotnet10-to-dotnet11/mobile-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/mobile-dotnet10to11.md)
- [dotnet/core/compatibility/maui/11/mobile-code-generation](https://learn.microsoft.com/en-us/dotnet/core/compatibility/maui/11/mobile-code-generation) — [migrate-dotnet10-to-dotnet11/mobile-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/mobile-dotnet10to11.md)
- [dotnet/core/compatibility/maui/11/mobile-crash-reporting](https://learn.microsoft.com/en-us/dotnet/core/compatibility/maui/11/mobile-crash-reporting) — [migrate-dotnet10-to-dotnet11/mobile-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/mobile-dotnet10to11.md)
- [dotnet/core/compatibility/maui/11/mobile-debugger-interfaces](https://learn.microsoft.com/en-us/dotnet/core/compatibility/maui/11/mobile-debugger-interfaces) — [migrate-dotnet10-to-dotnet11/mobile-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/mobile-dotnet10to11.md)
- [dotnet/core/compatibility/maui/11/mobile-runtime-replacement](https://learn.microsoft.com/en-us/dotnet/core/compatibility/maui/11/mobile-runtime-replacement) — [migrate-dotnet10-to-dotnet11/mobile-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/mobile-dotnet10to11.md)
- [dotnet/core/compatibility/maui/11/mono-embedding-apis](https://learn.microsoft.com/en-us/dotnet/core/compatibility/maui/11/mono-embedding-apis) — [migrate-dotnet10-to-dotnet11/mobile-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/mobile-dotnet10to11.md)
- [dotnet/core/compatibility/maui/11/mono-project-properties](https://learn.microsoft.com/en-us/dotnet/core/compatibility/maui/11/mono-project-properties) — [migrate-dotnet10-to-dotnet11/mobile-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/mobile-dotnet10to11.md)
- [dotnet/core/compatibility/maui/11/mono-runtime-settings](https://learn.microsoft.com/en-us/dotnet/core/compatibility/maui/11/mono-runtime-settings) — [migrate-dotnet10-to-dotnet11/mobile-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/mobile-dotnet10to11.md)
- [dotnet/core/compatibility/maui/11/runtime-trace-events](https://learn.microsoft.com/en-us/dotnet/core/compatibility/maui/11/runtime-trace-events) — [migrate-dotnet10-to-dotnet11/mobile-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/mobile-dotnet10to11.md)
- [dotnet/core/compatibility/maui/11/unwind-native-code-apple](https://learn.microsoft.com/en-us/dotnet/core/compatibility/maui/11/unwind-native-code-apple) — [migrate-dotnet10-to-dotnet11/mobile-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/mobile-dotnet10to11.md)
- [dotnet/core/compatibility/networking/11/http-metrics-observable-counters](https://learn.microsoft.com/en-us/dotnet/core/compatibility/networking/11/http-metrics-observable-counters) — [migrate-dotnet10-to-dotnet11/cryptography-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/cryptography-dotnet10to11.md)
- [dotnet/core/compatibility/sdk/11/dnx-scripts-bypass-global-json](https://learn.microsoft.com/en-us/dotnet/core/compatibility/sdk/11/dnx-scripts-bypass-global-json) — [migrate-dotnet10-to-dotnet11/sdk-msbuild-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/sdk-msbuild-dotnet10to11.md)
- [dotnet/core/compatibility/sdk/11/mono-launch-target-removed](https://learn.microsoft.com/en-us/dotnet/core/compatibility/sdk/11/mono-launch-target-removed) — [migrate-dotnet10-to-dotnet11/sdk-msbuild-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/sdk-msbuild-dotnet10to11.md)
- [dotnet/core/compatibility/sdk/11/nu1703-deprecated-monoandroid-framework](https://learn.microsoft.com/en-us/dotnet/core/compatibility/sdk/11/nu1703-deprecated-monoandroid-framework) — [migrate-dotnet10-to-dotnet11/mobile-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/mobile-dotnet10to11.md)
- [dotnet/core/compatibility/sdk/11/restore-global-packages-folder-version-search](https://learn.microsoft.com/en-us/dotnet/core/compatibility/sdk/11/restore-global-packages-folder-version-search) — [migrate-dotnet10-to-dotnet11/sdk-msbuild-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/sdk-msbuild-dotnet10to11.md)
- [dotnet/core/compatibility/sdk/11/vstest-removes-newtonsoft-json](https://learn.microsoft.com/en-us/dotnet/core/compatibility/sdk/11/vstest-removes-newtonsoft-json) — [migrate-dotnet10-to-dotnet11/sdk-msbuild-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/sdk-msbuild-dotnet10to11.md)
- [dotnet/core/whats-new/dotnet-11/libraries](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-11/libraries) — [dotnet-bcl-review/versions.md](.agents/skills/dotnet-bcl-review/references/versions.md)
- [dotnet/csharp/whats-new/breaking-changes/compiler breaking changes - dotnet 11](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/breaking-changes/compiler%20breaking%20changes%20-%20dotnet%2011) — [migrate-dotnet10-to-dotnet11/csharp-compiler-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/csharp-compiler-dotnet10to11.md)
- [dotnet/csharp/whats-new/csharp-14](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14) — [dotnet-bcl-review/versions.md](.agents/skills/dotnet-bcl-review/references/versions.md)
- [dotnet/csharp/whats-new/csharp-15](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-15) — [dotnet-bcl-review/versions.md](.agents/skills/dotnet-bcl-review/references/versions.md)
- [dotnet/csharp/whats-new/csharp-version-history](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-version-history) — [dotnet-bcl-review/versions.md](.agents/skills/dotnet-bcl-review/references/versions.md)
- [dotnet/framework/configure-apps/redirect-assembly-versions](https://learn.microsoft.com/en-us/dotnet/framework/configure-apps/redirect-assembly-versions) — [migrate-dotnet10-to-dotnet11/SKILL.md](.agents/skills/migrate-dotnet10-to-dotnet11/SKILL.md)
- [ef/core/what-is-new/ef-core-11.0/breaking-changes](https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-11.0/breaking-changes) — [migrate-dotnet10-to-dotnet11/efcore-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/efcore-dotnet10to11.md)
- [ef/core/what-is-new/ef-core-11.0/breaking-changes#sql-server-compatibility-level-now-defaults-to-160](https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-11.0/breaking-changes#sql-server-compatibility-level-now-defaults-to-160) — [migrate-dotnet10-to-dotnet11/efcore-dotnet10to11.md](.agents/skills/migrate-dotnet10-to-dotnet11/references/efcore-dotnet10to11.md)

</details>

<details>
<summary>Community discussions · Обсуждения сообщества (4)</summary>

- [stackoverflow.com/questions/36271719/closure-allocations-in-c-sharp](https://stackoverflow.com/questions/36271719/closure-allocations-in-c-sharp) — [dotnet-optimization-review/research.md](.agents/skills/dotnet-optimization-review/references/research.md)
- [stackoverflow.com/questions/38306354/what-happens-when-awaiting-on-already-completed-task/38306418](https://stackoverflow.com/questions/38306354/what-happens-when-awaiting-on-already-completed-task/38306418) — [dotnet-optimization-review/research.md](.agents/skills/dotnet-optimization-review/references/research.md)
- [stackoverflow.com/questions/79673878/why-is-my-frozendictionary-slow-to-iterate-over-net-9-0-6](https://stackoverflow.com/questions/79673878/why-is-my-frozendictionary-slow-to-iterate-over-net-9-0-6) — [dotnet-optimization-review/research.md](.agents/skills/dotnet-optimization-review/references/research.md)
- [reddit.com/r/dotnet/comments/1ao8aer/high_performance_net/](https://www.reddit.com/r/dotnet/comments/1ao8aer/high_performance_net/) — [dotnet-optimization-review/research.md](.agents/skills/dotnet-optimization-review/references/research.md)

</details>

<details>
<summary>Microsoft.NETCore.App API · Справочник .NET (127)</summary>

[Catalog / Каталог](.agents/skills/dotnet-bcl-review/references/catalog.md)

- [Microsoft.CSharp.RuntimeBinder](https://learn.microsoft.com/dotnet/api/microsoft.csharp.runtimebinder?view=net-10.0)
- [Microsoft.VisualBasic](https://learn.microsoft.com/dotnet/api/microsoft.visualbasic?view=net-10.0)
- [Microsoft.VisualBasic.CompilerServices](https://learn.microsoft.com/dotnet/api/microsoft.visualbasic.compilerservices?view=net-10.0)
- [Microsoft.VisualBasic.FileIO](https://learn.microsoft.com/dotnet/api/microsoft.visualbasic.fileio?view=net-10.0)
- [Microsoft.Win32](https://learn.microsoft.com/dotnet/api/microsoft.win32?view=net-10.0)
- [Microsoft.Win32.SafeHandles](https://learn.microsoft.com/dotnet/api/microsoft.win32.safehandles?view=net-10.0)
- [System](https://learn.microsoft.com/dotnet/api/system?view=net-10.0)
- [System.Buffers](https://learn.microsoft.com/dotnet/api/system.buffers?view=net-10.0)
- [System.Buffers.Binary](https://learn.microsoft.com/dotnet/api/system.buffers.binary?view=net-10.0)
- [System.Buffers.Text](https://learn.microsoft.com/dotnet/api/system.buffers.text?view=net-10.0)
- [System.CodeDom.Compiler](https://learn.microsoft.com/dotnet/api/system.codedom.compiler?view=net-10.0)
- [System.Collections](https://learn.microsoft.com/dotnet/api/system.collections?view=net-10.0)
- [System.Collections.Concurrent](https://learn.microsoft.com/dotnet/api/system.collections.concurrent?view=net-10.0)
- [System.Collections.Frozen](https://learn.microsoft.com/dotnet/api/system.collections.frozen?view=net-10.0)
- [System.Collections.Generic](https://learn.microsoft.com/dotnet/api/system.collections.generic?view=net-10.0)
- [System.Collections.Immutable](https://learn.microsoft.com/dotnet/api/system.collections.immutable?view=net-10.0)
- [System.Collections.ObjectModel](https://learn.microsoft.com/dotnet/api/system.collections.objectmodel?view=net-10.0)
- [System.Collections.Specialized](https://learn.microsoft.com/dotnet/api/system.collections.specialized?view=net-10.0)
- [System.ComponentModel](https://learn.microsoft.com/dotnet/api/system.componentmodel?view=net-10.0)
- [System.ComponentModel.DataAnnotations](https://learn.microsoft.com/dotnet/api/system.componentmodel.dataannotations?view=net-10.0)
- [System.ComponentModel.DataAnnotations.Schema](https://learn.microsoft.com/dotnet/api/system.componentmodel.dataannotations.schema?view=net-10.0)
- [System.ComponentModel.Design](https://learn.microsoft.com/dotnet/api/system.componentmodel.design?view=net-10.0)
- [System.ComponentModel.Design.Serialization](https://learn.microsoft.com/dotnet/api/system.componentmodel.design.serialization?view=net-10.0)
- [System.Configuration.Assemblies](https://learn.microsoft.com/dotnet/api/system.configuration.assemblies?view=net-10.0)
- [System.Data](https://learn.microsoft.com/dotnet/api/system.data?view=net-10.0)
- [System.Data.Common](https://learn.microsoft.com/dotnet/api/system.data.common?view=net-10.0)
- [System.Data.SqlTypes](https://learn.microsoft.com/dotnet/api/system.data.sqltypes?view=net-10.0)
- [System.Diagnostics](https://learn.microsoft.com/dotnet/api/system.diagnostics?view=net-10.0)
- [System.Diagnostics.CodeAnalysis](https://learn.microsoft.com/dotnet/api/system.diagnostics.codeanalysis?view=net-10.0)
- [System.Diagnostics.Contracts](https://learn.microsoft.com/dotnet/api/system.diagnostics.contracts?view=net-10.0)
- [System.Diagnostics.Metrics](https://learn.microsoft.com/dotnet/api/system.diagnostics.metrics?view=net-10.0)
- [System.Diagnostics.SymbolStore](https://learn.microsoft.com/dotnet/api/system.diagnostics.symbolstore?view=net-10.0)
- [System.Diagnostics.Tracing](https://learn.microsoft.com/dotnet/api/system.diagnostics.tracing?view=net-10.0)
- [System.Drawing](https://learn.microsoft.com/dotnet/api/system.drawing?view=net-10.0)
- [System.Dynamic](https://learn.microsoft.com/dotnet/api/system.dynamic?view=net-10.0)
- [System.Formats.Asn1](https://learn.microsoft.com/dotnet/api/system.formats.asn1?view=net-10.0)
- [System.Formats.Tar](https://learn.microsoft.com/dotnet/api/system.formats.tar?view=net-10.0)
- [System.Globalization](https://learn.microsoft.com/dotnet/api/system.globalization?view=net-10.0)
- [System.IO](https://learn.microsoft.com/dotnet/api/system.io?view=net-10.0)
- [System.IO.Compression](https://learn.microsoft.com/dotnet/api/system.io.compression?view=net-10.0)
- [System.IO.Enumeration](https://learn.microsoft.com/dotnet/api/system.io.enumeration?view=net-10.0)
- [System.IO.IsolatedStorage](https://learn.microsoft.com/dotnet/api/system.io.isolatedstorage?view=net-10.0)
- [System.IO.MemoryMappedFiles](https://learn.microsoft.com/dotnet/api/system.io.memorymappedfiles?view=net-10.0)
- [System.IO.Pipelines](https://learn.microsoft.com/dotnet/api/system.io.pipelines?view=net-10.0)
- [System.IO.Pipes](https://learn.microsoft.com/dotnet/api/system.io.pipes?view=net-10.0)
- [System.Linq](https://learn.microsoft.com/dotnet/api/system.linq?view=net-10.0)
- [System.Linq.Expressions](https://learn.microsoft.com/dotnet/api/system.linq.expressions?view=net-10.0)
- [System.Net](https://learn.microsoft.com/dotnet/api/system.net?view=net-10.0)
- [System.Net.Cache](https://learn.microsoft.com/dotnet/api/system.net.cache?view=net-10.0)
- [System.Net.Http](https://learn.microsoft.com/dotnet/api/system.net.http?view=net-10.0)
- [System.Net.Http.Headers](https://learn.microsoft.com/dotnet/api/system.net.http.headers?view=net-10.0)
- [System.Net.Http.Json](https://learn.microsoft.com/dotnet/api/system.net.http.json?view=net-10.0)
- [System.Net.Http.Metrics](https://learn.microsoft.com/dotnet/api/system.net.http.metrics?view=net-10.0)
- [System.Net.Mail](https://learn.microsoft.com/dotnet/api/system.net.mail?view=net-10.0)
- [System.Net.Mime](https://learn.microsoft.com/dotnet/api/system.net.mime?view=net-10.0)
- [System.Net.NetworkInformation](https://learn.microsoft.com/dotnet/api/system.net.networkinformation?view=net-10.0)
- [System.Net.Quic](https://learn.microsoft.com/dotnet/api/system.net.quic?view=net-10.0)
- [System.Net.Security](https://learn.microsoft.com/dotnet/api/system.net.security?view=net-10.0)
- [System.Net.ServerSentEvents](https://learn.microsoft.com/dotnet/api/system.net.serversentevents?view=net-10.0)
- [System.Net.Sockets](https://learn.microsoft.com/dotnet/api/system.net.sockets?view=net-10.0)
- [System.Net.WebSockets](https://learn.microsoft.com/dotnet/api/system.net.websockets?view=net-10.0)
- [System.Numerics](https://learn.microsoft.com/dotnet/api/system.numerics?view=net-10.0)
- [System.Reflection](https://learn.microsoft.com/dotnet/api/system.reflection?view=net-10.0)
- [System.Reflection.Emit](https://learn.microsoft.com/dotnet/api/system.reflection.emit?view=net-10.0)
- [System.Reflection.Metadata](https://learn.microsoft.com/dotnet/api/system.reflection.metadata?view=net-10.0)
- [System.Reflection.Metadata.Ecma335](https://learn.microsoft.com/dotnet/api/system.reflection.metadata.ecma335?view=net-10.0)
- [System.Reflection.PortableExecutable](https://learn.microsoft.com/dotnet/api/system.reflection.portableexecutable?view=net-10.0)
- [System.Resources](https://learn.microsoft.com/dotnet/api/system.resources?view=net-10.0)
- [System.Runtime](https://learn.microsoft.com/dotnet/api/system.runtime?view=net-10.0)
- [System.Runtime.CompilerServices](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices?view=net-10.0)
- [System.Runtime.ConstrainedExecution](https://learn.microsoft.com/dotnet/api/system.runtime.constrainedexecution?view=net-10.0)
- [System.Runtime.ExceptionServices](https://learn.microsoft.com/dotnet/api/system.runtime.exceptionservices?view=net-10.0)
- [System.Runtime.InteropServices](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices?view=net-10.0)
- [System.Runtime.InteropServices.ComTypes](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.comtypes?view=net-10.0)
- [System.Runtime.InteropServices.Java](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.java?view=net-10.0)
- [System.Runtime.InteropServices.JavaScript](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.javascript?view=net-10.0)
- [System.Runtime.InteropServices.Marshalling](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.marshalling?view=net-10.0)
- [System.Runtime.InteropServices.ObjectiveC](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.objectivec?view=net-10.0)
- [System.Runtime.InteropServices.Swift](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.swift?view=net-10.0)
- [System.Runtime.Intrinsics](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics?view=net-10.0)
- [System.Runtime.Intrinsics.Arm](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.arm?view=net-10.0)
- [System.Runtime.Intrinsics.Wasm](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.wasm?view=net-10.0)
- [System.Runtime.Intrinsics.X86](https://learn.microsoft.com/dotnet/api/system.runtime.intrinsics.x86?view=net-10.0)
- [System.Runtime.Loader](https://learn.microsoft.com/dotnet/api/system.runtime.loader?view=net-10.0)
- [System.Runtime.Remoting](https://learn.microsoft.com/dotnet/api/system.runtime.remoting?view=net-10.0)
- [System.Runtime.Serialization](https://learn.microsoft.com/dotnet/api/system.runtime.serialization?view=net-10.0)
- [System.Runtime.Serialization.DataContracts](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.datacontracts?view=net-10.0)
- [System.Runtime.Serialization.Formatters](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.formatters?view=net-10.0)
- [System.Runtime.Serialization.Formatters.Binary](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.formatters.binary?view=net-10.0)
- [System.Runtime.Serialization.Json](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.json?view=net-10.0)
- [System.Runtime.Versioning](https://learn.microsoft.com/dotnet/api/system.runtime.versioning?view=net-10.0)
- [System.Security](https://learn.microsoft.com/dotnet/api/system.security?view=net-10.0)
- [System.Security.AccessControl](https://learn.microsoft.com/dotnet/api/system.security.accesscontrol?view=net-10.0)
- [System.Security.Authentication](https://learn.microsoft.com/dotnet/api/system.security.authentication?view=net-10.0)
- [System.Security.Authentication.ExtendedProtection](https://learn.microsoft.com/dotnet/api/system.security.authentication.extendedprotection?view=net-10.0)
- [System.Security.Claims](https://learn.microsoft.com/dotnet/api/system.security.claims?view=net-10.0)
- [System.Security.Cryptography](https://learn.microsoft.com/dotnet/api/system.security.cryptography?view=net-10.0)
- [System.Security.Cryptography.X509Certificates](https://learn.microsoft.com/dotnet/api/system.security.cryptography.x509certificates?view=net-10.0)
- [System.Security.Permissions](https://learn.microsoft.com/dotnet/api/system.security.permissions?view=net-10.0)
- [System.Security.Policy](https://learn.microsoft.com/dotnet/api/system.security.policy?view=net-10.0)
- [System.Security.Principal](https://learn.microsoft.com/dotnet/api/system.security.principal?view=net-10.0)
- [System.Text](https://learn.microsoft.com/dotnet/api/system.text?view=net-10.0)
- [System.Text.Encodings.Web](https://learn.microsoft.com/dotnet/api/system.text.encodings.web?view=net-10.0)
- [System.Text.Json](https://learn.microsoft.com/dotnet/api/system.text.json?view=net-10.0)
- [System.Text.Json.Nodes](https://learn.microsoft.com/dotnet/api/system.text.json.nodes?view=net-10.0)
- [System.Text.Json.Schema](https://learn.microsoft.com/dotnet/api/system.text.json.schema?view=net-10.0)
- [System.Text.Json.Serialization](https://learn.microsoft.com/dotnet/api/system.text.json.serialization?view=net-10.0)
- [System.Text.Json.Serialization.Metadata](https://learn.microsoft.com/dotnet/api/system.text.json.serialization.metadata?view=net-10.0)
- [System.Text.RegularExpressions](https://learn.microsoft.com/dotnet/api/system.text.regularexpressions?view=net-10.0)
- [System.Text.Unicode](https://learn.microsoft.com/dotnet/api/system.text.unicode?view=net-10.0)
- [System.Threading](https://learn.microsoft.com/dotnet/api/system.threading?view=net-10.0)
- [System.Threading.Channels](https://learn.microsoft.com/dotnet/api/system.threading.channels?view=net-10.0)
- [System.Threading.Tasks](https://learn.microsoft.com/dotnet/api/system.threading.tasks?view=net-10.0)
- [System.Threading.Tasks.Dataflow](https://learn.microsoft.com/dotnet/api/system.threading.tasks.dataflow?view=net-10.0)
- [System.Threading.Tasks.Sources](https://learn.microsoft.com/dotnet/api/system.threading.tasks.sources?view=net-10.0)
- [System.Timers](https://learn.microsoft.com/dotnet/api/system.timers?view=net-10.0)
- [System.Transactions](https://learn.microsoft.com/dotnet/api/system.transactions?view=net-10.0)
- [System.Web](https://learn.microsoft.com/dotnet/api/system.web?view=net-10.0)
- [System.Windows.Input](https://learn.microsoft.com/dotnet/api/system.windows.input?view=net-10.0)
- [System.Windows.Markup](https://learn.microsoft.com/dotnet/api/system.windows.markup?view=net-10.0)
- [System.Xml](https://learn.microsoft.com/dotnet/api/system.xml?view=net-10.0)
- [System.Xml.Linq](https://learn.microsoft.com/dotnet/api/system.xml.linq?view=net-10.0)
- [System.Xml.Resolvers](https://learn.microsoft.com/dotnet/api/system.xml.resolvers?view=net-10.0)
- [System.Xml.Schema](https://learn.microsoft.com/dotnet/api/system.xml.schema?view=net-10.0)
- [System.Xml.Serialization](https://learn.microsoft.com/dotnet/api/system.xml.serialization?view=net-10.0)
- [System.Xml.XPath](https://learn.microsoft.com/dotnet/api/system.xml.xpath?view=net-10.0)
- [System.Xml.Xsl](https://learn.microsoft.com/dotnet/api/system.xml.xsl?view=net-10.0)

</details>

<details>
<summary>Microsoft.AspNetCore.App API · Справочник ASP.NET Core (211)</summary>

[Catalog / Каталог](.agents/skills/aspnet-api-review/references/catalog.md)

- [Microsoft.AspNetCore](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Antiforgery](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.antiforgery?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Authentication](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.authentication?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Authentication.BearerToken](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.authentication.bearertoken?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Authentication.Cookies](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.authentication.cookies?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Authentication.OAuth](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.authentication.oauth?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Authentication.OAuth.Claims](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.authentication.oauth.claims?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Authorization](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.authorization?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Authorization.Infrastructure](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.authorization.infrastructure?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Authorization.Policy](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.authorization.policy?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Builder](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.builder?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Builder.Extensions](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.builder.extensions?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Components](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Components.Authorization](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.authorization?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Components.CompilerServices](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.compilerservices?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Components.Endpoints](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.endpoints?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Components.Endpoints.Infrastructure](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.endpoints.infrastructure?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Components.Forms](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.forms?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Components.Forms.Mapping](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.forms.mapping?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Components.HtmlRendering.Infrastructure](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.htmlrendering.infrastructure?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Components.Infrastructure](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.infrastructure?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Components.Rendering](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.rendering?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Components.RenderTree](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.rendertree?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Components.Routing](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.routing?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Components.Sections](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.sections?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Components.Server](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.server?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Components.Server.Circuits](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.server.circuits?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.server.protectedbrowserstorage?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Components.Web](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.web?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Components.Web.HtmlRendering](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.web.htmlrendering?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Components.Web.Infrastructure](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.web.infrastructure?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Components.Web.Internal](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.web.internal?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Components.Web.Virtualization](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.web.virtualization?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Connections](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.connections?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Connections.Abstractions](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.connections.abstractions?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Connections.Features](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.connections.features?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.CookiePolicy](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.cookiepolicy?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Cors](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.cors?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Cors.Infrastructure](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.cors.infrastructure?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Cryptography.KeyDerivation](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.cryptography.keyderivation?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.DataProtection](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.dataprotection?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.DataProtection.AuthenticatedEncryption](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.dataprotection.authenticatedencryption?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.DataProtection.AuthenticatedEncryption.ConfigurationModel](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.dataprotection.authenticatedencryption.configurationmodel?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.DataProtection.Infrastructure](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.dataprotection.infrastructure?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.DataProtection.Internal](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.dataprotection.internal?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.DataProtection.KeyManagement](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.dataprotection.keymanagement?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.DataProtection.KeyManagement.Internal](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.dataprotection.keymanagement.internal?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.DataProtection.Repositories](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.dataprotection.repositories?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.DataProtection.XmlEncryption](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.dataprotection.xmlencryption?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Diagnostics](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.diagnostics?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Diagnostics.HealthChecks](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.diagnostics.healthchecks?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.HostFiltering](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.hostfiltering?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Hosting](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.hosting?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Hosting.Builder](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.hosting.builder?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Hosting.Infrastructure](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.hosting.infrastructure?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Hosting.Server](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.hosting.server?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Hosting.Server.Abstractions](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.hosting.server.abstractions?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Hosting.Server.Features](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.hosting.server.features?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Hosting.StaticWebAssets](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.hosting.staticwebassets?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Html](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.html?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Http](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Http.Connections](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.connections?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Http.Connections.Features](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.connections.features?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Http.Extensions](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.extensions?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Http.Features](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.features?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Http.Features.Authentication](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.features.authentication?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Http.Headers](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.headers?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Http.HttpResults](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.httpresults?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Http.Json](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.json?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Http.Metadata](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.metadata?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Http.Timeouts](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.http.timeouts?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.HttpLogging](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.httplogging?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.HttpOverrides](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.httpoverrides?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.HttpsPolicy](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.httpspolicy?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Identity](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.identity?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Identity.Data](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.identity.data?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Identity.UI.Services](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.identity.ui.services?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Localization](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.localization?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Localization.Routing](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.localization.routing?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Mvc](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Mvc.Abstractions](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.abstractions?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Mvc.ActionConstraints](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.actionconstraints?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Mvc.ApiExplorer](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.apiexplorer?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Mvc.ApplicationModels](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.applicationmodels?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Mvc.ApplicationParts](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.applicationparts?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Mvc.Authorization](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.authorization?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Mvc.Controllers](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.controllers?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Mvc.Core.Infrastructure](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.core.infrastructure?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Mvc.Cors](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.cors?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Mvc.DataAnnotations](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.dataannotations?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Mvc.Diagnostics](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.diagnostics?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Mvc.Filters](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.filters?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Mvc.Formatters](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.formatters?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Mvc.Formatters.Xml](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.formatters.xml?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Mvc.Infrastructure](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.infrastructure?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Mvc.Localization](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.localization?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Mvc.ModelBinding](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.modelbinding?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Mvc.ModelBinding.Binders](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.modelbinding.binders?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Mvc.ModelBinding.Metadata](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.modelbinding.metadata?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Mvc.ModelBinding.Validation](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.modelbinding.validation?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Mvc.Razor](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.razor?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Mvc.Razor.Compilation](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.razor.compilation?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Mvc.Razor.Infrastructure](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.razor.infrastructure?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Mvc.Razor.Internal](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.razor.internal?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Mvc.Razor.TagHelpers](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.razor.taghelpers?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Mvc.RazorPages](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.razorpages?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Mvc.RazorPages.Infrastructure](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.razorpages.infrastructure?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Mvc.Rendering](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.rendering?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Mvc.Routing](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.routing?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Mvc.TagHelpers](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.taghelpers?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Mvc.TagHelpers.Cache](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.taghelpers.cache?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Mvc.ViewComponents](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.viewcomponents?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Mvc.ViewEngines](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.viewengines?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Mvc.ViewFeatures](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.viewfeatures?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Mvc.ViewFeatures.Buffers](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.viewfeatures.buffers?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Mvc.ViewFeatures.Infrastructure](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.viewfeatures.infrastructure?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.OutputCaching](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.outputcaching?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.RateLimiting](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.ratelimiting?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Razor.Hosting](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.razor.hosting?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Razor.Runtime.TagHelpers](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.razor.runtime.taghelpers?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Razor.TagHelpers](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.razor.taghelpers?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.RequestDecompression](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.requestdecompression?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.ResponseCaching](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.responsecaching?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.ResponseCompression](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.responsecompression?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Rewrite](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.rewrite?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Routing](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.routing?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Routing.Constraints](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.routing.constraints?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Routing.Internal](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.routing.internal?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Routing.Matching](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.routing.matching?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Routing.Patterns](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.routing.patterns?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Routing.Template](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.routing.template?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Routing.Tree](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.routing.tree?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Server.HttpSys](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.server.httpsys?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Server.IIS](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.server.iis?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Server.IISIntegration](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.server.iisintegration?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Server.Kestrel](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.server.kestrel?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Server.Kestrel.Core](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.server.kestrel.core?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Server.Kestrel.Core.Features](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.server.kestrel.core.features?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Server.Kestrel.Core.Internal.Http](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.server.kestrel.core.internal.http?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Server.Kestrel.Https](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.server.kestrel.https?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Server.Kestrel.Transport.NamedPipes](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.server.kestrel.transport.namedpipes?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Server.Kestrel.Transport.Quic](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.server.kestrel.transport.quic?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Server.Kestrel.Transport.Sockets](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.server.kestrel.transport.sockets?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.Session](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.session?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.SignalR](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.signalr?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.SignalR.Protocol](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.signalr.protocol?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.StaticAssets](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.staticassets?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.StaticAssets.Infrastructure](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.staticassets.infrastructure?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.StaticFiles](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.staticfiles?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.StaticFiles.Infrastructure](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.staticfiles.infrastructure?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.WebSockets](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.websockets?view=aspnetcore-10.0)
- [Microsoft.AspNetCore.WebUtilities](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.webutilities?view=aspnetcore-10.0)
- [Microsoft.Extensions.Caching.Distributed](https://learn.microsoft.com/dotnet/api/microsoft.extensions.caching.distributed?view=aspnetcore-10.0)
- [Microsoft.Extensions.Caching.Hybrid](https://learn.microsoft.com/dotnet/api/microsoft.extensions.caching.hybrid?view=aspnetcore-10.0)
- [Microsoft.Extensions.Caching.Memory](https://learn.microsoft.com/dotnet/api/microsoft.extensions.caching.memory?view=aspnetcore-10.0)
- [Microsoft.Extensions.Configuration](https://learn.microsoft.com/dotnet/api/microsoft.extensions.configuration?view=aspnetcore-10.0)
- [Microsoft.Extensions.Configuration.CommandLine](https://learn.microsoft.com/dotnet/api/microsoft.extensions.configuration.commandline?view=aspnetcore-10.0)
- [Microsoft.Extensions.Configuration.EnvironmentVariables](https://learn.microsoft.com/dotnet/api/microsoft.extensions.configuration.environmentvariables?view=aspnetcore-10.0)
- [Microsoft.Extensions.Configuration.Ini](https://learn.microsoft.com/dotnet/api/microsoft.extensions.configuration.ini?view=aspnetcore-10.0)
- [Microsoft.Extensions.Configuration.Json](https://learn.microsoft.com/dotnet/api/microsoft.extensions.configuration.json?view=aspnetcore-10.0)
- [Microsoft.Extensions.Configuration.KeyPerFile](https://learn.microsoft.com/dotnet/api/microsoft.extensions.configuration.keyperfile?view=aspnetcore-10.0)
- [Microsoft.Extensions.Configuration.Memory](https://learn.microsoft.com/dotnet/api/microsoft.extensions.configuration.memory?view=aspnetcore-10.0)
- [Microsoft.Extensions.Configuration.UserSecrets](https://learn.microsoft.com/dotnet/api/microsoft.extensions.configuration.usersecrets?view=aspnetcore-10.0)
- [Microsoft.Extensions.Configuration.Xml](https://learn.microsoft.com/dotnet/api/microsoft.extensions.configuration.xml?view=aspnetcore-10.0)
- [Microsoft.Extensions.DependencyInjection](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection?view=aspnetcore-10.0)
- [Microsoft.Extensions.DependencyInjection.Extensions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.extensions?view=aspnetcore-10.0)
- [Microsoft.Extensions.Diagnostics.HealthChecks](https://learn.microsoft.com/dotnet/api/microsoft.extensions.diagnostics.healthchecks?view=aspnetcore-10.0)
- [Microsoft.Extensions.Diagnostics.Metrics](https://learn.microsoft.com/dotnet/api/microsoft.extensions.diagnostics.metrics?view=aspnetcore-10.0)
- [Microsoft.Extensions.Diagnostics.Metrics.Configuration](https://learn.microsoft.com/dotnet/api/microsoft.extensions.diagnostics.metrics.configuration?view=aspnetcore-10.0)
- [Microsoft.Extensions.FileProviders](https://learn.microsoft.com/dotnet/api/microsoft.extensions.fileproviders?view=aspnetcore-10.0)
- [Microsoft.Extensions.FileProviders.Composite](https://learn.microsoft.com/dotnet/api/microsoft.extensions.fileproviders.composite?view=aspnetcore-10.0)
- [Microsoft.Extensions.FileProviders.Embedded](https://learn.microsoft.com/dotnet/api/microsoft.extensions.fileproviders.embedded?view=aspnetcore-10.0)
- [Microsoft.Extensions.FileProviders.Internal](https://learn.microsoft.com/dotnet/api/microsoft.extensions.fileproviders.internal?view=aspnetcore-10.0)
- [Microsoft.Extensions.FileProviders.Physical](https://learn.microsoft.com/dotnet/api/microsoft.extensions.fileproviders.physical?view=aspnetcore-10.0)
- [Microsoft.Extensions.FileSystemGlobbing](https://learn.microsoft.com/dotnet/api/microsoft.extensions.filesystemglobbing?view=aspnetcore-10.0)
- [Microsoft.Extensions.FileSystemGlobbing.Abstractions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.filesystemglobbing.abstractions?view=aspnetcore-10.0)
- [Microsoft.Extensions.FileSystemGlobbing.Internal](https://learn.microsoft.com/dotnet/api/microsoft.extensions.filesystemglobbing.internal?view=aspnetcore-10.0)
- [Microsoft.Extensions.FileSystemGlobbing.Internal.PathSegments](https://learn.microsoft.com/dotnet/api/microsoft.extensions.filesystemglobbing.internal.pathsegments?view=aspnetcore-10.0)
- [Microsoft.Extensions.FileSystemGlobbing.Internal.PatternContexts](https://learn.microsoft.com/dotnet/api/microsoft.extensions.filesystemglobbing.internal.patterncontexts?view=aspnetcore-10.0)
- [Microsoft.Extensions.FileSystemGlobbing.Internal.Patterns](https://learn.microsoft.com/dotnet/api/microsoft.extensions.filesystemglobbing.internal.patterns?view=aspnetcore-10.0)
- [Microsoft.Extensions.Hosting](https://learn.microsoft.com/dotnet/api/microsoft.extensions.hosting?view=aspnetcore-10.0)
- [Microsoft.Extensions.Hosting.Internal](https://learn.microsoft.com/dotnet/api/microsoft.extensions.hosting.internal?view=aspnetcore-10.0)
- [Microsoft.Extensions.Http](https://learn.microsoft.com/dotnet/api/microsoft.extensions.http?view=aspnetcore-10.0)
- [Microsoft.Extensions.Http.Logging](https://learn.microsoft.com/dotnet/api/microsoft.extensions.http.logging?view=aspnetcore-10.0)
- [Microsoft.Extensions.Internal](https://learn.microsoft.com/dotnet/api/microsoft.extensions.internal?view=aspnetcore-10.0)
- [Microsoft.Extensions.Localization](https://learn.microsoft.com/dotnet/api/microsoft.extensions.localization?view=aspnetcore-10.0)
- [Microsoft.Extensions.Logging](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging?view=aspnetcore-10.0)
- [Microsoft.Extensions.Logging.Abstractions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.abstractions?view=aspnetcore-10.0)
- [Microsoft.Extensions.Logging.Configuration](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.configuration?view=aspnetcore-10.0)
- [Microsoft.Extensions.Logging.Console](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.console?view=aspnetcore-10.0)
- [Microsoft.Extensions.Logging.Debug](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.debug?view=aspnetcore-10.0)
- [Microsoft.Extensions.Logging.EventLog](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.eventlog?view=aspnetcore-10.0)
- [Microsoft.Extensions.Logging.EventSource](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.eventsource?view=aspnetcore-10.0)
- [Microsoft.Extensions.Logging.TraceSource](https://learn.microsoft.com/dotnet/api/microsoft.extensions.logging.tracesource?view=aspnetcore-10.0)
- [Microsoft.Extensions.ObjectPool](https://learn.microsoft.com/dotnet/api/microsoft.extensions.objectpool?view=aspnetcore-10.0)
- [Microsoft.Extensions.Options](https://learn.microsoft.com/dotnet/api/microsoft.extensions.options?view=aspnetcore-10.0)
- [Microsoft.Extensions.Primitives](https://learn.microsoft.com/dotnet/api/microsoft.extensions.primitives?view=aspnetcore-10.0)
- [Microsoft.Extensions.Validation](https://learn.microsoft.com/dotnet/api/microsoft.extensions.validation?view=aspnetcore-10.0)
- [Microsoft.Extensions.WebEncoders](https://learn.microsoft.com/dotnet/api/microsoft.extensions.webencoders?view=aspnetcore-10.0)
- [Microsoft.Extensions.WebEncoders.Testing](https://learn.microsoft.com/dotnet/api/microsoft.extensions.webencoders.testing?view=aspnetcore-10.0)
- [Microsoft.JSInterop](https://learn.microsoft.com/dotnet/api/microsoft.jsinterop?view=aspnetcore-10.0)
- [Microsoft.JSInterop.Implementation](https://learn.microsoft.com/dotnet/api/microsoft.jsinterop.implementation?view=aspnetcore-10.0)
- [Microsoft.JSInterop.Infrastructure](https://learn.microsoft.com/dotnet/api/microsoft.jsinterop.infrastructure?view=aspnetcore-10.0)
- [Microsoft.Net.Http.Headers](https://learn.microsoft.com/dotnet/api/microsoft.net.http.headers?view=aspnetcore-10.0)
- [System.Diagnostics](https://learn.microsoft.com/dotnet/api/system.diagnostics?view=aspnetcore-10.0)
- [System.Diagnostics.Eventing.Reader](https://learn.microsoft.com/dotnet/api/system.diagnostics.eventing.reader?view=aspnetcore-10.0)
- [System.Formats.Cbor](https://learn.microsoft.com/dotnet/api/system.formats.cbor?view=aspnetcore-10.0)
- [System.Net.Http](https://learn.microsoft.com/dotnet/api/system.net.http?view=aspnetcore-10.0)
- [System.Security.Claims](https://learn.microsoft.com/dotnet/api/system.security.claims?view=aspnetcore-10.0)
- [System.Security.Cryptography.Xml](https://learn.microsoft.com/dotnet/api/system.security.cryptography.xml?view=aspnetcore-10.0)
- [System.Threading.RateLimiting](https://learn.microsoft.com/dotnet/api/system.threading.ratelimiting?view=aspnetcore-10.0)

</details>

## License scope · Область действия лицензий

The [MIT License](LICENSE) covers original project content and our changes. Upstream components retain their licenses and notices as listed above.

[Лицензия MIT](LICENSE) распространяется на авторские материалы проекта и наши изменения. Для сторонних компонентов сохраняются указанные выше лицензии и уведомления.

## Avalonia 12.2.2

[Platform matrix](https://docs.avaloniaui.net/docs/supported-platforms) · [Source comparisons and licensing](validation/avalonia/AUDIT.md) · [Layout and threading sources](validation/avalonia/RENDER.md). The eight skills are original. No third-party skill files were copied.
