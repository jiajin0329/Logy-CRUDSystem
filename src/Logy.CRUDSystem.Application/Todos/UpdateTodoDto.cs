using Logy.CRUDSystem.Domain.Enums;

namespace Logy.CRUDSystem.Application.Todos;

/// <summary>修改待辦時可指定的欄位。</summary>
public sealed record UpdateTodoDto(string Title, string? Description, TodoStatus Status);
