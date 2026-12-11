using Logy.CRUDSystem.Application.Interfaces;
using Logy.CRUDSystem.Domain.Common;

namespace Logy.CRUDSystem.Application.Common;

/// <summary>統一 CRUD 的查詢、系統時間與提交順序，衍生服務提供映射與驗證。</summary>
public abstract class CrudService<TEntity, TDto, TCreateDto, TUpdateDto>(
    IRepository<TEntity> repository, IUnitOfWork unitOfWork, TimeProvider timeProvider)
    : ICrudService<TDto, TCreateDto, TUpdateDto>
    where TEntity : BaseEntity
    where TDto : class
{
    public async Task<IReadOnlyList<TDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await repository.GetAllAsync(cancellationToken);
        return entities.OrderByDescending(entity => entity.CreatedAt).Select(MapToDto).ToArray();
    }

    public async Task<TDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetByIdAsync(id, cancellationToken);
        return entity is null ? null : MapToDto(entity);
    }

    public async Task<TDto> CreateAsync(TCreateDto dto, CancellationToken cancellationToken = default)
    {
        await ValidateCreateAsync(dto, cancellationToken);
        var entity = MapToEntity(dto);
        entity.CreatedAt = timeProvider.GetUtcNow();
        entity.UpdatedAt = null;
        await repository.AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return MapToDto(entity);
    }

    public async Task<bool> UpdateAsync(Guid id, TUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return false;
        }

        await ValidateUpdateAsync(entity, dto, cancellationToken);
        ApplyUpdate(entity, dto);
        entity.UpdatedAt = timeProvider.GetUtcNow();
        repository.Update(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetByIdAsync(id, cancellationToken);
        if (entity is null)
        {
            return false;
        }

        await ValidateDeleteAsync(entity, cancellationToken);
        repository.Delete(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    protected abstract TDto MapToDto(TEntity entity);
    protected abstract TEntity MapToEntity(TCreateDto dto);
    protected abstract void ApplyUpdate(TEntity entity, TUpdateDto dto);

    protected virtual Task ValidateCreateAsync(TCreateDto dto, CancellationToken cancellationToken) =>
        Task.CompletedTask;

    protected virtual Task ValidateUpdateAsync(TEntity entity, TUpdateDto dto, CancellationToken cancellationToken) =>
        Task.CompletedTask;

    protected virtual Task ValidateDeleteAsync(TEntity entity, CancellationToken cancellationToken) =>
        Task.CompletedTask;
}
