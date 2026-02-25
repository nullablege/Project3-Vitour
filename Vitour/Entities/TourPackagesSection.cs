using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Vitour.Entities
{
    public class TourPackagesSection
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string TourPackagesSectionId { get; set; }
        public string Subtitle { get; set; }
        public string Title { get; set; }
        public string ViewAllButtonText { get; set; }
        public string ViewAllButtonUrl { get; set; }
        public int MaxTourCountPerTab { get; set; }
        public List<string> TabNames { get; set; }
        public List<string> TourIds { get; set; }
        public bool IsStatus { get; set; }
    }
}
