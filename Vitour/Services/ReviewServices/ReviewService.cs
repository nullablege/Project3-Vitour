using AutoMapper;
using MongoDB.Driver;
using Vitour.Dtos.GeminiDtos;
using Vitour.Dtos.ReviewDtos;
using Vitour.Entities;
using Vitour.Enums;
using Vitour.Services.GeminiServices;
using Vitour.Settings;

namespace Vitour.Services.ReviewServices
{
    public class ReviewService : IReviewService
    {
        private readonly IMapper _mapper;
        private readonly IMongoCollection<Review> _reviewCollection;
        private readonly IGeminiServices _geminiServices;

        public ReviewService(IMapper mapper, IDatabaseSettings databaseSettings, IGeminiServices geminiServices)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _reviewCollection = database.GetCollection<Review>(databaseSettings.ReviewCollectionName);
            _mapper = mapper;
            _geminiServices = geminiServices;
        }

        public async Task CreateReviewAsync(CreateReviewDto createReviewDto)
        {
            var value = _mapper.Map<Review>(createReviewDto);
            value.ReviewDate = DateTime.UtcNow;
            value.ReviewState = ReviewState.Pending;
            value.Toxicity = 0;
            await _reviewCollection.InsertOneAsync(value);

            try
            {
                var toxicityResponse = await CalculateToxicityAsync(new CalculateToxicityRequestDto
                {
                    Detail = value.Detail,
                    Score = value.Score
                });

                value.Toxicity = toxicityResponse.Toxicity;
                value.ReviewState = GetReviewStateByToxicity(value.Toxicity);

                await _reviewCollection.FindOneAndReplaceAsync(x => x.ReviewId == value.ReviewId, value);
            }
            catch
            {
            }
        }

        public async Task DeleteReviewAsync(string id)
        {
            await _reviewCollection.DeleteOneAsync(x => x.ReviewId == id);
        }

        public async Task<List<ResultReviewDto>> GetAllReviewAsync()
        {
            var values = await _reviewCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultReviewDto>>(values);
        }

        public async Task<GetReviewByIdDto> GetReviewByIdAsync(string id)
        {
            var value = await _reviewCollection.Find(x => x.ReviewId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetReviewByIdDto>(value);
        }

        public async Task<List<ResultReviewDto>> GetReviewsByTourIdAsync(string tourId)
        {
            var values = await _reviewCollection
                .Find(x => x.TourId == tourId)
                .SortBy(x => x.Score)
                .ThenByDescending(x => x.ReviewDate)
                .ToListAsync();
            return _mapper.Map<List<ResultReviewDto>>(values);
        }

        public async Task UpdateReviewAsync(UpdateReviewDto updateReviewDto)
        {
            var value = _mapper.Map<Review>(updateReviewDto);
            value.ReviewState = ReviewState.Pending;
            value.Toxicity = Math.Clamp(updateReviewDto.Toxicity, 0, 100);
            await _reviewCollection.FindOneAndReplaceAsync(x => x.ReviewId == updateReviewDto.ReviewId, value);

            try
            {
                var toxicityResponse = await CalculateToxicityAsync(new CalculateToxicityRequestDto
                {
                    Detail = value.Detail,
                    Score = value.Score
                });

                value.Toxicity = toxicityResponse.Toxicity;
                value.ReviewState = GetReviewStateByToxicity(value.Toxicity);

                await _reviewCollection.FindOneAndReplaceAsync(x => x.ReviewId == updateReviewDto.ReviewId, value);
            }
            catch
            {
            }
        }

        public async Task<CalculateToxicityResponseDto> CalculateToxicityAsync(CalculateToxicityRequestDto calculateToxicityRequestDto)
        {
            if (calculateToxicityRequestDto == null || string.IsNullOrWhiteSpace(calculateToxicityRequestDto.Detail))
            {
                return new CalculateToxicityResponseDto
                {
                    Toxicity = 0
                };
            }

            var response = await _geminiServices.CalculateToxicity(new RequestCalculateToxicityDto
            {
                Detail = calculateToxicityRequestDto.Detail,
                Score = Math.Clamp(calculateToxicityRequestDto.Score, 1, 5)
            });

            return new CalculateToxicityResponseDto
            {
                Toxicity = Math.Clamp(response.Toxicity, 0, 100)
            };
        }

        private static ReviewState GetReviewStateByToxicity(int toxicity)
        {
            return toxicity >= 0 && toxicity <= 30
                ? ReviewState.Approved
                : ReviewState.Rejected;
        }
    }
}
