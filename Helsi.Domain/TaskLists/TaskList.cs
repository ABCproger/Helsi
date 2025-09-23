using Helsi.Domain.Abstractions;
using Helsi.Domain.ValueObjects;
using Helsi.Shared;

namespace Helsi.Domain.TaskLists;

public sealed class TaskList
{
    private readonly HashSet<UserId> _sharedUsers;
    public TaskListId Id { get; private set; }
    public UserId OwnerId { get; private set; }
    public TaskListName Name { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public IReadOnlyCollection<UserId> SharedUsers => _sharedUsers;

    private TaskList() { }

    private TaskList(TaskListId id, UserId ownerId, TaskListName name)
    {
        Id = id;
        OwnerId = ownerId;
        Name = name;
        CreatedAt = DateTime.UtcNow;
        _sharedUsers = new HashSet<UserId>();
    }
    
    public static TaskList Create(TaskListName name, UserId ownerId)
    {
        ArgumentNullException.ThrowIfNull(name, nameof(name));
        ArgumentNullException.ThrowIfNull(ownerId, nameof(ownerId));

        return new TaskList(TaskListId.New(), ownerId, name);
    }

    public bool CanRead(UserId userId)
    {
        if (OwnerId.Equals(userId))
        {
            return true;
        }
        return _sharedUsers.Contains(userId);
    }

    public bool CanDelete(UserId userId) => OwnerId.Equals(userId);
    
    public void UpdateName(string newName)
    {
        Name.Rename(newName);
    }
    
    public bool ShareWithUser(UserId userId) => _sharedUsers.Add(userId);
    
    public Result RemoveUserShare(UserId userId)
    {
        if (userId == OwnerId)
        {
            return Result.Failure(Error.Conflict("TaskList.RemoveOwner", "Cannot remove the owner from the task list."));
        }
        var isRemoved = _sharedUsers.Remove(userId);
        if (isRemoved)
        {
            return Result.Failure(Error.NotFound("TaskList.SharedUser", "User not found in shared users."));
        }
        return Result.Success();
    }
}