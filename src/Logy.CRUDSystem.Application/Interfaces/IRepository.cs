using Logy.CRUDSystem.Domain.Common;

namespace Logy.CRUDSystem.Application.Interfaces;

/// <summary>查詢實體與登記異動，由同一工作單元統一提交。</summary>
public interface IRepository<TEntity> where TEntity : BaseEntity
{
    Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);
    void Update(TEntity entity);
    void Delete(TEntity entity);
}
