using Vitour.Dtos.ReviewDtos;

namespace Vitour.Services.ReviewServices
{
    public interface IReviewService
    {
        Task<List<ResultReviewDto>> GetAllReviewAsync();
        Task<List<ResultReviewDto>> GetReviewsByTourIdAsync(string tourId);
        Task<CalculateToxicityResponseDto> CalculateToxicityAsync(CalculateToxicityRequestDto calculateToxicityRequestDto);
        Task CreateReviewAsync(CreateReviewDto createReviewDto);
        Task UpdateReviewAsync(UpdateReviewDto updateReviewDto);
        Task DeleteReviewAsync(string id);
        Task<GetReviewByIdDto> GetReviewByIdAsync(string id);
    }
}
