using System.ComponentModel.DataAnnotations;
using Logy.CRUDSystem.Domain.Enums;

namespace Logy.CRUDSystem.Web.ViewModels;

/// <summary>新增與編輯表單共用的可編輯欄位。</summary>
public abstract class TodoFormViewModel
{
    [Required(ErrorMessage = "請輸入含有非空白字元的標題。")]
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    [Display(Name = "狀態")]
    public TodoStatus Status { get; set; } = TodoStatus.NotStarted;
}
