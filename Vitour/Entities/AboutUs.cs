using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Vitour.Entities
{
    public class AboutUs
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string AboutUsId { get; set; }
        public List<string> TopImageUrls { get; set; }
        public string ClientText { get; set; }
        public string VideoImageUrl { get; set; }
        public string VideoUrl { get; set; }
        public string VideoMaskImageUrl { get; set; }
        public string VideoEnjoyImageUrl { get; set; }
        public string Subtitle { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string FeatureTitle1 { get; set; }
        public string FeatureDescription1 { get; set; }
        public string FeatureTitle2 { get; set; }
        public string FeatureDescription2 { get; set; }
        public string ButtonText { get; set; }
        public string ButtonUrl { get; set; }
        public string ProfileImageUrl { get; set; }
        public string ProfileNameImageUrl { get; set; }
        public string ProfileRoleText { get; set; }
        public string MapCheckText { get; set; }
        public bool IsStatus { get; set; }
    }
}
