using Helsi.Domain.TaskLists;
using Helsi.Domain.ValueObjects;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;

namespace Helsi.Infrastructure.Serializers;

public class SharedUserCollectionSerializer : SerializerBase<SharedUserCollection>
{
    public override SharedUserCollection Deserialize(BsonDeserializationContext context, BsonDeserializationArgs args)
    {
        var userIds = new List<UserId>();

        if (context.Reader.GetCurrentBsonType() == BsonType.Null)
        {
            context.Reader.ReadNull();
            return new SharedUserCollection();
        }

        context.Reader.ReadStartArray();
        while (context.Reader.ReadBsonType() != BsonType.EndOfDocument)
        {
            var guid = context.Reader.ReadBinaryData().ToGuid();
            var result = UserId.Create(guid);
            if (result.IsFailure)
            {
                throw new BsonSerializationException($"Failed to deserialize TaskListId from GUID '{guid}': {result.Error}");
            }
            userIds.Add(result.Value);
        }
        context.Reader.ReadEndArray();

        return new SharedUserCollection(userIds);
    }

    public override void Serialize(BsonSerializationContext context, BsonSerializationArgs args, SharedUserCollection value)
    {
        context.Writer.WriteStartArray();
        foreach (var userId in value.Value)
        {
            context.Writer.WriteBinaryData(new BsonBinaryData(userId.Value, GuidRepresentation.Standard));
        }
        context.Writer.WriteEndArray();
    }
}