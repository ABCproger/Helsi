using System.Collections.Concurrent;
using MongoDB.Driver;
using Microsoft.Extensions.Configuration;

namespace Helsi.Infrastructure.PersistanceLayer;

public sealed class MongoContext : IMongoContext
{
    private readonly IMongoDatabase _database;
    private readonly ConcurrentQueue<Func<IClientSessionHandle,Task>> _commands = new();
    private readonly MongoClient _mongoClient;

    public MongoContext(IConfiguration configuration)
    {
        _mongoClient = new MongoClient(
            configuration.GetSection("MongoSettings:Connection").Value
        );

        _database = _mongoClient.GetDatabase(
            configuration.GetSection("MongoSettings:DatabaseName").Value
        );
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
