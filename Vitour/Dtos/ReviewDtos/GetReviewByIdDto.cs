using Vitour.Enums;

namespace Vitour.Dtos.ReviewDtos
{
    public class GetReviewByIdDto
    {
        public string ReviewId { get; set; }
        public string NameSurname { get; set; }
        public string Detail { get; set; }
        public int Score { get; set; }
        public DateTime ReviewDate { get; set; }
        public int Toxicity { get; set; }
        public string TourId { get; set; }
        public ReviewState ReviewState { get; set; }
    }
}
