namespace Vitour.Dtos.DestinationDtos
{
    public class DeleteDestinationDto
    {
        public string DestinationId { get; set; }
        public string DestinationName { get; set; }
        public int DestinationTourCount { get; set; }
        public string DestinationTourImageUrl { get; set; }
        public bool DestinationStatus { get; set; }
    }
}
