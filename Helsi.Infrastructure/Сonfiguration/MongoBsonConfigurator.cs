using Helsi.Domain.TaskLists;
using Helsi.Domain.ValueObjects;
using Helsi.Infrastructure.Serializers;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;

namespace Helsi.Infrastructure.Сonfiguration;

public static  class MongoBsonConfigurator
{
    public static void Configure()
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
    }
}