namespace Vitour.ViewModels
{
    public class TourDetailPageViewModel
    {
        public TourSingleViewModel Tour { get; set; }
        public CreateReviewInputViewModel ReviewForm { get; set; }
        public CreateReservationInputViewModel ReservationForm { get; set; }
        public List<TourCardViewModel> RecentTours { get; set; }
    }
}
