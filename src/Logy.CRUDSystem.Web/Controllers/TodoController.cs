using Logy.CRUDSystem.Application.Interfaces;
using Logy.CRUDSystem.Application.Todos;
using Logy.CRUDSystem.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Logy.CRUDSystem.Web.Controllers;

/// <summary>透過待辦服務載入列表、詳細資料及操作表單。</summary>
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
}
