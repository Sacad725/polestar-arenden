using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;
using PolestarArenden.Api;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using PolestarArenden.Application.Auth;
using PolestarArenden.Infrastructure;
using PolestarArenden.Infrastructure.Auth;
using PolestarArenden.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// Render säger vilken port appen ska lyssna på.
var port = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrEmpty(port))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
}

// JWT-nyckeln får inte ligga i repot. I drift sätts den med miljövariabeln Jwt__Key.
// Lokalt och i tester skapas en slumpad nyckel när appen startar.
var jwtKey = builder.Configuration["Jwt:Key"];
if (string.IsNullOrWhiteSpace(jwtKey))
{
    if (builder.Environment.IsProduction())
    {
        throw new InvalidOperationException("Jwt__Key saknas. Sätt den som miljövariabel.");
    }
    jwtKey = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
    builder.Configuration["Jwt:Key"] = jwtKey;
}

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ExceptionHandler>();

var jwt = builder.Configuration.GetSection("Jwt").Get<JwtOptions>() ?? new JwtOptions();
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = jwt.Issuer,
            ValidAudience = jwt.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            NameClaimType = "name",
            RoleClaimType = "role",
        };
    });

// Allt kräver inloggning om inget annat sägs ([AllowAnonymous]). Annars 401.
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
});

var app = builder.Build();

// Skapa databasen med migreringar och fyll den med påhittad testdata.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await DbSeeder.SeedAsync(db, scope.ServiceProvider.GetRequiredService<IPasswordService>());
}

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// React-appen (byggd till wwwroot i Dockerfile) visas från samma adress som API:t.
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Alla sidor som inte är /api och inte en fil (t.ex. /assets/app.js) går till React, t.ex. /arenden/5.
// Okända /api-adresser ger fortfarande 404.
app.MapFallbackToFile("{**path:nonfile:regex(^(?!api/).*$)}", "index.html")
    .WithMetadata(new HttpMethodMetadata(["GET"]))
    .AllowAnonymous();

app.Run();

// Behövs för att integrationstesterna (WebApplicationFactory) ska hitta Program.
public partial class Program { }
