using Helsi.Domain.TaskLists;

namespace Helsi.Application.Abstractions;

public interface ITaskListRepository
{
    Task AddAsync(TaskList entity, CancellationToken ct);
}