namespace Vitour.Dtos.TourDtos
{
    public class TourPlanDayDto
    {
        public int DayNumber { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public List<string> Highlights { get; set; }
    }
}
