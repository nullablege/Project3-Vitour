using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace Vitour.Entities
{
    public class Adventure
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string AdventureElementId { get; set; }
        public string AdventureElementLocation { get; set; }
        public int AdventureElementTourCount { get; set; }
        public int AdventureElementPrice { get; set; }
        public string ImageUrl { get; set; }
        public string AdventureElementUrl { get; set; }
        public string AdventureElementType { get; set; }
        public string TourId { get; set; }
        public bool AdventureElementStatus { get; set; }
    }
}
