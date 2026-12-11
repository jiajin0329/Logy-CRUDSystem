using System.ComponentModel.DataAnnotations;
using Logy.CRUDSystem.Domain.Common;
using Logy.CRUDSystem.Domain.Enums;

namespace Logy.CRUDSystem.Domain.Entities;

/// <summary>記錄待辦事項的內容與目前狀態。</summary>
public sealed class TodoItem : BaseEntity
{
    public const int MaxTitleLength = 200;
    public const int MaxDescriptionLength = 2000;

    public required string Title
    {
        get;
        set
        {
            ValidateTitle(value);
            field = value;
        }
    }

    public string? Description
    {
        get;
        set
        {
            ValidateDescription(value);
            field = value;
        }
    }

    public TodoStatus Status
    {
        get;
        set
        {
            ValidateStatus(value);
            field = value;
        }
    } = TodoStatus.NotStarted;

    /// <summary>在套用任何欄位前驗證整筆輸入，錯誤包含對應欄位名稱。</summary>
    public static void Validate(string title, string? description, TodoStatus status)
    {
        ValidateTitle(title);
        ValidateDescription(description);
        ValidateStatus(status);
    }

    private static void ValidateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title) || title.Length > MaxTitleLength)
        {
            throw InvalidField(nameof(Title), $"請輸入 1 至 {MaxTitleLength} 字元且含有非空白字元的標題。");
        }
    }

    private static void ValidateDescription(string? description)
    {
        if (description?.Length > MaxDescriptionLength)
        {
            throw InvalidField(nameof(Description), $"說明最多可輸入 {MaxDescriptionLength} 字元。");
        }
    }

    private static void ValidateStatus(TodoStatus status)
    {
        if (!Enum.IsDefined(status))
        {
            throw InvalidField(nameof(Status), "請選擇有效的待辦狀態。");
        }
    }

    private static ValidationException InvalidField(string fieldName, string message) =>
        new(new ValidationResult(message, [fieldName]), null, null);
}
