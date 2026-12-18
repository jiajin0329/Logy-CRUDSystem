using Logy.CRUDSystem.Application.Interfaces;
using Logy.CRUDSystem.Infrastructure.Persistence;
using Logy.CRUDSystem.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Logy.CRUDSystem.Infrastructure;

/// <summary>依設定註冊資料存取元件。</summary>
public static class DependencyInjection
{
    /// <summary>使用指定的資料庫提供者與開發連線註冊 AppDbContext。</summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        if (!string.Equals(configuration["Database:Provider"], "SqlServer", StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("請將 Database:Provider 設為 SqlServer。");
        }

        services.AddDbContext<AppDbContext>(options =>
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException("請透過 User Secrets 或環境變數設定 ConnectionStrings:DefaultConnection。");
            }

            options.UseSqlServer(connectionString);
        });

        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }
}
