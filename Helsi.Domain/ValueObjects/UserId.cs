using Helsi.Domain.Abstractions;
using Helsi.Shared;

namespace Helsi.Domain.ValueObjects;


public sealed record UserId
{
    public Guid Value { get; }

    private UserId(Guid value)
    {
        Value = value;
    }

    public static Result<UserId> Create(Guid value)
    {
        if (value == Guid.Empty)
        {
            return Result.Failure<UserId>(
                Error.Validation("UserId.Empty", "UserId cannot be empty."));
        }

        return Result.Success(new UserId(value));
    }

    public override string ToString() => Value.ToString();
}