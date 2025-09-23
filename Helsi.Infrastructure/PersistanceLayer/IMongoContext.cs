using MongoDB.Driver;

namespace Helsi.Infrastructure.PersistanceLayer;

public interface IMongoContext
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    void AddCommand(Func<IClientSessionHandle,Task> func);
    IMongoCollection<T> GetCollection<T>(string name);
}
