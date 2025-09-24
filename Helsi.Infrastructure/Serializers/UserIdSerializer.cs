using Helsi.Domain.ValueObjects;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;

namespace Helsi.Infrastructure.Serializers;

public class UserIdSerializer : SerializerBase<UserId>
{
    public override UserId Deserialize(BsonDeserializationContext context, BsonDeserializationArgs args)
    {
        var guid = context.Reader.ReadBinaryData().ToGuid();
        var result = UserId.Create(guid);

        if (result.IsFailure)
        {
            throw new BsonSerializationException($"Failed to deserialize UserId from GUID '{guid}': {result.Error}");
        }

        return result.Value;
    }

    public override void Serialize(BsonSerializationContext context, BsonSerializationArgs args, UserId value)
    {
        context.Writer.WriteBinaryData(new BsonBinaryData(value.Value, GuidRepresentation.Standard));
    }
}