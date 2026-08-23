using System.IdentityModel.Tokens.Jwt;
using CRN.ProductApi.API.Extensions;
using CRN.ProductApi.API.Middleware;
using CRN.ProductApi.Infrastructure.Data;
using CRN.ProductApi.Infrastructure.Logging;
using Microsoft.EntityFrameworkCore;
using Serilog;

// Keep JWT claim types as-is ("sub", "unique_name", ...) instead of ASP.NET Core's
// default remapping to long .NET/XML claim URIs - makes reading claims in controllers simpler.
JwtSecurityTokenHandler.DefaultMapInboundClaims = false;

var builder = WebApplication.CreateBuilder(args);

// ---- Logging ----
// The actual sink/level configuration lives in Infrastructure/Logging/SerilogConfigurator,
// matching the "Infrastructure/Logging" folder called for in the project structure.
builder.Host.UseSerilog((context, configuration) => SerilogConfigurator.Configure(configuration));

// ---- Services ----
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddApiFilters();
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddSwaggerDocumentation();
builder.Services.AddResponseCompression();

builder.Services.AddCors(options =>
{
    // Open policy for local development / assessment purposes only.
    options.AddPolicy("Default", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

// ---- Make sure the database/schema exists on startup (handy for `docker-compose up`) ----
// Using EnsureCreated() here (instead of Migrate()) keeps first-time local setup to a single
// command, with no separate "generate + apply migrations" step. A real production pipeline
// would switch this to versioned EF Core migrations applied as part of deployment.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.EnsureCreated();
}

// ---- Middleware pipeline ----
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "CRN Product API v1");
});

app.UseResponseCompression();
app.UseCors("Default");
app.UseMiddleware<SecurityHeadersMiddleware>();

// Safe to leave enabled even though the container only exposes HTTP on 8080 (see Dockerfile):
// with no HTTPS endpoint configured, this middleware just skips the redirect instead of
// erroring. In production, TLS is normally terminated in front of the container (load
// balancer / reverse proxy) - this covers the case where the app itself is reached over HTTP.
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

// Exposed so WebApplicationFactory<Program> can spin up the API in integration tests.
public partial class Program { }
