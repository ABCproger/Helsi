using Helsi.Domain.Abstractions;
using Helsi.Domain.Exceptions;
using Helsi.Shared;

namespace Helsi.Domain.TaskLists;

public sealed record TaskListId
{
    public Guid Value { get; }

    private TaskListId(Guid value)
    {
        Value = value;
    }

    public static Result<TaskListId> Create(Guid value)
    {
        if (value == Guid.Empty)
        {
            return Result.Failure<TaskListId>(
                Error.Validation("TaskListId.Empty", "TaskListId cannot be empty."));
        }

        return Result.Success(new TaskListId(value));
    }

    public static TaskListId New() => new(Guid.NewGuid());

    public override string ToString() => Value.ToString();
}