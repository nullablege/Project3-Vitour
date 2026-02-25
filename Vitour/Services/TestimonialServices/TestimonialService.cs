using AutoMapper;
using MongoDB.Driver;
using Vitour.Dtos.TestimonialDtos;
using Vitour.Entities;
using Vitour.Settings;

namespace Vitour.Services.TestimonialServices
{
    public class TestimonialService : ITestimonialService
    {
        private readonly IMapper _mapper;
        private readonly IMongoCollection<Testimonial> _testimonialCollection;

        public TestimonialService(IMapper mapper, IDatabaseSettings databaseSettings)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _testimonialCollection = database.GetCollection<Testimonial>(databaseSettings.TestimonialCollectionName);
            _mapper = mapper;
        }

        public async Task CreateTestimonialAsync(CreateTestimonialDto createTestimonial)
        {
            var value = _mapper.Map<Testimonial>(createTestimonial);
            await _testimonialCollection.InsertOneAsync(value);
        }

        public async Task DeleteTestimonialAsync(string id)
        {
            await _testimonialCollection.DeleteOneAsync(x => x.TestimonialId == id);
        }

        public async Task<List<ResultTestimonialDto>> GetAllTestimonialAsync()
        {
            var values = await _testimonialCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultTestimonialDto>>(values);
        }

        public async Task<ResultTestimonialDto> GetTestimonialByIdAsync(string id)
        {
            var value = await _testimonialCollection.Find(x => x.TestimonialId == id).FirstOrDefaultAsync();
            return _mapper.Map<ResultTestimonialDto>(value);
        }

        public async Task UpdateTestimonialAsync(UpdateTestimonialDto updateTestimonial)
        {
            var value = _mapper.Map<Testimonial>(updateTestimonial);
            await _testimonialCollection.FindOneAndReplaceAsync( x => x.TestimonialId == updateTestimonial.TestimonialId, value );
        }
    }
}
