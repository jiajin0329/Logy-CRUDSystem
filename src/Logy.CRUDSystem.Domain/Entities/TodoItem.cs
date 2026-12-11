using Logy.CRUDSystem.Domain.Common;
using Logy.CRUDSystem.Domain.Enums;

namespace Logy.CRUDSystem.Domain.Entities;

/// <summary>記錄待辦事項的內容與目前狀態。</summary>
public sealed class TodoItem : BaseEntity
{
    public const int MaxTitleLength = 200;
    public const int MaxDescriptionLength = 2000;

    public required string Title { get; set; }
    public string? Description { get; set; }
    public TodoStatus Status { get; set; } = TodoStatus.NotStarted;
}
