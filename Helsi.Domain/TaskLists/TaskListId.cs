using Helsi.Domain.Abstractions;
using Helsi.Domain.Exceptions;
using Helsi.Shared;

namespace Helsi.Domain.TaskLists;

public sealed record TaskListId
{
    public Guid Value { get; }

    private TaskListId(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new DomainException("TaskListId cannot be empty.");
        }
        Value = value;
    }

    public static TaskListId Create(Guid value) => new(value);

    public static TaskListId New() => new(Guid.NewGuid());

    public override string ToString() => Value.ToString();
}