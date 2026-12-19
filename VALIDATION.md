# Validation · Проверки

[English](README.md) · [Русский](README.ru.md) · [Sources](SOURCES.md)

These are recorded experiments from the development checkout before public packaging. The publishing checks covered the exported files and documentation. No continuous certification or live production testing is implied.

Здесь собраны результаты экспериментов в рабочей копии до публикации. При подготовке публичной версии отдельно проверялись экспортированные файлы и документация. Производственная система в испытаниях не участвовала.

## 1. Skill selection · Выбор навыков

| Run · Прогон | Project · Проект | Global · Вне проекта |
|---|---:|---:|
| [First · Первый](validation/routing-results.csv) | 68/68 | 68/68 |
| [Repeat · Повторный](validation/routing-repeat.csv) | 68/68 | 68/68 |

[Scenario list · Сценарии](validation/routing.psv) uses `expected|prompt` with one-based row numbers and no header. The CSV files store the expected set and two observed sets. Multiple skills are separated by `+`. Order does not matter. `none` means no topical specialist. Case 35 relies on the optional global `security-threat-model` skill, which is outside this collection.

Each pass used two fresh read-only Codex CLI contexts, one in the project and one in an empty directory with the global installation. Each received all numbered Russian prompts in one batch, with the expected column hidden. The task was to select the smallest applicable set of specialists for each prompt. No implementation was requested. The global setup included .NET routing guidance. These runs measure explicit selection in that setup, not 68 independent sessions or automatic activation on a clean install.

В каждом проходе запускали два новых контекста Codex CLI в режиме чтения. В проекте и в пустом каталоге с глобальными навыками модель видела только номера строк и тексты запросов. Требовалось выбрать минимальный набор специалистов. Задания не выполнялись. Глобальные инструкции включали правила выбора для .NET. В строке 35 ожидается внешний навык `security-threat-model`. На чистой установке без него результат может отличаться.

### Conflicts found before release · Исправленные конфликты

The earlier 37-case global run scored 34/37. Minimal API questions 3 and 29 went to `aspnet-core`, and native buffer ownership in 24 went to `csharp-runtime-internals`. After editing descriptions the score was 35/37. Case 24 still failed, and case 36 unnecessarily added a security specialist to an RLS check. Clarifying global selection by outcome brought the score to 37/37 before expanding the suite.

В ранней глобальной проверке результат вырос с 34/37 до 35/37 после правки описаний и до 37/37 после уточнения глобальных правил. Для привязки HTTP-запросов выбрали `aspnet-api-review`, для владения нативным буфером — `dotnet-security`, для RLS и состояния подключения — `dotnet-postgres`. Результаты расширенного набора приведены выше.

### Repeat the comparison · Как повторить

1. Install the skills and review [AGENTS.md](AGENTS.md). Record any extra global skills and instructions. Use fresh contexts for each environment.
2. Give each context just the numbered right-hand column. Ask for `number|skill+skill` or `number|none`. Do not expose the expected column or saved answers. Keep the .NET context except for unrelated prompts.
3. Require exactly 68 unique row IDs. Compare each set with the left-hand column. Record missing, extra and misrouted names separately.

Для повторения сохраните одинаковый набор доступных навыков, передайте только правую колонку с номерами и сравните ответы по номерам строк. Проверьте отсутствие пропущенных и повторяющихся номеров. Сравнивайте наборы имён без учёта порядка.

## 2. Runnable labs · Практические стенды

From the repository root, choose a command below. Use Linux, Bash, tar and Docker. Allow access to the image registry and NuGet where needed. The scripts create temporary environments. Review them before execution. Never point fault injection, trial grants or test migrations at a shared database.

Из корня репозитория выберите нужную команду. Для запуска нужны Linux, Bash, tar и Docker. Некоторые сценарии скачивают образы и зависимости. Не проводите проверки с остановкой процессов, временной выдачей прав или изменением схемы на общей базе.

```bash
bash .agents/skills/dotnet-architecture-testing/references/lab/run.sh
bash .agents/skills/dotnet-concurrency/references/lab/run.sh
bash .agents/skills/dotnet-concurrency/references/lab/bench.sh
bash .agents/skills/dotnet-resilience/references/lab/run.sh
bash .agents/skills/dotnet-postgres/references/performance/lab/run.sh
bash .agents/skills/dotnet-security/references/lab/run.sh
bash .agents/skills/dotnet-security/references/delivery/lab/run.sh
```

Recorded environment · Среда измерений — .NET SDK 10.0.404, runtime 10.0.15, Release, Linux x64, PostgreSQL 17.12 where applicable.

| Lab · Стенд | Recorded evidence · Что проверили |
|---|---|
| [Architecture](.agents/skills/dotnet-architecture-testing/references/lab/Probe/Program.cs) | ArchUnitNET 0.13.5 and NetArchTest 1.3.2 agreed on seven cases. Both missed a source-only `nameof` reference. The Roslyn control emitted MOD001. CS0122 and MOD001 are expected negative controls. |
| [Concurrency](.agents/skills/dotnet-concurrency/references/lab/Probe/Program.cs) | 34 checks in each of three processes. Covered lost updates, CAS retries, cancellation, queue admission and retained buffers. |
| [Recovery](.agents/skills/dotnet-resilience/references/lab/Program.cs) | 28 checks and five expected process exits. Duplicate delivery applied one effect. An unknown outcome kept the reservation until an explicit refusal. |
| [Security](.agents/skills/dotnet-security/references/lab/probe/Program.cs) | 18 .NET checks plus four container controls. Offline restore does not verify advisories. |
| [Delivery](.agents/skills/dotnet-security/references/delivery/lab/run.sh) | Failing tests and an incorrect digest separately blocked promotion. A valid run copied the same bytes through both stages. |

В архитектурном стенде ошибки CS0122 и MOD001 ожидаемы. Отдельный анализатор Roslyn заметил обращение через `nameof`, которое пропустили обе библиотеки анализа сборок. В каждом из трёх процессов стенд конкурентности прошёл 34 проверки. Стенд восстановления проверил пять прерываний процесса и 28 условий. Для безопасности проверены 18 сценариев .NET и четыре ограничения контейнера. В локальной имитации выпуска ошибка теста и неверная контрольная сумма по отдельности остановили продвижение.

## 3. IL, JIT and allocations · IL, JIT и память

[Methods and IL decoder](.agents/skills/dotnet-concurrency/references/lab/Probe/Ops.cs) · [Benchmark source](.agents/skills/dotnet-concurrency/references/lab/Bench/Program.cs)

On this x64 runtime, `value + value` emitted two IL loads but one native memory read. Two `Volatile.Read` calls retained two native reads. Returning the increment used `lock xadd` plus an increment of the register. Discarding the result used `lock inc`. These observations held in FullOpts and warmed Tier 1. They do not establish a portable instruction sequence or a causal effect of dynamic PGO.

На x64 JIT объединил два обычных чтения в одно, а два вызова `Volatile.Read` оставил раздельными. Использование результата `Interlocked.Increment` изменило машинные инструкции. Результаты относятся к указанной версии и архитектуре. Проверяйте реальные метки уровня компиляции при повторении.

BenchmarkDotNet 0.15.8, MemoryDiagnoser, DefaultJob. Uncontended operations. Error is the reported half-width of the 99.9% confidence interval. A dash means no allocation reported.

| Scenario · Сценарий | Method | Mean, ns | Error, ns | B/op |
|---|---|---:|---:|---:|
| Counter · Счётчик | Atomic | 9.947 | 0.4119 | — |
| Counter · Счётчик | MonitorGate | 30.727 | 1.2068 | — |
| Counter · Счётчик | TypedLock | 27.989 | 1.0753 | — |
| Two fields · Два поля | Locked | 27.94 | 0.614 | — |
| Two fields · Два поля | CopyOnWrite | 11.88 | 0.293 | 24 |

The second group used a single writer and no readers. Some distributions were multimodal. High scheduling priority was unavailable. Small differences between lock types need a workload-specific rerun.

Замеры выполнены без конкуренции потоков. Во второй группе был один писатель без читателей. Прочерк означает отсутствие зарегистрированных выделений. У части результатов несколько мод распределения. Повышенный приоритет был недоступен. По этим данным нельзя выбрать лучший тип блокировки для нагруженного сервиса.

## 4. PostgreSQL

[Seed and plans](.agents/skills/dotnet-postgres/references/performance/lab/setup.sql) · [Client code](.agents/skills/dotnet-postgres/references/performance/lab/Program.cs)

Two fresh databases, 210,000 rows across three tenants (200,000 / 100 / 9,900). Each read returned the same 50 DTOs. Ten warm-ups and 40 timed synchronous calls per variant per run on open connections. Paging used `(stamp, id)`, client comparisons used `id`. The two groups answer different questions.

| Query · Запрос | Median 1, ms | Median 2, ms |
|---|---:|---:|
| OFFSET 150000 | 17.526 | 15.061 |
| Keyset | 0.861 | 0.797 |
| Npgsql | 0.730 | 0.692 |
| Npgsql prepared | 0.628 | 0.565 |
| EF Core | 1.542 | 1.363 |
| EF compiled | 1.080 | 0.852 |

The offset scan visited 150,050 index entries versus 50 for the cursor query. A separate two-connection test observed a blocking transaction in both write orders, a 40001 conflict and 5,000 dead tuples reclaimed after a long snapshot ended. These are in-memory database fixtures with synthetic data, not service latency targets.

Два запуска использовали свежие базы с 210 000 строк. После десяти прогревочных вызовов измеряли 40 чтений одной страницы из 50 DTO. Для OFFSET потребовалось пройти 150 050 записей индекса, для курсора — 50. В отдельных проверках воспроизвели ожидание блокировки, конфликт 40001 и очистку 5000 старых версий после завершения долгой транзакции.

## Limits · Ограничения

The recovery fixture simulates the provider and acknowledgement gap. No real broker, external payment, production database, hosted CI runner, signing service or deployment was used. The release lab checks local byte identity. Trusted provenance, registry permissions and real rollback still require provider-specific verification.

Внешний участник и потеря подтверждения смоделированы. Реальный брокер, производственная БД, инфраструктура CI, подписи и развёртывание не проверялись. Сравнение контрольных сумм внутри одного выпуска не подтверждает происхождение артефакта.

## Avalonia

[Runtime measurements](validation/avalonia/RUNTIME.md) · [Rendering](validation/avalonia/RENDER.md) · [Audit](validation/avalonia/AUDIT.md). Both 102-question rounds used an expanded environment with 12 additional React skills. Linux X11 via Xvfb and Headless were tested. Other operating systems and hardware GPU rendering remain unverified.
