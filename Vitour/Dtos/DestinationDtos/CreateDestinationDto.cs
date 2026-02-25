namespace Vitour.Dtos.DestinationDtos
{
    public class CreateDestinationDto
    {
        public string DestinationName { get; set; }
        public int DestinationTourCount { get; set; }
        public string DestinationTourImageUrl { get; set; }
        public bool DestinationStatus { get; set; }
    }
}
