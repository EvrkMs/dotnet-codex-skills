# .NET skills for Codex

22 навыка для разработки на C# и ASP.NET Core. В комплект входят справочники и воспроизводимые примеры для архитектурных проверок, IL/JIT, многопоточности, PostgreSQL, идемпотентности и выпуска приложений.

## Установка

Скопируйте нужные каталоги из [.agents/skills](.agents/skills) в папку `.agents/skills` своего проекта или в `~/.codex/skills` для всех проектов. Копируйте навык целиком вместе с `SKILL.md` и справочниками. Перед заменой существующего навыка сравните версии. Для проекта можно перенести подходящие правила выбора из [AGENTS.md](AGENTS.md).

## Как выбрать навык

| Задача | Навыки |
|---|---|
| Границы модулей, владение данными и проверки зависимостей | architecture, modular-monolith-rules, dotnet-architecture-testing |
| Код C#, рефакторинг и совместимость | csharp-expert, csharp-code-standards, csharp-refactoring, dotnet-breaking-changes |
| Библиотеки и веб-приложения | dotnet-bcl-review, aspnet-core, aspnet-api-review |
| IL, JIT, производительность и измерения | csharp-runtime-internals, analyzing-dotnet-performance, dotnet-optimization-review, microbenchmarking |
| Конкурентность, диагностика и восстановление | dotnet-concurrency, dotnet-diagnostics, dotnet-resilience |
| Базы данных, безопасность и тестирование | dotnet-postgres, dotnet-security, dotnet-testing |
| Сборка и обновление платформы | msbuild, migrate-dotnet10-to-dotnet11 |

## Примеры

- [Проверки архитектуры](.agents/skills/dotnet-architecture-testing/references/guide.md)
- [Память, синхронизация и очереди](.agents/skills/dotnet-concurrency/references/guide.md)
- [Идемпотентность и восстановление](.agents/skills/dotnet-resilience/references/guide.md)
- [Измерения PostgreSQL](.agents/skills/dotnet-postgres/references/performance/guide.md)
- [Проверка выпуска](.agents/skills/dotnet-security/references/delivery/guide.md)

Стенды рассчитаны на Linux, Bash и локальный Docker. Некоторые скачивают пакеты NuGet и образы. Изучите скрипт перед запуском. Используйте изолированное окружение и синтетические данные. Настройки тестовой БД не предназначены для рабочего сервера.

## Источники и лицензии

В набор входят адаптированные материалы [dotnet/skills](https://github.com/dotnet/skills) с [лицензией MIT](LICENSE-dotnet-skills.txt) и [aspnet-core](https://github.com/openai/skills/tree/main/skills/.curated/aspnet-core) с [лицензией Apache 2.0](.agents/skills/aspnet-core/LICENSE.txt). В aspnet-core уточнено описание, из публичного комплекта исключена иконка. Лицензии отдельных компонентов сохранены.
