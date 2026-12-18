namespace Logy.CRUDSystem.Domain.Enums;

/// <summary>待辦事項狀態，數值對應資料庫儲存的整數。</summary>
public enum TodoStatus
{
    NotStarted = 0,
    InProgress = 1,
    InReview = 2,
    Completed = 3
}
