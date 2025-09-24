using Helsi.Domain.TaskLists;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;

namespace Helsi.Infrastructure.Serializers;

public class TaskListNameSerializer : SerializerBase<TaskListName>
{
    public override TaskListName Deserialize(BsonDeserializationContext context, BsonDeserializationArgs args)
    {
        var stringValue = context.Reader.ReadString();
        var result = TaskListName.Create(stringValue);

        if (result.IsFailure)
        {
            throw new BsonSerializationException($"Failed to deserialize TaskListName from value '{stringValue}': {result.Error}");
        }

        return result.Value;
    }


    public override void Serialize(BsonSerializationContext context, BsonSerializationArgs args, TaskListName value)
    {
        context.Writer.WriteString(value.Value);
    }
}