using Logy.CRUDSystem.Application.Interfaces;
using Logy.CRUDSystem.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace Logy.CRUDSystem.Infrastructure.Persistence.Repositories;

/// <summary>透過目前工作範圍的 DbContext 查詢實體及登記異動。</summary>
internal sealed class Repository<TEntity>(AppDbContext context) : IRepository<TEntity> where TEntity : BaseEntity
{
    private readonly DbSet<TEntity> _entities = context.Set<TEntity>();

    public async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await _entities.AsNoTracking().ToListAsync(cancellationToken);

    public async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await _entities.FindAsync([id], cancellationToken);

    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default) =>
        await _entities.AddAsync(entity, cancellationToken);

    public void Update(TEntity entity) => _entities.Update(entity);

    public void Delete(TEntity entity) => _entities.Remove(entity);
}
