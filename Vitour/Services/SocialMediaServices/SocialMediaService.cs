using AutoMapper;
using MongoDB.Driver;
using Vitour.Dtos.SocialMediaDtos;
using Vitour.Entities;
using Vitour.Settings;

namespace Vitour.Services.SocialMediaServices
{
    public class SocialMediaService : ISocialMediaService
    {
        private readonly IMapper _mapper;
        private readonly IMongoCollection<SocialMedia> _socialMediaCollection;

        public SocialMediaService(IMapper mapper, IDatabaseSettings databaseSettings)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _socialMediaCollection = database.GetCollection<SocialMedia>(databaseSettings.SocialMediaCollectionName);
            _mapper = mapper;
        }

        public async Task CreateSocialMediaAsync(CreateSocialMediaDto createSocialMediaDto)
        {
            var value = _mapper.Map<SocialMedia>(createSocialMediaDto);
            await _socialMediaCollection.InsertOneAsync(value);
        }

        public async Task DeleteSocialMediaAsync(string id)
        {
            await _socialMediaCollection.DeleteOneAsync(x => x.SocialMediaId == id);
        }

        public async Task<List<ResultSocialMediaDto>> GetAllSocialMediaAsync()
        {
            var values = await _socialMediaCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultSocialMediaDto>>(values);
        }

        public async Task<ResultSocialMediaDto> GetSocialMediaByIdAsync(string id)
        {
            var value = await _socialMediaCollection.Find(x => x.SocialMediaId == id).FirstOrDefaultAsync();
            return _mapper.Map<ResultSocialMediaDto>(value);
        }

        public async Task UpdateSocialMediaAsync(UpdateSocialMediaDto updateSocialMediaDto)
        {
            var value = _mapper.Map<SocialMedia>(updateSocialMediaDto);
            await _socialMediaCollection.FindOneAndReplaceAsync(x => x.SocialMediaId == updateSocialMediaDto.SocialMediaId, value);
        }
    }
}
