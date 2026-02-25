using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace Vitour.Entities
{
    public class Destination
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string DestinationId { get; set; }
        public string DestinationName { get; set; }
        public int DestinationTourCount { get; set; }
        public string DestinationTourImageUrl { get; set; }
        public bool DestinationStatus { get; set; }
    }
}
