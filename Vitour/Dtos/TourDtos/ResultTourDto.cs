namespace Vitour.Dtos.TourDtos
{
    public class ResultTourDto
    {
        public string TourId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string CoverImageUrl { get; set; }
        public string Badge { get; set; }
        public int DayCount { get; set; }
        public int PersonalCount { get; set; }
        public int Capacity { get; set; }
        public decimal Price { get; set; }
        public decimal DiscountedPrice { get; set; }
        public decimal StarCount { get; set; }
        public bool IsFeatured { get; set; }
        public string LocationCountry { get; set; }
        public string LocationCity { get; set; }
        public string CategoryId { get; set; }
        public string DestinationId { get; set; }
        public List<string> ImageUrls { get; set; }
        public bool IsStatus { get; set; }
    }
}
