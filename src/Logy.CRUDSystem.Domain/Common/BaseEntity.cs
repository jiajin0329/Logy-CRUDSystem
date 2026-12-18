namespace Logy.CRUDSystem.Domain.Common;

/// <summary>提供實體的識別碼及 UTC 建立、修改時間。</summary>
public abstract class BaseEntity
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}
