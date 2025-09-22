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
    public SharedUserCollection SharedUsers { get; private set;}

    private TaskList() { }

    private TaskList(TaskListId id, UserId ownerId, TaskListName name)
    {
        Id = id;
        OwnerId = ownerId;
        Name = name;
        CreatedAt = DateTime.UtcNow;
        SharedUsers = new SharedUserCollection();
    }
    
    public static TaskList Create(TaskListName name, UserId ownerId)
    {
        ArgumentNullException.ThrowIfNull(name, nameof(name));
        ArgumentNullException.ThrowIfNull(ownerId, nameof(ownerId));

        return new TaskList(TaskListId.New(), ownerId, name);
    }
    
    public void UpdateName(string newName)
    {
        Name.Rename(newName);
    }
    
    public Result ShareWithUser(UserId userId) => SharedUsers.Add(userId);
    
    public Result RemoveUserShare(UserId userId)
    {
        if (userId == OwnerId)
        {
            return Result.Failure(Error.Conflict("TaskList.RemoveOwner", "Cannot remove the owner from the task list."));
        }
        
        return SharedUsers.Remove(userId);
    }
}