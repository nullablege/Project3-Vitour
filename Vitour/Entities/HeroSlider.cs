using MongoDB.Bson.Serialization.Attributes;

namespace Vitour.Entities
{
    public class HeroSlider
    {
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string HeroSliderId { get; set; }
        public string BackgroundImageUrl { get; set; }
        public string MaskImageUrl { get; set; }
        public string MaskFlyImageUrl { get; set; }
        public string Subtitle { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public List<string> AnimatedWords { get; set; }
        public List<HeroButton> Buttons { get; set; }
        public bool IsStatus { get; set; }
    }
}
