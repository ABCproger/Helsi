using System.Collections;
using Helsi.Domain.ValueObjects;
using Helsi.Shared;

namespace Helsi.Domain.TaskLists;

public sealed class SharedUserCollection : IEnumerable<UserId>
{
    private readonly HashSet<UserId> _value;
    public IReadOnlyCollection<UserId> Value => _value;

    public SharedUserCollection()
    {
        _value = new HashSet<UserId>();
    }

    public SharedUserCollection(IEnumerable<UserId> userIds)
    {
        ArgumentNullException.ThrowIfNull(userIds);

        _value = new HashSet<UserId>(userIds);
    }

    public Result Add(UserId userId)
    {
        if (!_value.Add(userId))
        {
            return Result.Failure(Error.Conflict("SharedUserCollection.Add", $"User {userId.Value} is already added."));
        }

        return Result.Success();
    }

    public Result Remove(UserId userId)
    {
        if (!_value.Remove(userId))
        {
            return Result.Failure(Error.NotFound("SharedUserCollection.Remove", $"User {userId.Value} is not found."));
        }
        
        return Result.Success();
    }

    public bool Contains(UserId userId) => _value.Contains(userId);

    public IEnumerator<UserId> GetEnumerator()
    {
        return _value.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}