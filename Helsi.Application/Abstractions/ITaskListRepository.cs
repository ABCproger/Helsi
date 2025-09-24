using Helsi.Domain.TaskLists;
using Helsi.Domain.ValueObjects;
using Helsi.Shared;

namespace Helsi.Application.Abstractions;

public interface ITaskListRepository
{
    Task AddAsync(TaskList entity, CancellationToken ct);
    Task<PagedResult<TaskList>> GetForUserAsync(UserId userId, int page, int size, CancellationToken ct);
    Task<TaskList> GetByIdAsync(TaskListId id, CancellationToken ct);
    Task UpdateAsync(TaskList entity, CancellationToken ct);
    Task RemoveAsync(TaskList entity, CancellationToken ct);
}