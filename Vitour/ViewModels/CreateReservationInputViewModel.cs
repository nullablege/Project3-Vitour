namespace Vitour.ViewModels
{
    public class CreateReservationInputViewModel
    {
        public string TourId { get; set; }
        public string NameSurname { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime ReservationDate { get; set; }
        public string ReservationTime { get; set; }
        public int ChildCount { get; set; }
        public int YouthCount { get; set; }
        public int AdultCount { get; set; }
    }
}
