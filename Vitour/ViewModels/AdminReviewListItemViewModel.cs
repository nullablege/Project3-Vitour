using Vitour.Enums;

namespace Vitour.ViewModels
{
    public class AdminReviewListItemViewModel
    {
        public string ReviewId { get; set; }
        public string TourId { get; set; }
        public string TourTitle { get; set; }
        public string NameSurname { get; set; }
        public int Score { get; set; }
        public ReviewState ReviewState { get; set; }
        public string Detail { get; set; }
    }
}
