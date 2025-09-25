using System.Collections.Concurrent;
using Helsi.Infrastructure.Settings;
using MongoDB.Driver;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace Helsi.Infrastructure.PersistanceLayer;

public sealed class MongoContext : IMongoContext
{
    private readonly IMongoDatabase _database;
    private readonly ConcurrentQueue<Func<IClientSessionHandle,Task>> _commands = new();
    private readonly MongoClient _mongoClient;

    public MongoContext(IOptions<MongoSettings> settings)
    {
        _mongoClient = new MongoClient(settings.Value.Connection);
        _database = _mongoClient.GetDatabase(settings.Value.DatabaseName);
    }

    public void AddCommand(Func<IClientSessionHandle, Task> func) => _commands.Enqueue(func);

    public IMongoCollection<T> GetCollection<T>(string name)
        => _database.GetCollection<T>(name);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var commandsToExecute = new List<Func<IClientSessionHandle, Task>>();
        while (_commands.TryDequeue(out var command))
        {
            commandsToExecute.Add(command);
        }

        if (commandsToExecute.Count == 0) return 0;

        using var session = await _mongoClient.StartSessionAsync(cancellationToken: cancellationToken);
        session.StartTransaction();

        try
        {
            foreach (var command in commandsToExecute)
            {
                await command(session);
            }

            await session.CommitTransactionAsync(cancellationToken);
        }
        catch
        {
            if (session.IsInTransaction)
                await session.AbortTransactionAsync(cancellationToken);

            throw;
        }

        return commandsToExecute.Count;
    }
}
