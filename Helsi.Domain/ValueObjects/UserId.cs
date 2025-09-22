using Helsi.Domain.Exceptions;

namespace Helsi.Domain.ValueObjects;


public sealed record UserId
{
    public Guid Value { get; }

    private UserId(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new DomainException("UserId cannot be empty.");
        }

        Value = value;
    }

    public static UserId Create(Guid value) => new(value);

    public override string ToString() => Value.ToString();
}