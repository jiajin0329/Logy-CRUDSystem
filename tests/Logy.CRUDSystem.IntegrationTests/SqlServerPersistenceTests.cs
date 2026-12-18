using Logy.CRUDSystem.Application.Interfaces;
using Logy.CRUDSystem.Domain.Entities;
using Logy.CRUDSystem.Domain.Enums;
using Logy.CRUDSystem.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Logy.CRUDSystem.IntegrationTests;

public sealed class SqlServerPersistenceTests(SqlServerFixture fixture) : IClassFixture<SqlServerFixture>
{
    [Fact]
    public async Task RepositoryWritesBecomeVisibleInNewScopeOnlyAfterCommitAsync()
    {
        var item = new TodoItem
        {
            Title = new string('字', 200),
            Description = new string('字', 2000),
            Status = TodoStatus.InReview,
            CreatedAt = DateTimeOffset.UtcNow
        };
        try
        {
            await using (var scope = fixture.CreateScope())
            {
                var repository = scope.ServiceProvider.GetRequiredService<IRepository<TodoItem>>();
                await repository.AddAsync(item);
                Assert.Null(await ReadAsync(item.Id));
                Assert.Equal(1, await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync());
            }

            var updatedAt = item.CreatedAt.AddHours(1);
            await using (var scope = fixture.CreateScope())
            {
                var repository = scope.ServiceProvider.GetRequiredService<IRepository<TodoItem>>();
                var loaded = Assert.IsType<TodoItem>(await repository.GetByIdAsync(item.Id));
                Assert.Equal((item.Title, item.Description, item.Status, item.CreatedAt),
                    (loaded.Title, loaded.Description, loaded.Status, loaded.CreatedAt));
                Assert.Null(loaded.UpdatedAt);
                Assert.Contains(await repository.GetAllAsync(), todo => todo.Id == item.Id);
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var status = await db.Database.SqlQuery<int>(
                    $"SELECT Status AS Value FROM dbo.TodoItems WHERE Id = {item.Id}").SingleAsync();
                Assert.Equal(2, status);

                loaded.Title = "更新";
                loaded.Description = null;
                loaded.Status = TodoStatus.Completed;
                loaded.UpdatedAt = updatedAt;
                repository.Update(loaded);
                Assert.Equal(item.Title, (await ReadAsync(item.Id))?.Title);
                Assert.Equal(1, await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync());
            }

            await using (var scope = fixture.CreateScope())
            {
                var repository = scope.ServiceProvider.GetRequiredService<IRepository<TodoItem>>();
                var loaded = Assert.IsType<TodoItem>(await repository.GetByIdAsync(item.Id));
                Assert.Equal(("更新", TodoStatus.Completed, item.CreatedAt, updatedAt),
                    (loaded.Title, loaded.Status, loaded.CreatedAt, loaded.UpdatedAt));
                Assert.Null(loaded.Description);
                repository.Delete(loaded);
                Assert.NotNull(await ReadAsync(item.Id));
                Assert.Equal(1, await scope.ServiceProvider.GetRequiredService<IUnitOfWork>().SaveChangesAsync());
            }
            Assert.Null(await ReadAsync(item.Id));
        }
        finally
        {
            await using var scope = fixture.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await db.TodoItems.Where(todo => todo.Id == item.Id).ExecuteDeleteAsync();
        }
    }

    private async Task<TodoItem?> ReadAsync(Guid id)
    {
        await using var scope = fixture.CreateScope();
        return await scope.ServiceProvider.GetRequiredService<IRepository<TodoItem>>().GetByIdAsync(id);
    }

    [Fact]
    public async Task MigratedTableHasExpectedColumnTypesLengthsNullabilityAndPrimaryKeyAsync()
    {
        await using var scope = fixture.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var columns = await db.Database.SqlQueryRaw<string>("""
            SELECT CONCAT(name, '/', TYPE_NAME(user_type_id), '/', max_length, '/', is_nullable) AS Value
            FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.TodoItems') ORDER BY name
            """).ToListAsync();
        Assert.Equal(new[] { "CreatedAt/datetimeoffset/10/0", "Description/nvarchar/4000/1",
            "Id/uniqueidentifier/16/0", "Status/int/4/0", "Title/nvarchar/400/0", "UpdatedAt/datetimeoffset/10/1" },
            columns);

        var keyColumns = await db.Database.SqlQueryRaw<string>("""
            SELECT COL_NAME(i.object_id, c.column_id) AS Value FROM sys.indexes i
            JOIN sys.index_columns c ON c.object_id = i.object_id AND c.index_id = i.index_id
            WHERE i.object_id = OBJECT_ID(N'dbo.TodoItems') AND i.is_primary_key = 1
            """).ToListAsync();
        Assert.Equal(new[] { "Id" }, keyColumns);
    }

    [Theory]
    [InlineData(null, 0, 515)]
    [InlineData(201, 0, 2628)]
    [InlineData(1, 2001, 2628)]
    public async Task DatabaseEnforcesRequiredTitleAndStringLengthsAsync(int? titleLength, int descriptionLength,
        int expectedError)
    {
        await using var scope = fixture.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await using var transaction = await db.Database.BeginTransactionAsync();
        var title = titleLength is int length ? new string('字', length) : null;
        var description = new string('字', descriptionLength);
        var exception = await Assert.ThrowsAsync<SqlException>(() => db.Database.ExecuteSqlAsync(
            $"INSERT INTO dbo.TodoItems (Id, Title, Description, Status, CreatedAt) VALUES ({Guid.NewGuid()}, {title}, {description}, 0, SYSUTCDATETIME())"));
        // 不同 SQL Server 版本可能以 8152 或 2628 回報截斷。
        if (expectedError == 2628)
        {
            Assert.Contains(exception.Number, new[] { 8152, 2628 });
        }
        else
        {
            Assert.Equal(expectedError, exception.Number);
        }
    }
}
