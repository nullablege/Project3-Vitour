using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace Vitour.Entities
{
    public class BlogPost
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string BlogId { get; set; }
        public string CategoryId { get; set; }
        public string BlogCategory { get; set; }
        public string BlogUrl { get; set; }
        public string BlogTitle { get; set; }
        public string BlogShortDescription { get; set; }
        public string BlogContent { get; set; }
        public List<string> BlogTags { get; set; }
        public int ReadMinute { get; set; }
        public DateTime BlogDate { get; set; }
        public int BlogCommentCount { get; set; }
        public string BlogImageUrl { get; set; }
        public bool BlogStatus { get; set; }
    }
}
