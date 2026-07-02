using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.MsSql;
using YukiAssignmentBlog.Infrastructure.Persistence;

namespace YukiAssignmentBlog.Tests.Integration
{
    public class BlogApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
    {
        private readonly MsSqlContainer _sqlContainer =
            new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest").Build();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                // Remove the original app SQL Server registration
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<BlogDbContext>));
                if (descriptor is not null)
                    services.Remove(descriptor);

                // Point the DbContext at the Testcontainers SQL Server
                services.AddDbContext<BlogDbContext>(options =>
                    options.UseSqlServer(_sqlContainer.GetConnectionString()));
            });
        }

        public async Task InitializeAsync() => await _sqlContainer.StartAsync();

        public new async Task DisposeAsync()
        {
            await _sqlContainer.StopAsync();
            await base.DisposeAsync();
        }
    }
}
