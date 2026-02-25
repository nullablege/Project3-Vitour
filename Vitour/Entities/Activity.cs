using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace Vitour.Entities
{
    public class Activity
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ActivityId { get; set; }
        public string ActivitiesSubject { get; set; }
        public string ActivitiesTitle { get; set; }
        public string ActivitiesSection1 { get; set; }
        public string ActivitiesSection2 { get; set; }
        public string ActivitiesImageUrl { get; set; }
        public bool ActivitiesStatus { get; set; }
    }
}
