using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Vitour.Entities
{
    public class Reservation
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ReservationId { get; set; }
        public string TourId { get; set; }
        public string TourTitle { get; set; }
        public string NameSurname { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime ReservationDate { get; set; }
        public string ReservationTime { get; set; }
        public int ChildCount { get; set; }
        public int YouthCount { get; set; }
        public int AdultCount { get; set; }
        public int PersonCount { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
