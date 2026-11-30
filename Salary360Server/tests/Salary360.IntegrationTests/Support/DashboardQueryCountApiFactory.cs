using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Salary360.Infrastructure.Persistence;

namespace Salary360.IntegrationTests.Support;

public sealed class DashboardQueryCountApiFactory : ApiFactory
{
    public CountingDbCommandInterceptor CommandCounter { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.AddSingleton(CommandCounter);
            services.AddDbContext<AppDbContext>((serviceProvider, options) =>
            {
                var connectionString = serviceProvider.GetRequiredService<IConfiguration>()
                    .GetConnectionString("DefaultConnection")
                    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");
                options.UseSqlite(connectionString);
                options.AddInterceptors(serviceProvider.GetRequiredService<CountingDbCommandInterceptor>());
            });
        });
    }
}