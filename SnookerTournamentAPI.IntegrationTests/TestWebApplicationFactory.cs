using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Identity.Client;
using SnookerTournamentAPI.Data;

namespace SnookerTournamentAPI.IntegrationTests
{
    public class TestWebApplicationFactory : WebApplicationFactory<Program>
    {
        private SqliteConnection _connection = null!;

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureServices(services =>
            {
                // Ta bort SQL Server-konfigurationen
                //var descriptor = services.Single(
                //    d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
                //services.Remove(descriptor);
                services.Remove(
                    services.Single(
                        d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>)));

                // Skapa SQLite in-memory
                _connection = new SqliteConnection("DataSource=:memory");
                _connection.Open();

                // Registrera ApplicationDbContext igen, nu med SQLite
                services.AddDbContext<ApplicationDbContext>(options =>
                    options.UseSqlite(_connection));

                // Skapa databasen
                var serviceProvider = services.BuildServiceProvider();
                using var scope = serviceProvider.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                context.Database.EnsureCreated();
            });        
        }

        public void ResetDatabase()
        {
            using var scope = Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing)
            {
                _connection?.Dispose();                            
            }
        }
    }
}
