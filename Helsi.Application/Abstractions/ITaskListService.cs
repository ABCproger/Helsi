using Helsi.Domain.Abstractions;
using Helsi.Domain.TaskLists;
using Helsi.Shared;

namespace Helsi.Application.Abstractions;

public interface ITaskListService
{
    Task<Result<Guid>> CreateAsync(Guid userId, string title, CancellationToken ct);
    Task<Result<PagedResult<TaskList>>> GetPagedAsync(Guid userId, int page, int size, CancellationToken ct);
    Task<Result<TaskList?>> GetByIdAsync(Guid userId, Guid listId, CancellationToken ct);
    
    Task<Result> DeleteAsync(Guid userId, Guid listId, CancellationToken ct);
}