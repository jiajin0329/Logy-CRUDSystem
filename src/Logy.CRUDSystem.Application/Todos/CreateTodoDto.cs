using Logy.CRUDSystem.Domain.Enums;

namespace Logy.CRUDSystem.Application.Todos;

/// <summary>新增待辦時可指定的欄位。</summary>
public sealed record CreateTodoDto(string Title, string? Description = null, TodoStatus Status = TodoStatus.NotStarted);
