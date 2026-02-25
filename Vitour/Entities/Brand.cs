using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace Vitour.Entities
{
    public class Brand
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string BrandId { get; set; }
        public string BrandName { get; set; }
        public string BrandImageUrl { get; set; }
        public bool BrandStatus { get; set; }
    }
}
