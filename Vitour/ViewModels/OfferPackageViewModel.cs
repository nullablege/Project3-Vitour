namespace Vitour.ViewModels
{
    public class OfferPackageViewModel
    {
        public string Subtitle { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int DiscountPercent { get; set; }
        public string CtaButtonText { get; set; } = string.Empty;
        public string CtaButtonUrl { get; set; } = "#";
        public long CountdownSeconds { get; set; }
        public string FeatureImageUrl { get; set; } = string.Empty;
        public List<TourCardViewModel> Tours { get; set; } = new();
    }
}
