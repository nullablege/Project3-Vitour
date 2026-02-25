using Vitour.Dtos.TestimonialDtos;

namespace Vitour.Services.TestimonialServices
{
    public interface ITestimonialService
    {
        public Task DeleteTestimonialAsync(string id);
        public Task UpdateTestimonialAsync (UpdateTestimonialDto updateTestimonial);
        public Task CreateTestimonialAsync(CreateTestimonialDto createTestimonial);
        public Task<ResultTestimonialDto> GetTestimonialByIdAsync(string id);
        public Task<List<ResultTestimonialDto>> GetAllTestimonialAsync();
    }
}
