using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();


// Middleware #1: Error Handling (FIRST)

app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex)
    {
        // log to console (simple)
        Console.WriteLine($"Unhandled exception: {ex.Message}");

        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsJsonAsync(new
        {
            error = "Internal server error."
        });
    }
});


// Middleware #2: Token Authentication (NEXT)

// Simple token for assignment/demo (hardcoded). In real apps use config/secrets.
const string VALID_TOKEN = "MY_SECRET_TOKEN";

app.Use(async (context, next) =>
{
    var path = context.Request.Path.Value?.ToLowerInvariant() ?? "";

    // Allow Swagger without token (so you can still test easily)
    if (path.StartsWith("/swagger"))
    {
        await next();
        return;
    }

    // Expect: Authorization: Bearer MY_SECRET_TOKEN
    if (!context.Request.Headers.TryGetValue("Authorization", out var authHeader))
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new { error = "Unauthorized", message = "Missing Authorization header." });
        return;
    }

    var header = authHeader.ToString();
    if (!header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new { error = "Unauthorized", message = "Authorization must be 'Bearer <token>'." });
        return;
    }

    var token = header["Bearer ".Length..].Trim();
    if (token != VALID_TOKEN)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new { error = "Unauthorized", message = "Invalid token." });
        return;
    }

    await next();
});


// Middleware #3: Logging (LAST)

app.Use(async (context, next) =>
{
    var sw = Stopwatch.StartNew();
    await next();
    sw.Stop();

    var method = context.Request.Method;
    var path = context.Request.Path.Value ?? "";
    var status = context.Response.StatusCode;

    Console.WriteLine($"HTTP {method} {path} => {status} ({sw.ElapsedMilliseconds}ms)");
});

// app.UseHttpsRedirection(); // keep off if you saw HTTPS port warning

app.MapControllers();
app.Run();
