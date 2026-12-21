using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using SnookerTournamentAPI.Data;
using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Services;

namespace SnookerTournamentAPI.IntegrationTests
{
    public class TestWebApplicationFactory : WebApplicationFactory<Program>
    {
        private SqliteConnection _connection = null!;
        public TestNotificationService TestNotificationService { get; set; } = new();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");

            builder.ConfigureServices(services =>
            {
                // Ta bort SQL Server-konfigurationen
                services.Remove(
                    services.Single(
                        d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>)));

                // Byt ut Notification mot en testimplemantation
                services.Remove(
                    services.Single(
                        d => d.ServiceType == typeof(INotificationService)));
                services.AddSingleton<INotificationService>(TestNotificationService);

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
            TestNotificationService.SentPlayers.Clear();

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

            var tournament = new Tournament { Name = name };
            context.Tournaments.Add(tournament);
            context.SaveChanges();

            return tournament.Id;
        }
    }
}
