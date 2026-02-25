using MongoDB.Bson.Serialization.Attributes;

namespace Vitour.Entities
{
    public class BannerContact
    {
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string BannerContactId { get; set; }
        public string Subtitle { get; set; }
        public string Title { get; set; }
        public string VideoUrl { get; set; }
        public string ContactEmail { get; set; }
        public string ImageUrl { get; set; }
        public string MaskImageUrl { get; set; }
        public bool IsStatus { get; set; }
    }
}
