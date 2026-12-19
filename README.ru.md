# Навыки .NET для Codex

[English](README.md) · **Русский** · [Источники](SOURCES.md) · [Проверки](VALIDATION.md) · [История изменений](CHANGELOG.md)

30 навыков для разработки на C#, ASP.NET Core и Avalonia. С их помощью можно проверить границы модулей, посмотреть машинный код после JIT или воспроизвести сбой обработчика после фиксации транзакции. В комплекте есть исполняемые примеры для .NET 10 и справочники на русском и английском языках.

Восемь навыков Avalonia охватывают AXAML, MVVM, потоки, производительность, интеграцию с ОС, тесты, поставку и доступность. [Стенды и аудит](validation/avalonia/AUDIT.md)

## Установка

Скопируйте нужный каталог из [.agents/skills](.agents/skills) в `.agents/skills/` своего проекта или в `~/.codex/skills/` для всех проектов. Сохраните вместе `SKILL.md`, справочники и скрипты. Перед заменой существующего навыка сравните версии. Если устанавливаете весь комплект, перенесите подходящие правила выбора из [AGENTS.md](AGENTS.md) в инструкции проекта.

## С чего начать

- «Могут ли два модуля в одной сборке обойти проверку зависимостей?» Откройте [архитектурные тесты](.agents/skills/dotnet-architecture-testing/references/guide.md).
- «Почему канал ограниченной ёмкости удерживает лишние буферы?» См. [конкурентность и память](.agents/skills/dotnet-concurrency/references/guide.md).
- «Клиент потерял ответ после фиксации транзакции. Можно ли повторить команду?» Разберите [сценарии отказов](.agents/skills/dotnet-resilience/references/guide.md).

## Каталог

| Задача | Навыки |
|---|---|
| Архитектура и границы модулей | [architecture](.agents/skills/architecture/SKILL.md), [modular-monolith-rules](.agents/skills/modular-monolith-rules/SKILL.md), [dotnet-architecture-testing](.agents/skills/dotnet-architecture-testing/SKILL.md) |
| Язык C#, стиль и совместимость | [csharp-expert](.agents/skills/csharp-expert/SKILL.md), [csharp-code-standards](.agents/skills/csharp-code-standards/SKILL.md), [csharp-refactoring](.agents/skills/csharp-refactoring/SKILL.md), [dotnet-breaking-changes](.agents/skills/dotnet-breaking-changes/SKILL.md) |
| Стандартная библиотека и веб-API | [dotnet-bcl-review](.agents/skills/dotnet-bcl-review/SKILL.md), [aspnet-core](.agents/skills/aspnet-core/SKILL.md), [aspnet-api-review](.agents/skills/aspnet-api-review/SKILL.md) |
| IL, JIT и производительность | [csharp-runtime-internals](.agents/skills/csharp-runtime-internals/SKILL.md), [analyzing-dotnet-performance](.agents/skills/analyzing-dotnet-performance/SKILL.md), [dotnet-optimization-review](.agents/skills/dotnet-optimization-review/SKILL.md), [microbenchmarking](.agents/skills/microbenchmarking/SKILL.md) |
| Конкурентность, диагностика и восстановление | [dotnet-concurrency](.agents/skills/dotnet-concurrency/SKILL.md), [dotnet-diagnostics](.agents/skills/dotnet-diagnostics/SKILL.md), [dotnet-resilience](.agents/skills/dotnet-resilience/SKILL.md) |
| Данные, безопасность и тесты | [dotnet-postgres](.agents/skills/dotnet-postgres/SKILL.md), [dotnet-security](.agents/skills/dotnet-security/SKILL.md), [dotnet-testing](.agents/skills/dotnet-testing/SKILL.md) |
| Сборка и обновление платформы | [msbuild](.agents/skills/msbuild/SKILL.md), [migrate-dotnet10-to-dotnet11](.agents/skills/migrate-dotnet10-to-dotnet11/SKILL.md) |

## Какие сторонние навыки вошли в набор

Вместе с 13 навыками, разработанными в этом проекте, мы опубликовали девять навыков из трёх других проектов. Все девять уже входят в комплект. Скачивать их отдельно не нужно.

| Исходный проект | Адаптировали | Включили без изменений |
|---|---|---|
| [dotnet/skills](https://github.com/dotnet/skills) | `analyzing-dotnet-performance`, `microbenchmarking`, `csharp-expert`, `csharp-refactoring` | `dotnet-breaking-changes`, `msbuild`, `migrate-dotnet10-to-dotnet11` |
| [managedcode/dotnet-skills](https://github.com/managedcode/dotnet-skills) | `architecture` | — |
| [openai/skills](https://github.com/openai/skills) | `aspnet-core` | — |

В [перечне источников и лицензий](SOURCES.md) есть ссылки на каждый исходный навык, ревизии для сверки и тексты лицензий.

## Что проверили

В двух прогонах все **68 запросов** дали ожидаемые наборы навыков и в проекте, и вне него. Модель получала запросы одним пакетом с явным заданием выбрать навыки. Эти результаты не измеряют автоматическую активацию и качество выполнения самих задач.

На отдельных стендах проверили IL и машинный код, выделения памяти, конкурентность, планы PostgreSQL, восстановление и выпуск приложения. Например, после сбоя одно событие пришло получателю дважды, а сумма в базе изменилась один раз.

## Запуск стенда

Из корня репозитория в Linux с Bash, tar и Docker можно запустить проверку восстановления.

```bash
bash .agents/skills/dotnet-resilience/references/lab/run.sh
```

Сначала прочитайте скрипт. Некоторые стенды скачивают образы и пакеты NuGet. Используются синтетические данные и временные контейнеры. Не переносите настройки доступа учебной БД на рабочий сервер. В [отчёте о проверках](VALIDATION.md) есть команды, измерения, отрицательные примеры и ограничения.

## Лицензия

Навыки можно использовать в личных и коммерческих проектах. [Лицензия MIT](LICENSE) разрешает копировать, изменять и распространять авторские навыки, справочники и стенды проекта. При распространении копий или существенных частей сохраняйте уведомление об авторских правах и текст разрешения.

Для сторонних навыков сохраняйте [лицензии и уведомления авторов](SOURCES.md). В частности, для [aspnet-core действует Apache 2.0](.agents/skills/aspnet-core/LICENSE.txt). При распространении его изменённых файлов укажите в них, что вы внесли изменения.
