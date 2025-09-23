using Helsi.Domain.TaskLists;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;

namespace Helsi.Infrastructure.Serializers;

public class TaskListIdSerializer : SerializerBase<TaskListId>
{
    public override TaskListId Deserialize(BsonDeserializationContext context, BsonDeserializationArgs args)
    {
        var guid = context.Reader.ReadBinaryData().ToGuid();
        return TaskListId.Create(guid);
    }

    public override void Serialize(BsonSerializationContext context, BsonSerializationArgs args, TaskListId value)
    {
        context.Writer.WriteBinaryData(new BsonBinaryData(value.Value, GuidRepresentation.Standard));
    }
}