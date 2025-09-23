using Helsi.Domain.TaskLists;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;

namespace Helsi.Infrastructure.Serializers;

public class TaskListNameSerializer : SerializerBase<TaskListName>
{
    public override TaskListName Deserialize(BsonDeserializationContext context, BsonDeserializationArgs args)
    {
        var stringValue = context.Reader.ReadString();
        return TaskListName.Create(stringValue);
    }

    public override void Serialize(BsonSerializationContext context, BsonSerializationArgs args, TaskListName value)
    {
        context.Writer.WriteString(value.Value);
    }
}