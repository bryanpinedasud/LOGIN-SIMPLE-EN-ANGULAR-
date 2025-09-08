using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Antiforgery;

var builder = WebApplication.CreateBuilder(args);


var clientOrigin = "http://localhost:4200";
builder.Services.AddCors(options =>
{
    options.AddPolicy("spa", p => p
        .WithOrigins(clientOrigin)
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials());
});

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "APP_SESSION";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.LoginPath = "/api/auth/unauthorized";
        options.SlidingExpiration = true;
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
    });

builder.Services.AddAuthorization();
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-XSRF-TOKEN";
    options.Cookie.Name = "XSRF-TOKEN";
    options.Cookie.HttpOnly = false;
    options.Cookie.SameSite = SameSiteMode.Lax;
});

var app = builder.Build();
app.UseCors("spa");
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();


app.MapGet("/api/auth/csrf", (IAntiforgery antiforgery, HttpContext ctx) =>
{
    antiforgery.GetAndStoreTokens(ctx);
    return Results.Ok(new { message = "CSRF cookie set" });
});


app.MapPost("/api/auth/login", async (HttpContext ctx, IAntiforgery antiforgery) =>
{
    await antiforgery.ValidateRequestAsync(ctx);
    var body = await ctx.Request.ReadFromJsonAsync<LoginRequest>();
    if (body is null) return Results.BadRequest();

    if (body.Username == "admin" && body.Password == "admin123")
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, body.Username),
            new Claim("displayName", body.Username)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);
        await ctx.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
        return Results.Ok(new { username = body.Username });
    }

    return Results.Unauthorized();
});

app.MapGet("/api/auth/me", (HttpContext ctx) =>
{
    if (!ctx.User.Identity?.IsAuthenticated ?? true)
        return Results.Unauthorized();

    return Results.Ok(new { username = ctx.User.Identity?.Name });
}).RequireAuthorization();

app.MapPost("/api/auth/logout", async (HttpContext ctx) =>
{
    await ctx.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.Ok(new { message = "logged out" });
}).RequireAuthorization();

app.Run();

record LoginRequest(string Username, string Password);
