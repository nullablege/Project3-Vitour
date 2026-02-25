using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Vitour.Entities
{
    public class SearchForm
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string SearchFormId { get; set; }
        public string DestinationLabel { get; set; }
        public string DestinationDefaultValue { get; set; }
        public List<string> DestinationOptions { get; set; }
        public string TypeLabel { get; set; }
        public string TypeDefaultValue { get; set; }
        public List<string> TypeOptions { get; set; }
        public string DurationLabel { get; set; }
        public string DurationDefaultValue { get; set; }
        public List<string> DurationOptions { get; set; }
        public string GuestsLabel { get; set; }
        public int GuestsDefaultValue { get; set; }
        public string SearchButtonText { get; set; }
        public string PriceFilterLabel { get; set; }
        public string LanguageLabel { get; set; }
        public string LanguageDefaultValue { get; set; }
        public List<string> LanguageOptions { get; set; }
        public string MonthLabel { get; set; }
        public string MonthDefaultValue { get; set; }
        public List<string> MonthOptions { get; set; }
        public string StayDurationLabel { get; set; }
        public string StayDurationDefaultValue { get; set; }
        public List<string> StayDurationOptions { get; set; }
        public List<string> FacilityOptions { get; set; }
        public bool IsStatus { get; set; }
    }
}
