using Helsi.Domain.ValueObjects;
using Helsi.Shared;

namespace Helsi.Domain.TaskLists;

public sealed class TaskList
{
    public TaskListId Id { get; private set; }
    public UserId OwnerId { get; private set; }
    public TaskListName Name { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public SharedUserCollection SharedUsers { get; private set; }

    private TaskList(TaskListId id, UserId ownerId, TaskListName name)
    {
        Id = id;
        OwnerId = ownerId;
        Name = name;
        CreatedAt = DateTime.UtcNow;
        SharedUsers = new SharedUserCollection();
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

    public bool CanModify(UserId userId) => OwnerId.Equals(userId) || SharedUsers.Contains(userId);
    
    public bool CanDelete(UserId userId) => OwnerId.Equals(userId);
    
    public Result UpdateName(string newName) => Name.Rename(newName);

    public Result ShareWithUser(UserId userId)
    {
        var shareResult = SharedUsers.Add(userId);
        if (shareResult.IsFailure)
        {
            return Result.Failure(shareResult.Error);
        }
        return Result.Success();
    } 
    
    public Result RemoveUserShare(UserId userId)
    {
        var removeResult = SharedUsers.Remove(userId);
        if (removeResult.IsFailure)
        {
            return Result.Failure(removeResult.Error);
        }
        return Result.Success();
    }
}