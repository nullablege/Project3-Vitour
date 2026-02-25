using MongoDB.Bson.Serialization.Attributes;

namespace Vitour.Entities
{
    public class SocialMedia
    {
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string SocialMediaId { get; set; }
        public string SocialMediaName { get; set; }
        public string SocialMediaIcon { get; set; }
        public string SocialMediaUrl { get; set; }

    }
}
