using Logy.CRUDSystem.Domain.Enums;

namespace Logy.CRUDSystem.Application.Todos;

/// <summary>供展示層讀取的待辦內容及系統欄位。</summary>
public sealed record TodoDto(Guid Id, string Title, string? Description, TodoStatus Status,
    DateTimeOffset CreatedAt, DateTimeOffset? UpdatedAt);
