using Helsi.Application.Abstractions;
using Helsi.Infrastructure.PersistanceLayer;
using Helsi.Infrastructure.PersistanceLayer.Repositories;
using Helsi.Infrastructure.Settings;
using Helsi.Infrastructure.Сonfiguration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Helsi.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static void AddInfrastructure(this IServiceCollection services, IConfiguration cfg)
    {
        MongoBsonConfigurator.Configure();
        services.Configure<MongoSettings>(cfg.GetSection("MongoSettings"));
        services.AddScoped<IMongoContext, MongoContext>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ITaskListRepository, TaskListRepository>();
    }
}