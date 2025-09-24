using Helsi.Application.Abstractions;
using Helsi.Domain.Abstractions;
using Helsi.Domain.TaskLists;
using Helsi.Domain.ValueObjects;
using Helsi.Shared;

namespace Helsi.Application.Services;

public class TaskListService(ITaskListRepository taskListRepo, IUnitOfWork unitOfWork) : ITaskListService
{
    public async Task<Result<Guid>> CreateAsync(Guid userId, string taskListName, CancellationToken ct)
    {
        var listResult = TaskList.Create(taskListName, userId);
        if (listResult.IsFailure)
        {
            return Result.Failure<Guid>(listResult.Error);
        }

        await taskListRepo.AddAsync(listResult.Value, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return Result.Success(listResult.Value.Id.Value);
    }

    public async Task<Result<PagedResult<TaskList>>> GetPagedAsync(Guid userId, int page, int size, CancellationToken ct)
    {
        var ownerResult = UserId.Create(userId);
        if (ownerResult.IsFailure)
        {
            return Result.Failure<PagedResult<TaskList>>(ownerResult.Error);
        }
        
        var paged = await taskListRepo.GetForUserAsync(ownerResult.Value, page, size, ct);
        return Result.Success(paged);
    }
        
    
    public async Task<Result<TaskList?>> GetByIdAsync(Guid userId, Guid listId, CancellationToken ct)
    {
        var taskListResult = TaskListId.Create(listId);
        if (taskListResult.IsFailure)
        {
            return Result.Failure<TaskList?>(taskListResult.Error);
        }
        
        var list = await taskListRepo.GetByIdAsync(taskListResult.Value, ct);
        
        var userResult = UserId.Create(userId);
        if (userResult.IsFailure)
        {
            return Result.Failure<TaskList?>(userResult.Error);
        }
        if (!list.CanRead(userResult.Value))
        {
            return Result.Failure<TaskList?>(Error.AccessDenied("TaskList.AccessDenied", "User can't read task list"));
        }
        return list;
    }
    
    public async Task<Result> DeleteAsync(Guid userId, Guid listId, CancellationToken ct)
    {
        var taskListResult = TaskListId.Create(listId);
        if (taskListResult.IsFailure)
        {
            return Result.Failure(taskListResult.Error);
        }
        var list = await taskListRepo.GetByIdAsync(taskListResult.Value, ct);

        var userResult = UserId.Create(userId);
        if (userResult.IsFailure)
        {
            return Result.Failure(userResult.Error);
        }

        if (!list.CanDelete(userResult.Value))
        {
            return Result.Failure(Error.AccessDenied("TaskList.AccessDenied", "User can't delete task list"));
        }
        
        await taskListRepo.RemoveAsync(list, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return Result.Success();
    }
}