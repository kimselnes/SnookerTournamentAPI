using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using SnookerTournamentAPI.Data;
using SnookerTournamentAPI.Models;

namespace SnookerTournamentAPI.IntegrationTests
{
    public class TestWebApplicationFactory : WebApplicationFactory<Program>
    {
        private SqliteConnection _connection = null!;

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");

            builder.ConfigureServices(services =>
            {
                // Ta bort SQL Server-konfigurationen
                services.Remove(
                    services.Single(
                        d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>)));

                // Skapa SQLite in-memory
                _connection = new SqliteConnection("DataSource=:memory:");
                _connection.Open();

                // Registrera ApplicationDbContext igen, nu med SQLite
                services.AddDbContext<ApplicationDbContext>(options =>
                    options.UseSqlite(_connection));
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

        public int CreateTournament(string name = "Test Tournament")
        {
            using var scope = Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var tounament = new Tournament { Name = name };
            context.Tournaments.Add(tounament);
            context.SaveChanges();

            return tounament.Id;
        }
    }
}
