namespace Logy.CRUDSystem.Web.ViewModels;

/// <summary>首頁待辦列表與每列所需的顯示欄位。</summary>
public sealed record TodoListViewModel(IReadOnlyList<TodoListItem> Items);

public sealed record TodoListItem(Guid Id, string Title, string Status, string CreatedAt);
