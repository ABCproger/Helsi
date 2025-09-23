using Helsi.Application.Abstractions;
using Helsi.Infrastructure.PersistanceLayer;
using Helsi.Infrastructure.PersistanceLayer.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Helsi.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration cfg)
    {
        services.AddScoped<IMongoContext, MongoContext>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ITaskListRepository, TaskListRepository>();

        return services;
    }
}