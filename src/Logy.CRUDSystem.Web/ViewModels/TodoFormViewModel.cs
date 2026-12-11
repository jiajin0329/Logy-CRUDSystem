using Logy.CRUDSystem.Domain.Enums;

namespace Logy.CRUDSystem.Web.ViewModels;

/// <summary>新增與編輯表單共用的可編輯欄位。</summary>
public abstract class TodoFormViewModel
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TodoStatus Status { get; set; } = TodoStatus.NotStarted;
}
