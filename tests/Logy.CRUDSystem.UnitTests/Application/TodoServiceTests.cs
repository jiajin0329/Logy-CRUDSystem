using System.ComponentModel.DataAnnotations;
using Logy.CRUDSystem.Application.Interfaces;
using Logy.CRUDSystem.Application.Todos;
using Logy.CRUDSystem.Domain.Entities;
using Logy.CRUDSystem.Domain.Enums;
using NSubstitute;
using Xunit;

namespace Logy.CRUDSystem.UnitTests.Application;

public sealed class TodoServiceTests : IDisposable
{
    private static readonly DateTimeOffset Now = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);
    private readonly IRepository<TodoItem> _repository = Substitute.For<IRepository<TodoItem>>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly CancellationTokenSource _cancellation = new();
    private CancellationToken Token => _cancellation.Token;
    private readonly TodoService _service;

    public TodoServiceTests()
    {
        _service = new TodoService(_repository, _unitOfWork, new FixedTimeProvider());
    }

    public void Dispose() => _cancellation.Dispose();

    [Fact]
    public async Task ReadsMapAllFieldsInDescendingCreationOrderWithoutSavingAsync()
    {
        var older = new TodoItem { Title = "先建立", CreatedAt = Now.AddDays(-1) };
        var newer = new TodoItem { Title = "後建立", CreatedAt = Now, UpdatedAt = Now.AddHours(1),
            Status = TodoStatus.InReview, Description = "說明" };
        _repository.GetAllAsync(Token).Returns(new[] { older, newer });
        _repository.GetByIdAsync(newer.Id, Token).Returns(newer);
        var expected = new TodoDto(newer.Id, newer.Title, newer.Description, newer.Status, Now, newer.UpdatedAt);

        var list = await _service.GetAllAsync(Token);
        Assert.Equal(new[] { newer.Id, older.Id }, list.Select(item => item.Id));
        Assert.Equal(expected, list[0]);
        Assert.Equal(expected, await _service.GetByIdAsync(newer.Id, Token));
        await _unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync();
    }

    [Fact]
    public async Task MissingTargetsAndEmptyListDoNotWriteAsync()
    {
        var id = Guid.NewGuid();
        _repository.GetAllAsync(Token).Returns(Array.Empty<TodoItem>());
        Assert.Empty(await _service.GetAllAsync(Token));
        Assert.Null(await _service.GetByIdAsync(id, Token));
        Assert.False(await _service.UpdateAsync(id, new("", null, (TodoStatus)99), Token));
        Assert.False(await _service.DeleteAsync(id, Token));
        _repository.DidNotReceiveWithAnyArgs().Update(null!);
        _repository.DidNotReceiveWithAnyArgs().Delete(null!);
        await _unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync();
    }

    [Fact]
    public async Task CreateWithTitleOnlyAddsThenCommitsOnceAsync()
    {
        var dto = await _service.CreateAsync(new("新增"), Token);

        Assert.NotEqual(Guid.Empty, dto.Id);
        Assert.Equal(new TodoDto(dto.Id, "新增", null, TodoStatus.NotStarted, Now, null), dto);
        Assert.Equal(TimeSpan.Zero, dto.CreatedAt.Offset);
        Received.InOrder(() =>
        {
            _ = _repository.AddAsync(Arg.Is<TodoItem>(item => item.Id == dto.Id), Token);
            _ = _unitOfWork.SaveChangesAsync(Token);
        });
        await _unitOfWork.Received(1).SaveChangesAsync(Token);
    }

    public static IEnumerable<object[]> StatusTransitions()
    {
        foreach (var from in Enum.GetValues<TodoStatus>())
        {
            foreach (var to in Enum.GetValues<TodoStatus>())
            {
                yield return [from, to];
            }
        }
    }

    [Theory]
    [MemberData(nameof(StatusTransitions))]
    public async Task UpdateSupportsEveryTransitionAndPreservesSystemFieldsAsync(TodoStatus from, TodoStatus to)
    {
        var item = new TodoItem { Title = "原標題", Status = from, CreatedAt = Now.AddDays(-1) };
        var id = item.Id;
        _repository.GetByIdAsync(id, Token).Returns(item);

        Assert.True(await _service.UpdateAsync(id, new("新標題", "新說明", to), Token));
        Assert.Equal((id, Now.AddDays(-1), "新標題", "新說明", to),
            (item.Id, item.CreatedAt, item.Title, item.Description, item.Status));
        Assert.Equal(Now, item.UpdatedAt);
        Assert.Equal(TimeSpan.Zero, item.UpdatedAt!.Value.Offset);
        Received.InOrder(() =>
        {
            _ = _repository.GetByIdAsync(id, Token);
            _repository.Update(item);
            _ = _unitOfWork.SaveChangesAsync(Token);
        });
        await _unitOfWork.Received(1).SaveChangesAsync(Token);
    }

    [Theory]
    [InlineData(1, -1)]
    [InlineData(200, 2000)]
    [InlineData(1, 0)]
    public async Task AcceptsBoundaryValuesForCreateAndUpdateAsync(int titleLength, int descriptionLength)
    {
        var title = new string('字', titleLength);
        var description = descriptionLength < 0 ? null : new string('字', descriptionLength);
        var created = await _service.CreateAsync(new(title, description, TodoStatus.Completed), Token);
        var item = new TodoItem { Title = "原標題" };
        _repository.GetByIdAsync(item.Id, Token).Returns(item);
        Assert.True(await _service.UpdateAsync(item.Id, new(title, description, TodoStatus.Completed), Token));
        Assert.Equal((title, description, TodoStatus.Completed), (created.Title, created.Description, created.Status));
        Assert.Equal((title, description, TodoStatus.Completed), (item.Title, item.Description, item.Status));
    }

    public static IEnumerable<object?[]> InvalidInputs() =>
    [
        [null, null, TodoStatus.NotStarted, "Title"],
        ["", null, TodoStatus.NotStarted, "Title"],
        [" \t", null, TodoStatus.NotStarted, "Title"],
        [new string('字', 201), null, TodoStatus.NotStarted, "Title"],
        ["新標題", new string('字', 2001), TodoStatus.NotStarted, "Description"],
        ["新標題", "新說明", (TodoStatus)(-1), "Status"]
    ];

    [Theory]
    [MemberData(nameof(InvalidInputs))]
    public async Task InvalidInputReportsFieldAndLeavesEntityUntouchedAsync(
        string? title, string? description, TodoStatus status, string field)
    {
        var item = new TodoItem { Title = "原標題" };
        _repository.GetByIdAsync(item.Id, Token).Returns(item);
        var createError = await Assert.ThrowsAsync<ValidationException>(() =>
            _service.CreateAsync(new(title!, description, status), Token));
        var updateError = await Assert.ThrowsAsync<ValidationException>(() =>
            _service.UpdateAsync(item.Id, new(title!, description, status), Token));

        Assert.Contains(field, createError.ValidationResult.MemberNames);
        Assert.Contains(field, updateError.ValidationResult.MemberNames);
        Assert.Equal("原標題", item.Title);
        Assert.Null(item.Description);
        Assert.Equal(TodoStatus.NotStarted, item.Status);
        Assert.Null(item.UpdatedAt);
        await _repository.DidNotReceiveWithAnyArgs().AddAsync(null!);
        _repository.DidNotReceiveWithAnyArgs().Update(null!);
        await _unitOfWork.DidNotReceiveWithAnyArgs().SaveChangesAsync();
    }

    [Fact]
    public async Task DeleteRegistersRemovalThenCommitsOnceAsync()
    {
        var item = new TodoItem { Title = "移除" };
        _repository.GetByIdAsync(item.Id, Token).Returns(item);
        Assert.True(await _service.DeleteAsync(item.Id, Token));
        Received.InOrder(() =>
        {
            _ = _repository.GetByIdAsync(item.Id, Token);
            _repository.Delete(item);
            _ = _unitOfWork.SaveChangesAsync(Token);
        });
        await _unitOfWork.Received(1).SaveChangesAsync(Token);
    }

    [Fact]
    public async Task FailedCommitPropagatesAsync()
    {
        _unitOfWork.SaveChangesAsync(Token).Returns(Task.FromException<int>(new InvalidOperationException()));
        await Assert.ThrowsAsync<InvalidOperationException>(() => _service.CreateAsync(new("新增"), Token));
    }

    private sealed class FixedTimeProvider : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => Now;
    }
}
