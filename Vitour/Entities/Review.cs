using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using Vitour.Enums;

namespace Vitour.Entities
{
    public class Review
    {
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ReviewId { get; set; }
        public string NameSurname { get; set; }
        public string Detail { get; set; }
        public int Score { get; set; }
        public DateTime ReviewDate { get; set; }
        public int Toxicity { get; set; }
        public string TourId { get; set; }
        [BsonRepresentation(BsonType.String)]
        public ReviewState ReviewState { get; set; }

        
    }
}
