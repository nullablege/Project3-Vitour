namespace Vitour.Dtos.ActivityDtos
{
    public class UpdateActivityDto
    {
        public string ActivityId { get; set; }
        public string ActivitiesSubject { get; set; }
        public string ActivitiesTitle { get; set; }
        public string ActivitiesSection1 { get; set; }
        public string ActivitiesSection2 { get; set; }
        public string ActivitiesImageUrl { get; set; }
        public bool ActivitiesStatus { get; set; }
    }
}
