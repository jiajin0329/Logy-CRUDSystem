namespace Logy.CRUDSystem.Application.Interfaces;

/// <summary>提供以 DTO 查詢、新增、修改及刪除資料的服務。</summary>
public interface ICrudService<TDto, TCreateDto, TUpdateDto>
{
    Task<IReadOnlyList<TDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TDto> CreateAsync(TCreateDto dto, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(Guid id, TUpdateDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
