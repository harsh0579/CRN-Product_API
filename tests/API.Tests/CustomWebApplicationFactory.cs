using CRN.ProductApi.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CRN.ProductApi.API.Tests;

/// <summary>
/// Boots the real API pipeline (routing, middleware, auth, Swagger, etc.) but swaps the
/// SQL Server DbContext for an EF Core InMemory one, so integration tests don't need a
/// real database - only Docker Compose / production use SQL Server.
/// </summary>
public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            var dbContextDescriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));

            if (dbContextDescriptor is not null)
            {
                services.Remove(dbContextDescriptor);
            }

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseInMemoryDatabase("ApiTestsDb_" + Guid.NewGuid()));
        });
    }
}
