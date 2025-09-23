using Helsi.Application.Abstractions;
using Helsi.Application.Common;
using Helsi.Domain.TaskLists;
using Helsi.Domain.ValueObjects;
using MongoDB.Driver;

namespace Helsi.Infrastructure.PersistanceLayer.Repositories;

public class TaskListRepository(IMongoContext context) : ITaskListRepository
{
    private IMongoCollection<TaskList> Collection 
        => context.GetCollection<TaskList>("TaskLists");

    public async Task<TaskList?> GetByIdAsync(TaskListId id, CancellationToken ct)
    {
        var filter = Builders<TaskList>.Filter.Eq(tl => tl.Id, id);
        return await Collection.Find(filter).FirstOrDefaultAsync(ct);
    }

    public async Task<PagedResult<TaskList>> GetForUserAsync(UserId userId, int page, int size, CancellationToken ct)
    {
        if (page < 1) page = 1;
        if (size < 1) size = 20;
        if (size > 100) size = 100;

        var filter = Builders<TaskList>.Filter.Or(
            Builders<TaskList>.Filter.Eq(tl => tl.OwnerId, userId),
            Builders<TaskList>.Filter.AnyEq(tl => tl.SharedUsers.Value, userId)
        );

        var total = await Collection.CountDocumentsAsync(filter, cancellationToken: ct);
        var items = await Collection.Find(filter)
            .SortByDescending(tl => tl.CreatedAt)
            .Skip((page - 1) * size)
            .Limit(size)
            .ToListAsync(ct);

        return new PagedResult<TaskList>(items, (int)total, page, size);
    }

    public Task AddAsync(TaskList entity, CancellationToken ct)
    {
        context.AddCommand(session =>
            Collection.InsertOneAsync(session, entity, cancellationToken: ct)
        );
        return Task.CompletedTask;
    }

    public Task UpdateAsync(TaskList entity, CancellationToken ct)
    {
        var filter = Builders<TaskList>.Filter.Eq(tl => tl.Id, entity.Id);

        context.AddCommand(session => 
            Collection.ReplaceOneAsync(session, filter, entity, new ReplaceOptions { IsUpsert = false }, ct)
        );

        return Task.CompletedTask;
    }

    public Task RemoveAsync(TaskList entity, CancellationToken ct)
    {
        var filter = Builders<TaskList>.Filter.Eq(tl => tl.Id, entity.Id);
        context.AddCommand(session => Collection.ReplaceOneAsync(session, filter, entity, new ReplaceOptions { IsUpsert = false }, ct));
        return Task.CompletedTask;
    }
}
