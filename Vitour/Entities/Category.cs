using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace Vitour.Entities
{
    public class Category
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string CategoryId {  get; set; }
        public string CategoryName {  get; set; }
        public bool CategoryStatus  {  get; set; }
        
    }
}
