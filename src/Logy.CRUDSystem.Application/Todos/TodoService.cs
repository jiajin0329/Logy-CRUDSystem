using Logy.CRUDSystem.Application.Common;
using Logy.CRUDSystem.Application.Interfaces;
using Logy.CRUDSystem.Domain.Entities;

namespace Logy.CRUDSystem.Application.Todos;

/// <summary>套用待辦領域規則並手動映射待辦 DTO。</summary>
public sealed class TodoService(IRepository<TodoItem> repository, IUnitOfWork unitOfWork, TimeProvider timeProvider)
    : CrudService<TodoItem, TodoDto, CreateTodoDto, UpdateTodoDto>(repository, unitOfWork, timeProvider)
{
    protected override TodoDto MapToDto(TodoItem entity) =>
        new(entity.Id, entity.Title, entity.Description, entity.Status, entity.CreatedAt, entity.UpdatedAt);

    protected override TodoItem MapToEntity(CreateTodoDto dto) =>
        new() { Title = dto.Title, Description = dto.Description, Status = dto.Status };

    protected override void ApplyUpdate(TodoItem entity, UpdateTodoDto dto)
    {
        entity.Title = dto.Title;
        entity.Description = dto.Description;
        entity.Status = dto.Status;
    }

    protected override Task ValidateCreateAsync(CreateTodoDto dto, CancellationToken cancellationToken)
    {
        TodoItem.Validate(dto.Title, dto.Description, dto.Status);
        return Task.CompletedTask;
    }

    protected override Task ValidateUpdateAsync(TodoItem entity, UpdateTodoDto dto, CancellationToken cancellationToken)
    {
        TodoItem.Validate(dto.Title, dto.Description, dto.Status);
        return Task.CompletedTask;
    }
}
