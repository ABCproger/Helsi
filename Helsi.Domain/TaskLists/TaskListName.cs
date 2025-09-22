using Helsi.Domain.Exceptions;

namespace Helsi.Domain.TaskLists;

public sealed record TaskListName
{
    public string Value { get; private set; }

    private TaskListName(string value) => Value = value;
    
    public static TaskListName Create(string value)
    {
        Validate(value);
        return new TaskListName(value);
    }

    public void Rename(string value)
    {
        Validate(value);
        Value = value;
    }
    
    private static void Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > 255)
        {
            throw new DomainException("Task list name must be 1..255 characters.");
        }
           
    }

    public override string ToString() => Value;
}
