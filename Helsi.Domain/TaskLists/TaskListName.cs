using Helsi.Domain.Abstractions;
using Helsi.Shared;

namespace Helsi.Domain.TaskLists;

public sealed record TaskListName
{
    public string Value { get; private set; }

    private TaskListName(string value) => Value = value;
    
    public static Result<TaskListName> Create(string value)
    {
        var validation = Validate(value);
        if (validation.IsFailure)
        {
            return Result.Failure<TaskListName>(validation.Error);
        }

        return Result.Success(new TaskListName(value));
    }

    public Result Rename(string value)
    {
        var validation = Validate(value);
        if (validation.IsFailure)
        {
            return validation;
        }

        Value = value;
        return Result.Success();
    }
    
    private static Result Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > 255)
        {
            return Result.Failure(Error.Validation(
                "TaskListName.InvalidLength",
                "Task list name must be 1..255 characters."
            ));
        }

        return Result.Success();
    }

    public override string ToString() => Value;
}
