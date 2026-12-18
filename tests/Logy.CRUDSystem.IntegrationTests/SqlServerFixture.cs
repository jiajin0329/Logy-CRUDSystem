using Logy.CRUDSystem.Infrastructure;
using Logy.CRUDSystem.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Logy.CRUDSystem.IntegrationTests;

public sealed class SqlServerFixture : IAsyncLifetime
{
    private ServiceProvider? _services;

    public async Task InitializeAsync()
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets<SqlServerFixture>(optional: true)
            .AddEnvironmentVariables()
            .Build();
        var testConnection = configuration.GetConnectionString("TestConnection");
        if (string.IsNullOrWhiteSpace(testConnection))
        {
            throw new InvalidOperationException(
                "請設定整合測試專案的 User Secrets「ConnectionStrings:TestConnection」或環境變數 ConnectionStrings__TestConnection。");
        }

        var database = new SqlConnectionStringBuilder(testConnection).InitialCatalog;
        string[] reserved = ["master", "model", "msdb", "tempdb"];
        if (string.IsNullOrWhiteSpace(database) || reserved.Contains(database, StringComparer.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("測試連線必須明確指定獨立的測試資料庫。");
        }

        var options = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Database:Provider"] = "SqlServer",
            ["ConnectionStrings:DefaultConnection"] = testConnection
        }).Build();
        _services = new ServiceCollection().AddInfrastructure(options).BuildServiceProvider(validateScopes: true);
        await using var scope = CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();
    }

    public AsyncServiceScope CreateScope() => _services!.CreateAsyncScope();

    public async Task DisposeAsync()
    {
        if (_services is not null)
        {
            await _services.DisposeAsync();
        }
    }
}
