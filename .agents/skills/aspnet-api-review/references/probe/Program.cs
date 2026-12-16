using System.Net;
using System.ComponentModel.DataAnnotations;
using System.Net.Http.Json;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder();
builder.WebHost.ConfigureKestrel(server => server.Listen(IPAddress.Loopback, 0));
builder.Logging.ClearProviders();

// Ключи и билеты живут только в этом тестовом процессе.
builder.Services.AddDataProtection().UseEphemeralDataProtectionProvider();
builder.Services.AddAuthentication("probe").AddCookie("probe");
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser()
        .RequireAssertion(_ => false).Build())
    .AddPolicy("directory", p => p.RequireAuthenticatedUser()
        .RequireClaim("club").RequireClaim("module", "directory"))
    .AddPolicy("read", p => p.RequireClaim("permission", "read"))
    .AddPolicy("write", p => p.RequireClaim("permission", "write"));
builder.Services.AddScoped<IAuthorizationHandler, SameClubHandler>();
builder.Services.AddScoped<RequestMarker>();
builder.Services.AddProblemDetails();
builder.Services.AddValidation();
builder.Services.AddHealthChecks();
builder.Services.AddOutputCache();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddFixedWindowLimiter("once", policy =>
    {
        policy.PermitLimit = 1;
        policy.QueueLimit = 0;
        policy.Window = TimeSpan.FromMinutes(5);
    });
});

await using var app = builder.Build();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
app.UseOutputCache();

app.MapHealthChecks("/live").AllowAnonymous();
app.MapGet("/unclassified", () => TypedResults.Ok("unexpected"));
app.MapGet("/limited", () => "one").AllowAnonymous().RequireRateLimiting("once");
int executions = 0;
app.MapGet("/public", () => Interlocked.Increment(ref executions)).AllowAnonymous()
    .CacheOutput(policy => policy.Expire(TimeSpan.FromMinutes(1)));

var directory = app.MapGroup("/directory").RequireAuthorization("directory");
directory.MapGet("/untyped", IResult () => Results.Ok("example")).RequireAuthorization("read");
directory.MapGet("/scope", (RequestMarker first, HttpContext context) =>
{
    var second = context.RequestServices.GetRequiredService<RequestMarker>();
    return first == second ? first.Id : Guid.Empty;
});
directory.MapGet("/{id:int}", async Task<Results<Ok<string>, NotFound, ForbidHttpResult>>
    (int id, HttpContext context, IAuthorizationService auth) =>
{
    // Фикстура проверяет изоляцию даже при одинаковом локальном ID.
    var club = context.User.FindFirstValue("club");
    Entry? entry = (club, id) switch
    {
        ("A", 1) => new("A", "A1"),
        ("B", 1) => new("B", "B1"),
        ("B", 2) => new("B", "B2"),
        _ => null
    };
    if (entry is null) { return TypedResults.NotFound(); }
    var result = await auth.AuthorizeAsync(context.User, entry, new SameClub());
    return result.Succeeded ? TypedResults.Ok(entry.Name) : TypedResults.Forbid();
}).RequireAuthorization("read");
int writes = 0;
directory.MapPost("/", (Input input) =>
{
    writes++;
    return TypedResults.Ok(input.Name!.Trim());
}).RequireAuthorization("write");

await app.StartAsync();
try
{
    var address = new Uri(app.Urls.Single());
    using var handler = new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false, UseProxy = false };
    using var client = new HttpClient(handler) { BaseAddress = address };
    var cookie = app.Services.GetRequiredService<IOptionsMonitor<CookieAuthenticationOptions>>().Get("probe");
    string Ticket(string club, bool licensed = true, bool read = true, bool write = false)
    {
        var identity = new ClaimsIdentity("probe");
        identity.AddClaim(new Claim("club", club));
        if (licensed) { identity.AddClaim(new Claim("module", "directory")); }
        if (read) { identity.AddClaim(new Claim("permission", "read")); }
        if (write) { identity.AddClaim(new Claim("permission", "write")); }
        var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity), "probe");
        return $"{cookie.Cookie.Name}={cookie.TicketDataFormat.Protect(ticket)}";
    }

    int count = 0;
    void Check(bool success, string scenario)
    {
        if (!success) { throw new InvalidOperationException(scenario); }
        Console.WriteLine($"OK {++count} {scenario}");
    }

    async Task<string> Request(string url, int status, string? session = null, Input? body = null)
    {
        using var request = new HttpRequestMessage(body is null ? HttpMethod.Get : HttpMethod.Post, url);
        if (session is not null) { request.Headers.Add("Cookie", session); }
        if (body is not null) { request.Content = JsonContent.Create(body); }
        using var response = await client.SendAsync(request);
        Check((int)response.StatusCode == status, $"{url} expected {status}, received {(int)response.StatusCode}");
        if (status == 400)
        {
            Check(response.Content.Headers.ContentType?.MediaType == "application/problem+json", "ProblemDetails");
        }
        return await response.Content.ReadAsStringAsync();
    }

    var a = Ticket("A");
    var b = Ticket("B");
    await Request("/live", 200);
    await Request("/directory/untyped", 302);
    await Request("/directory/1", 401);
    await Request("/directory/1", 403, Ticket("A", licensed: false));
    await Request("/directory/1", 403, Ticket("A", read: false));
    await Request("/unclassified", 403, a);
    Check(await Request("/directory/1", 200, a) == "\"A1\"", "A1");
    Check(await Request("/directory/1", 200, b) == "\"B1\"", "B1");
    await Request("/directory/2", 404, a);
    await Request("/directory/2", 200, b);
    using var scope = app.Services.CreateScope();
    var authorization = scope.ServiceProvider.GetRequiredService<IAuthorizationService>();
    var user = new ClaimsPrincipal(new ClaimsIdentity([new Claim("club", "A")], "probe"));
    Check(!(await authorization.AuthorizeAsync(user, new Entry("B", "B1"), new SameClub())).Succeeded,
        "foreign resource denied");
    await Request("/directory/", 403, a, new Input("ok"));
    var writer = Ticket("A", write: true);
    await Request("/directory/", 400, writer, new Input(" "));
    await Request("/directory/", 400, writer, new Input(null));
    Check(writes == 0, "unauthorized and invalid requests skipped the handler");
    await Request("/directory/", 200, writer, new Input("ok"));
    Check(writes == 1, "one valid write reached the handler");
    var first = await Request("/directory/scope", 200, a);
    var next = await Request("/directory/scope", 200, a);
    Check(first != next && !first.Contains(Guid.Empty.ToString()) && !next.Contains(Guid.Empty.ToString()), "scopes");
    await Request("/limited", 200);
    await Request("/limited", 429);
    await Request("/public", 200);
    await Request("/public", 200);
    Check(executions == 1, "public cache");
    Console.WriteLine($"{count} checks passed");
}
finally
{
    await app.StopAsync();
}

public sealed record Input([property: Required] string? Name);
internal sealed record Entry(string Club, string Name);
internal sealed class RequestMarker { public Guid Id { get; } = Guid.NewGuid(); }
internal sealed class SameClub : IAuthorizationRequirement;
internal sealed class SameClubHandler : AuthorizationHandler<SameClub, Entry>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, SameClub requirement, Entry resource)
    {
        if (context.User.HasClaim("club", resource.Club)) { context.Succeed(requirement); }
        return Task.CompletedTask;
    }
}
