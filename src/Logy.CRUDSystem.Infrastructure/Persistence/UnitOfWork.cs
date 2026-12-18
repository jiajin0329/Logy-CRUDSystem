using Logy.CRUDSystem.Application.Interfaces;

namespace Logy.CRUDSystem.Infrastructure.Persistence;

/// <summary>提交目前工作範圍的 DbContext 所追蹤的異動。</summary>
internal sealed class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        context.SaveChangesAsync(cancellationToken);
}
