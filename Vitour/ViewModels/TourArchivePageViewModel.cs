namespace Vitour.ViewModels
{
    public class TourArchivePageViewModel
    {
        public string DestinationId { get; set; }
        public string Destination { get; set; }
        public string CategoryId { get; set; }
        public string Type { get; set; }
        public string Duration { get; set; }
        public int? Guests { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public List<TourCardViewModel> Tours { get; set; }
        public List<DestinationCardViewModel> Destinations { get; set; }
        public List<CategoryListItemViewModel> Categories { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
        public bool HasPreviousPage { get; set; }
        public bool HasNextPage { get; set; }
    }
}
