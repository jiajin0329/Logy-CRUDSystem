using System.ComponentModel.DataAnnotations;
using Logy.CRUDSystem.Application.Interfaces;
using Logy.CRUDSystem.Application.Todos;
using Logy.CRUDSystem.Domain.Enums;
using Logy.CRUDSystem.Web.Controllers;
using Logy.CRUDSystem.Web.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using NSubstitute;
using Xunit;

namespace Logy.CRUDSystem.UnitTests.Web;

public sealed class TodoControllerTests : IDisposable
{
    private readonly ICrudService<TodoDto, CreateTodoDto, UpdateTodoDto> _service =
        Substitute.For<ICrudService<TodoDto, CreateTodoDto, UpdateTodoDto>>();
    private readonly CancellationTokenSource _cancellation = new();
    private CancellationToken Token => _cancellation.Token;
    private readonly TodoController _controller;
    private readonly TodoDto _todo = new(Guid.NewGuid(), "標題", "說明", TodoStatus.InReview,
        new DateTimeOffset(2026, 12, 10, 17, 0, 0, TimeSpan.Zero), null);

    public TodoControllerTests()
    {
        _controller = new TodoController(_service)
        {
            TempData = new TempDataDictionary(new DefaultHttpContext(), Substitute.For<ITempDataProvider>())
        };
    }

    public void Dispose()
    {
        _controller.Dispose();
        _cancellation.Dispose();
    }

    [Fact]
    public async Task GetPagesMapServiceDataToPageModelsAsync()
    {
        _service.GetAllAsync(Token).Returns(new[] { _todo });
        _service.GetByIdAsync(_todo.Id, Token).Returns(_todo);

        var list = ViewModel<TodoListViewModel>(await _controller.IndexAsync(Token));
        Assert.Equal(new TodoListItem(_todo.Id, "標題", "確認中", "2026-12-11 01:00:00"), Assert.Single(list.Items));
        Assert.Equal(new TodoDetailsViewModel(_todo.Id, "標題", "說明", "確認中", "2026-12-11 01:00:00", null),
            ViewModel<TodoDetailsViewModel>(await _controller.DetailsAsync(_todo.Id, Token)));
        Assert.Equal(TodoStatus.NotStarted, ViewModel<TodoCreateViewModel>(_controller.Create()).Status);
        var edit = ViewModel<TodoEditViewModel>(await _controller.EditAsync(_todo.Id, Token));
        Assert.Equal((_todo.Title, _todo.Description, _todo.Status), (edit.Title, edit.Description, edit.Status));
        Assert.Equal(new TodoDeleteViewModel(_todo.Id, "標題", "確認中"),
            ViewModel<TodoDeleteViewModel>(await _controller.DeleteAsync(_todo.Id, Token)));
        await _service.DidNotReceiveWithAnyArgs().DeleteAsync(default);
    }

    [Fact]
    public async Task SuccessfulPostsMapEditableFieldsAndRedirectWithFeedbackAsync()
    {
        var create = new TodoCreateViewModel { Title = "新增標題", Description = "說明", Status = TodoStatus.InProgress };
        AssertRedirect(await _controller.CreateAsync(create, Token), "已新增待辦事項。");
        await _service.Received(1).CreateAsync(new("新增標題", "說明", TodoStatus.InProgress), Token);

        var edit = new TodoEditViewModel { Title = "新標題", Status = TodoStatus.Completed };
        var update = new UpdateTodoDto("新標題", null, TodoStatus.Completed);
        _service.UpdateAsync(_todo.Id, update, Token).Returns(true);
        AssertRedirect(await _controller.EditAsync(_todo.Id, edit, Token), "已儲存待辦事項。");
        await _service.Received(1).UpdateAsync(_todo.Id, update, Token);

        _service.DeleteAsync(_todo.Id, Token).Returns(true);
        AssertRedirect(await _controller.DeleteConfirmedAsync(_todo.Id, Token), "已刪除待辦事項。");
        await _service.Received(1).DeleteAsync(_todo.Id, Token);
    }

    [Fact]
    public async Task MissingTargetsReturnNotFoundForGetAndPostAsync()
    {
        var id = _todo.Id;
        Assert.IsType<NotFoundResult>(await _controller.DetailsAsync(id, Token));
        Assert.IsType<NotFoundResult>(await _controller.EditAsync(id, Token));
        Assert.IsType<NotFoundResult>(await _controller.DeleteAsync(id, Token));
        Assert.IsType<NotFoundResult>(await _controller.EditAsync(id, new TodoEditViewModel { Title = "標題" }, Token));
        Assert.IsType<NotFoundResult>(await _controller.DeleteConfirmedAsync(id, Token));
        _controller.ModelState.AddModelError("Title", "必填");
        Assert.IsType<NotFoundResult>(await _controller.EditAsync(id, new TodoEditViewModel(), Token));
        Assert.Empty(_controller.TempData);
    }

    [Fact]
    public async Task InvalidModelStateRedisplaysSubmittedFormsWithoutWritingAsync()
    {
        _service.GetByIdAsync(_todo.Id, Token).Returns(_todo);
        _controller.ModelState.AddModelError("Status", "請選擇有效的待辦狀態。");
        var create = new TodoCreateViewModel { Title = "保留標題" };
        var edit = new TodoEditViewModel { Description = "保留說明" };
        Assert.Same(create, ViewModel<TodoCreateViewModel>(await _controller.CreateAsync(create, Token)));
        Assert.Same(edit, ViewModel<TodoEditViewModel>(await _controller.EditAsync(_todo.Id, edit, Token)));
        await _service.DidNotReceiveWithAnyArgs().CreateAsync(null!);
        await _service.DidNotReceiveWithAnyArgs().UpdateAsync(default, null!);
        Assert.Empty(_controller.TempData);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ServiceValidationRedisplaysInputWithFieldErrorAsync(bool create)
    {
        const string message = "說明過長。";
        var error = new ValidationException(new ValidationResult(message, ["Description"]), null, null);
        if (create)
        {
            var model = new TodoCreateViewModel { Title = "保留標題" };
            _service.CreateAsync(Arg.Any<CreateTodoDto>(), Token).Returns(Task.FromException<TodoDto>(error));
            Assert.Same(model, ViewModel<TodoCreateViewModel>(await _controller.CreateAsync(model, Token)));
        }
        else
        {
            var model = new TodoEditViewModel { Title = "保留標題" };
            _service.UpdateAsync(_todo.Id, Arg.Any<UpdateTodoDto>(), Token).Returns(Task.FromException<bool>(error));
            Assert.Same(model, ViewModel<TodoEditViewModel>(await _controller.EditAsync(_todo.Id, model, Token)));
        }

        Assert.Equal(message, Assert.Single(_controller.ModelState["Description"]!.Errors).ErrorMessage);
        Assert.Empty(_controller.TempData);
    }

    [Fact]
    public async Task RejectedDeleteRedisplaysConfirmationWithErrorAsync()
    {
        _service.DeleteAsync(_todo.Id, Token).Returns(Task.FromException<bool>(new ValidationException("無法刪除。")));
        _service.GetByIdAsync(_todo.Id, Token).Returns(_todo);
        var model = ViewModel<TodoDeleteViewModel>(await _controller.DeleteConfirmedAsync(_todo.Id, Token));
        Assert.Equal(_todo.Id, model.Id);
        Assert.Equal("無法刪除。", Assert.Single(_controller.ModelState[string.Empty]!.Errors).ErrorMessage);
        Assert.Empty(_controller.TempData);
    }

    private static T ViewModel<T>(IActionResult result) =>
        Assert.IsType<T>(Assert.IsType<ViewResult>(result).Model);

    private void AssertRedirect(IActionResult result, string message)
    {
        Assert.Equal("Index", Assert.IsType<RedirectToActionResult>(result).ActionName);
        Assert.Equal(message, _controller.TempData["SuccessMessage"]);
    }
}
