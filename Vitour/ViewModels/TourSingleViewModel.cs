namespace Vitour.ViewModels
{
    public class TourSingleViewModel
    {
        public string TourId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Badge { get; set; }
        public bool IsFeatured { get; set; }

        public string LocationCountry { get; set; }
        public string LocationCity { get; set; }
        public string LocationAddress { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public int DayCount { get; set; }
        public int Capacity { get; set; }

        public decimal Price { get; set; }
        public decimal DiscountedPrice { get; set; }

        public string CoverImageUrl { get; set; }
        public List<string> ImageUrls { get; set; }

        public string AdvanceFacilitiesDescription { get; set; }
        public List<string> WhatToExpect { get; set; }
        public List<string> Included { get; set; }
        public List<string> Excluded { get; set; }
        public List<string> Amenities { get; set; }

        public string DepartureLocation { get; set; }
        public string DepartureTime { get; set; }
        public string ReturnTime { get; set; }
        public string CategoryId { get; set; }
        public string DestinationId { get; set; }

        public List<TourPlanDayViewModel> TourPlan { get; set; }

        public List<TourPricingViewModel> Pricings { get; set; }

        public decimal StarCount { get; set; }
        public int ReviewCount { get; set; }
        public List<ReviewViewModel> Reviews { get; set; }
    }
}
