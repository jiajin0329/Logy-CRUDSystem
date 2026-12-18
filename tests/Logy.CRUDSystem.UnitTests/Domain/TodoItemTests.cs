using System.ComponentModel.DataAnnotations;
using Logy.CRUDSystem.Domain.Entities;
using Logy.CRUDSystem.Domain.Enums;
using Xunit;

namespace Logy.CRUDSystem.UnitTests.Domain;

public sealed class TodoItemTests
{
    [Fact]
    public void NewItemHasGeneratedIdAndDefaultStatus()
    {
        var item = new TodoItem { Title = "待辦" };
        Assert.NotEqual(Guid.Empty, item.Id);
        Assert.NotEqual(item.Id, new TodoItem { Title = "另一筆" }.Id);
        Assert.Equal(TodoStatus.NotStarted, item.Status);
        Assert.Null(item.Description);
        Assert.Null(item.UpdatedAt);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" \t")]
    public void RejectsMissingTitle(string? title) =>
        Assert.Throws<ValidationException>(() => new TodoItem { Title = title! });

    [Fact]
    public void EnforcesLengthsAndDefinedStatusOnAssignment()
    {
        var item = new TodoItem { Title = new string('字', 200), Description = new string('字', 2000) };
        Assert.Throws<ValidationException>(() => item.Title += "字");
        Assert.Throws<ValidationException>(() => item.Description += "字");
        Assert.Throws<ValidationException>(() => item.Status = (TodoStatus)4);
        Assert.Equal(200, item.Title.Length);
        Assert.Equal(2000, item.Description!.Length);
        Assert.Equal(TodoStatus.NotStarted, item.Status);
    }
}
