namespace Vitour.Dtos.OfferPackageDtos
{
    public class GetOfferPackageByIdDto
    {
        public string OfferPackageId { get; set; }
        public string Subtitle { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int DiscountPercent { get; set; }
        public string CtaButtonText { get; set; }
        public string CtaButtonUrl { get; set; }
        public long CountdownSeconds { get; set; }
        public string FeatureImageUrl { get; set; }
        public List<string> TourIds { get; set; }
        public bool IsStatus { get; set; }
    }
}
