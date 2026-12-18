using Logy.CRUDSystem.Domain.Entities;
using Logy.CRUDSystem.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace Logy.CRUDSystem.Infrastructure.Persistence;

/// <summary>管理應用程式的資料表映射與變更追蹤。</summary>
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<TodoItem> TodoItems => Set<TodoItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new TodoItemConfiguration());
    }
}
