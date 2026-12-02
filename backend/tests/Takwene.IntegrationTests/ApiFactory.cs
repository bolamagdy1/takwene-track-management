using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Takwene.Infrastructure.Persistence;

namespace Takwene.IntegrationTests;

/// <summary>
/// Boots the real API against a throwaway SQL Server database built from the real migrations
/// (so seed data and constraints are exercised exactly as in production). The database is dropped
/// when the fixture is disposed.
///
/// Server: TAKWENE_TEST_SQLSERVER env var (a connection string without a database), defaulting to the
/// local default instance with Windows authentication.
/// </summary>
public class ApiFactory : WebApplicationFactory<Program>
{
    public const string Username = "tester";
    public const string Password = "Integration#Pass1";

    private readonly string _connectionString;

    public ApiFactory()
    {
        var server = Environment.GetEnvironmentVariable("TAKWENE_TEST_SQLSERVER")
                     ?? "Server=localhost;Trusted_Connection=True;TrustServerCertificate=True";
        _connectionString = new SqlConnectionStringBuilder(server)
        {
            InitialCatalog = $"TakweneTests_{Guid.NewGuid():N}",
        }.ConnectionString;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:Default", _connectionString);
        builder.UseSetting("Database:MigrateOnStartup", "true");
        builder.UseSetting("Jwt:Key", "integration-tests-signing-key-0123456789abcdef");
        builder.UseSetting("RateLimiting:AuthPermitsPerMinute", "1000");
        builder.UseSetting("Auth:Users:0:Username", Username);
        builder.UseSetting("Auth:Users:0:PasswordHash", Takwene.Infrastructure.Auth.PasswordHasher.Hash(Password));
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (!disposing) return;

        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(_connectionString).Options;
        using var db = new AppDbContext(options);
        db.Database.EnsureDeleted();
    }
}
