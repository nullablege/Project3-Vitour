namespace Vitour.Settings
{
    public class DatabaseSettings:IDatabaseSettings
    {

        public string ConnectionString { get; set; }
        public string DatabaseName { get; set; }
        public string TourCollectionName { get; set; }
        public string CategoryCollectionName { get; set; }
        public string ReviewCollectionName { get; set; }
        public string BrandCollectionName { get; set; }
        public string TestimonialCollectionName { get; set; }
        public string DestinationCollectionName { get; set; }
        public string ActivityCollectionName { get; set; }
        public string AdventureCollectionName { get; set; }
        public string BlogPostCollectionName { get; set; }
        public string SocialMediaCollectionName { get; set; }
        public string HeroSliderCollectionName { get; set; }
        public string CounterStatsCollectionName { get; set; }
        public string BannerContactCollectionName { get; set; }
        public string OfferPackageCollectionName { get; set; }
        public string SearchFormCollectionName { get; set; }
        public string AboutUsCollectionName { get; set; }
        public string TourPackagesSectionCollectionName { get; set; }
        public string ReservationCollectionName { get; set; }
    }
}
