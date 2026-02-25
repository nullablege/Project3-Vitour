namespace Vitour.ViewModels
{
    public class TourCardViewModel
    {
        public string TourId { get; set; } = string.Empty;
        public bool IsFeatured { get; set; }
        public int PhotoCount { get; set; }
        public int VideoCount { get; set; }
        public string? Badge { get; set; }
        public string LocationCountry { get; set; } = string.Empty;
        public string LocationCity { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public decimal StarCount { get; set; }
        public int ReviewCount { get; set; }
        public int DayCount { get; set; }
        public int PersonalCount { get; set; }
        public decimal Price { get; set; }
        public decimal DiscountedPrice { get; set; }
        public string CategoryId { get; set; } = string.Empty;
        public string DestinationId { get; set; } = string.Empty;
        public string CoverImageUrl { get; set; } = string.Empty;
    }
}
