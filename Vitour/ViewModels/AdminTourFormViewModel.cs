namespace Vitour.ViewModels
{
    public class AdminTourFormViewModel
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
        public string LocationAddress { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string DepartureLocation { get; set; }
        public string DepartureTime { get; set; }
        public string ReturnTime { get; set; }
        public string CategoryId { get; set; }
        public string DestinationId { get; set; }
        public string AdvanceFacilitiesDescription { get; set; }
        public bool IsStatus { get; set; }
        public string ImageUrlsText { get; set; }
        public string WhatToExpectText { get; set; }
        public string IncludedText { get; set; }
        public string ExcludedText { get; set; }
        public string AmenitiesText { get; set; }
        public string TourPlanText { get; set; }
        public string PricingsText { get; set; }
        public List<AdminSelectOptionViewModel> Categories { get; set; }
        public List<AdminSelectOptionViewModel> Destinations { get; set; }
    }
}
