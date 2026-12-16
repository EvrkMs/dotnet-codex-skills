# Что подключать в Web-проекте

Для каждой возможности ниже различай код из общей платформы и внешнюю инфраструктуру. Каталог проверен по [эталонным сборкам](assemblies.txt). Фактические HTTP-проверки перечислены [отдельно](tests.md).

## Выбор модели приложения

| Что нужно | С чего начать | Когда сменить подход |
|---|---|---|
| JSON API для нескольких клиентов | Minimal APIs, `MapGroup`, типизированные результаты | Если уже есть MVC-конвенции, сложные binders, action filters и форматтеры, выгоднее контроллеры |
| Единые правила большого семейства действий | `AddControllers`, `MapControllers`, ControllerBase и ApiController | Не заводи базовый контроллер для хранения состояния запроса. Для нескольких маршрутов достаточно группы |
| HTML-формы администрирования | `AddRazorPages`, `MapRazorPages` | Действия привязаны к странице. Общую логику оставь в сценариях приложения |
| HTML с общей навигацией по контроллерам | `AddControllersWithViews`, `MapControllerRoute` | Для отдельного JSON API представления и управление состоянием форм обычно излишни |
| Компонентный интерфейс на C# | `AddRazorComponents`, `MapRazorComponents` | Выбери статический или интерактивный режим. Для Interactive Server учитывай соединения и состояние circuit. WebAssembly требует отдельной клиентской части |
| Поток обновлений только от сервера | `TypedResults.ServerSentEvents` для поочерёдных событий | Клиент должен понимать восстановление после разрыва. Для двусторонних вызовов и групп смотри SignalR |
| Группы и двусторонние события | `AddSignalR`, `MapHub<T>`, `IHubContext<T>` | Для собственного бинарного протокола может потребоваться WebSocket. Тогда прикладной протокол, завершение и ограничения твои |
| Межмодульный вызов в процессе | Обычная зависимость от контракта модуля | После выделения процесса оцени HTTP или gRPC, идемпотентность, таймауты и версии контрактов |

## Что есть без дополнительных пакетов

| Задача | Регистрация или API | Что ещё необходимо |
|---|---|---|
| HTTP-сервер | WebApplication.CreateBuilder и Kestrel | Публичные адреса, TLS, лимиты и настройки доверенного прокси задаются окружением |
| DI и конфигурация | IServiceCollection, IConfiguration, Options, keyed services | Выбрать время жизни, валидировать настройки, отделить секреты |
| Вход по cookie | AddAuthentication и AddCookie | Реальная проверка личности, SignInAsync, отзыв сессии, ключи защиты и защита запросов, меняющих состояние |
| Управление пользователями | AddIdentityCore или AddIdentityApiEndpoints, UserManager, SignInManager | Хранилище пользователей, правила уникальности внутри клуба, восстановление доступа. Конкретный EF-провайдер отсутствует |
| Собственный формат bearer-токенов Identity | AddBearerToken | Проверить совместимость с клиентами и модель отзыва. Это не AddJwtBearer |
| Политики и доступ к ресурсу | AddAuthorizationBuilder, IAuthorizationService | Своё решение о роли, лицензии и принадлежности записи |
| Проверка DTO | AddValidation в Minimal APIs на этом SDK, DataAnnotations, ApiController в MVC | Бизнес-инварианты, уникальность и проверка прав внутри сценария |
| Стандартизация ошибок | AddProblemDetails, AddExceptionHandler, UseExceptionHandler | Сопоставление ожидаемых ошибок со статусами и безопасное содержимое ответа |
| Описание маршрутов | AddEndpointsApiExplorer, ApiExplorer | Для генерации документа OpenAPI нужен отдельный пакет |
| Ограничение запросов | AddRateLimiter и UseRateLimiter | Политика по маршруту и ключу, ответ при отказе. Счётчики отдельны в каждом процессе |
| Время выполнения | AddRequestTimeouts и UseRequestTimeouts | Указать бюджеты. Код обязан учитывать RequestAborted |
| Кэш объектов | AddMemoryCache, IMemoryCache | Границы размера и версии ключей. Кэш локален |
| Абстракция распределённого кэша | IDistributedCache, AddDistributedMemoryCache | Реализация Memory хранит данные в одном процессе. Для общего состояния нужен провайдер |
| Кэш готового HTTP-ответа | AddOutputCache, UseOutputCache, CacheOutput | Выбрать публичные маршруты, варианты ответа и инвалидирование |
| Исходящие запросы | AddHttpClient и IHttpClientFactory | Задать адрес, таймауты, обработку статусов и срок жизни обработчика |
| Фоновое выполнение | AddHostedService, BackgroundService | Scope на единицу работы. Надёжную очередь и повторную обработку проектирует приложение |
| Диагностика | ILogger, LoggerMessage, AddHealthChecks, MapHealthChecks | Датчики зависимостей, правила доступа, хранилище и экспорт телеметрии |
| Заголовки и тело | AddCors, UseCors, AddAntiforgery, UseAntiforgery, AddResponseCompression | Явная политика происхождения, проверка токенов, оценка чувствительности содержимого |
| Статические файлы | MapStaticAssets или UseStaticFiles | Первый вариант для известных при сборке ресурсов. Для загружаемых документов нужен отдельный контроль доступа |

## Почему пространство имён не определяет поставку

В Web-набор входят и сборки с префиксом System. Например, System.Threading.RateLimiting даёт алгоритмы лимитов, а Microsoft.AspNetCore.RateLimiting связывает их с HTTP. System.Formats.Cbor позволяет читать и писать CBOR, но не регистрирует новый MVC-форматтер. System.Security.Cryptography.Xml и System.Diagnostics.EventLog тоже есть в списке. Последняя сборка не гарантирует работу Windows Event Log в Linux. Сверяй платформенные ограничения конкретного метода.

## Что нужно добавить отдельно

В чистом проекте из исследования нет следующих реализаций. Зависимость может уже приходить транзитивно в другом приложении. Сверяй его граф пакетов.

| Требование | Пакет или семейство | Что легко перепутать |
|---|---|---|
| Стандартная проверка JWT bearer | Microsoft.AspNetCore.Authentication.JwtBearer | Microsoft.AspNetCore.Authentication.BearerToken обслуживает другой формат |
| Вход через OpenID Connect | Microsoft.AspNetCore.Authentication.OpenIdConnect | Базовая поддержка OAuth не заменяет клиент OIDC |
| Генерация OpenAPI | Microsoft.AspNetCore.OpenApi | Сбор метаданных доступен отдельно. Интерактивный UI тоже отдельное решение |
| EF Core и PostgreSQL | Microsoft.EntityFrameworkCore и Npgsql.EntityFrameworkCore.PostgreSQL | System.Data.Common предоставляет абстракции, не драйвер |
| Identity через EF Core | Microsoft.AspNetCore.Identity.EntityFrameworkCore | Классы менеджеров Identity есть в платформе |
| Redis и двухуровневый кэш | Microsoft.Extensions.Caching.StackExchangeRedis и Microsoft.Extensions.Caching.Hybrid по нуждам | Наличие IDistributedCache не означает наличия Redis |
| Стандартный набор политик устойчивости HTTP | Microsoft.Extensions.Http.Resilience | IHttpClientFactory не настраивает автоматически прикладные повторы |
| gRPC и клиенты SignalR | Grpc.AspNetCore, Microsoft.AspNetCore.SignalR.Client или JS-клиент | Серверные компоненты SignalR уже есть |
| Интеграционный тестовый хост | Microsoft.AspNetCore.Mvc.Testing или Microsoft.AspNetCore.TestHost | Для текущего исследования достаточно Kestrel и HttpClient |
| Экспорт OpenTelemetry | Пакеты выбранного SDK и экспортёров | Activity и Meter уже можно использовать для инструментирования |

Источники по [Minimal APIs](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis?view=aspnetcore-10.0), [контроллерам](https://learn.microsoft.com/en-us/aspnet/core/web-api/?view=aspnetcore-10.0), [OpenAPI](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/overview?view=aspnetcore-10.0), [Identity API](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/identity-api-authorization?view=aspnetcore-10.0) и [изменениям .NET 10](https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0?view=aspnetcore-10.0).
