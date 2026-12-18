using System.ComponentModel.DataAnnotations;
using Logy.CRUDSystem.Application.Interfaces;
using Logy.CRUDSystem.Application.Todos;
using Logy.CRUDSystem.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Logy.CRUDSystem.Web.Controllers;

/// <summary>透過待辦服務顯示頁面並處理表單異動。</summary>
[AutoValidateAntiforgeryToken]
public sealed class TodoController(ICrudService<TodoDto, CreateTodoDto, UpdateTodoDto> service) : Controller
{
    [HttpGet]
    public async Task<IActionResult> IndexAsync(CancellationToken cancellationToken)
    {
        var todos = await service.GetAllAsync(cancellationToken);
        var items = todos.Select(todo => new TodoListItem(todo.Id, todo.Title,
            TodoDisplay.StatusName(todo.Status), TodoDisplay.TaiwanTime(todo.CreatedAt))).ToList();
        return View(new TodoListViewModel(items));
    }

    [HttpGet]
    public async Task<IActionResult> DetailsAsync([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var todo = await service.GetByIdAsync(id, cancellationToken);
        if (todo is null)
        {
            return NotFound();
        }

        return View(new TodoDetailsViewModel(todo.Id, todo.Title, todo.Description,
            TodoDisplay.StatusName(todo.Status), TodoDisplay.TaiwanTime(todo.CreatedAt),
            todo.UpdatedAt is { } updatedAt ? TodoDisplay.TaiwanTime(updatedAt) : null));
    }

    [HttpGet]
    public IActionResult Create() => View(new TodoCreateViewModel());

    [HttpPost]
    public async Task<IActionResult> CreateAsync([FromForm] TodoCreateViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            await service.CreateAsync(new CreateTodoDto(model.Title, model.Description, model.Status), cancellationToken);
        }
        catch (ValidationException error)
        {
            AddValidationError(error);
            return View(model);
        }

        return RedirectWithMessage("已新增待辦事項。");
    }

    [HttpGet]
    public async Task<IActionResult> EditAsync([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var todo = await service.GetByIdAsync(id, cancellationToken);
        if (todo is null)
        {
            return NotFound();
        }

        return View(new TodoEditViewModel { Title = todo.Title, Description = todo.Description, Status = todo.Status });
    }

    [HttpGet]
    public async Task<IActionResult> DeleteAsync([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var todo = await service.GetByIdAsync(id, cancellationToken);
        return todo is null ? NotFound()
            : View(new TodoDeleteViewModel(todo.Id, todo.Title, TodoDisplay.StatusName(todo.Status)));
    }

    [HttpPost]
    public async Task<IActionResult> EditAsync([FromRoute] Guid id, [FromForm] TodoEditViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return await service.GetByIdAsync(id, cancellationToken) is null ? NotFound() : View(model);
        }

        try
        {
            var updated = await service.UpdateAsync(id,
                new UpdateTodoDto(model.Title, model.Description, model.Status), cancellationToken);
            return updated ? RedirectWithMessage("已儲存待辦事項。") : NotFound();
        }
        catch (ValidationException error)
        {
            AddValidationError(error);
            return View(model);
        }
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmedAsync([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        try
        {
            return await service.DeleteAsync(id, cancellationToken)
                ? RedirectWithMessage("已刪除待辦事項。")
                : NotFound();
        }
        catch (ValidationException error)
        {
            ModelState.AddModelError(string.Empty, error.Message);
            return await DeleteAsync(id, cancellationToken);
        }
    }

    private void AddValidationError(ValidationException error)
    {
        foreach (var member in error.ValidationResult.MemberNames.DefaultIfEmpty(string.Empty))
        {
            ModelState.AddModelError(member, error.Message);
        }
    }

    private RedirectToActionResult RedirectWithMessage(string message)
    {
        TempData["SuccessMessage"] = message;
        return RedirectToAction("Index");
    }
}
