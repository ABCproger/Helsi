using Helsi.Application.Abstractions;
using Helsi.Domain.TaskLists;
using Helsi.Domain.ValueObjects;
using Helsi.Infrastructure.PersistanceLayer;
using Helsi.Infrastructure.PersistanceLayer.Repositories;
using Helsi.Infrastructure.Serializers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;

namespace Helsi.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration cfg)
    {
        BsonSerializer.RegisterSerializer(typeof(UserId), new UserIdSerializer());
        BsonSerializer.RegisterSerializer(typeof(TaskListId), new TaskListIdSerializer());
        BsonSerializer.RegisterSerializer(typeof(TaskListName), new TaskListNameSerializer());
        BsonSerializer.RegisterSerializer(typeof(SharedUserCollection), new SharedUserCollectionSerializer());
        BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
        
        BsonClassMap.RegisterClassMap<TaskList>(cm =>
        {
            cm.AutoMap();
            cm.MapIdProperty(t => t.Id);
            cm.MapField(t => t.SharedUsers)
                .SetSerializer(new EnumerableInterfaceImplementerSerializer<SharedUserCollection, UserId>(new UserIdSerializer()));
        });
        
        services.AddScoped<IMongoContext, MongoContext>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ITaskListRepository, TaskListRepository>();

        return services;
    }
}