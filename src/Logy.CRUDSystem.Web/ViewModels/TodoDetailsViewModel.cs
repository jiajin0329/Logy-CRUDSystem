namespace Logy.CRUDSystem.Web.ViewModels;

public sealed record TodoDetailsViewModel(Guid Id, string Title, string? Description,
    string Status, string CreatedAt, string? UpdatedAt);
