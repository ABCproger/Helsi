using Helsi.Domain.TaskLists;
using Helsi.Shared;

namespace Helsi.Application.Abstractions;

public interface ITaskListService
{
    Task<Result<Guid>> CreateAsync(Guid userId, string name, CancellationToken ct);
    Task<Result<PagedResult<TaskList>>> GetPagedAsync(Guid userId, int page, int size, CancellationToken ct);
    Task<Result<TaskList?>> GetByIdAsync(Guid userId, Guid listId, CancellationToken ct);
    Task<Result> DeleteAsync(Guid userId, Guid listId, CancellationToken ct);
    Task<Result> UpdateAsync(Guid userId, Guid listId, string name, CancellationToken ct);
    Task<Result<SharedUserCollection>> GetUsersAsync(Guid userId, Guid listId, CancellationToken ct);
    Task<Result> AddUserAsync(Guid userId, Guid listId, Guid addUserId, CancellationToken ct);
    Task<Result> RemoveUserAsync(Guid userId, Guid listId, Guid addUserId, CancellationToken ct);
}