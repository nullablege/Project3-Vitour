using MongoDB.Bson.Serialization.Attributes;

namespace Vitour.Entities
{
    public class CounterStats
    {
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string CounterStatsId { get; set; }
        public int HappyTraveller { get; set; }
        public decimal TotalPositiveReviews { get; set; }
        public int TourCompleted { get; set; }
        public int AwardsWinning { get; set; }
        public bool IsStatus { get; set; }
    }
}
