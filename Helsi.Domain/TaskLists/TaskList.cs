using Helsi.Domain.Abstractions;
using Helsi.Domain.ValueObjects;
using Helsi.Shared;

namespace Helsi.Domain.TaskLists;

public sealed class TaskList
{
    public TaskListId Id { get; private set; }
    public UserId OwnerId { get; private set; }
    public TaskListName Name { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public HashSet<UserId> SharedUsers { get; private set; }

    private TaskList() { }

    private TaskList(TaskListId id, UserId ownerId, TaskListName name)
    {
        Id = id;
        OwnerId = ownerId;
        Name = name;
        CreatedAt = DateTime.UtcNow;
        SharedUsers = new HashSet<UserId>();
    }
    
    public static Result<TaskList> Create(string nameValue, Guid ownerGuid)
    {
        var nameResult = TaskListName.Create(nameValue);
        if (nameResult.IsFailure)
        {
            return Result.Failure<TaskList>(nameResult.Error);
        }
           

        var ownerResult = UserId.Create(ownerGuid);
        if (ownerResult.IsFailure)
        {
            return Result.Failure<TaskList>(ownerResult.Error);
        }

        var taskList = new TaskList(TaskListId.New(), ownerResult.Value, nameResult.Value);
        return Result.Success(taskList);
    }

    public bool CanRead(UserId userId)
    {
        if (OwnerId.Equals(userId))
        {
            return true;
        }
        return SharedUsers.Contains(userId);
    }

    public bool CanDelete(UserId userId) => OwnerId.Equals(userId);
    
    public Result UpdateName(string newName)
    {
        return Name.Rename(newName);
    }

    public Result ShareWithUser(UserId userId)
    {
        if (!SharedUsers.Add(userId))
        {
            return Result.Failure(Error.Conflict(
                "TaskList.SharedUsers.Duplicate",
                $"User {userId.Value} is already shared."));
        }
        return Result.Success();
    } 
    
    public Result RemoveUserShare(UserId userId)
    {
        if (userId == OwnerId)
        {
            return Result.Failure(Error.Conflict("TaskList.RemoveOwner", "Cannot remove the owner from the task list."));
        }
        var isRemoved = SharedUsers.Remove(userId);
        if (!isRemoved)
        {
            return Result.Failure(Error.NotFound("TaskList.SharedUser", $"User {userId} not found in shared users."));
        }
        return Result.Success();
    }
}