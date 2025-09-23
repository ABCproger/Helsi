using Helsi.Application.Abstractions;

namespace Helsi.Infrastructure.PersistanceLayer;

public class UnitOfWork(IMongoContext context) : IUnitOfWork
{
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        await context.SaveChangesAsync(cancellationToken);
}