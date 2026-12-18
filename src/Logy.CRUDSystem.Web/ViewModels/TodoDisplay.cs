using System.Globalization;
using Logy.CRUDSystem.Domain.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Logy.CRUDSystem.Web.ViewModels;

/// <summary>統一待辦頁面的繁體中文狀態與台灣時間格式。</summary>
internal static class TodoDisplay
{
    public static string StatusName(TodoStatus status) => status switch
    {
        TodoStatus.NotStarted => "未開始",
        TodoStatus.InProgress => "處理中",
        TodoStatus.InReview => "確認中",
        TodoStatus.Completed => "已完成",
        _ => throw new ArgumentOutOfRangeException(nameof(status))
    };

    public static IEnumerable<SelectListItem> StatusOptions() =>
        Enum.GetValues<TodoStatus>().Select(status => new SelectListItem(StatusName(status), status.ToString()));

    public static string TaiwanTime(DateTimeOffset value) =>
        value.ToOffset(TimeSpan.FromHours(8)).ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
}
