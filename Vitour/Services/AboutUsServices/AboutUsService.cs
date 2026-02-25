using AutoMapper;
using MongoDB.Driver;
using Vitour.Dtos.AboutUsDtos;
using Vitour.Entities;
using Vitour.Settings;

namespace Vitour.Services.AboutUsServices
{
    public class AboutUsService : IAboutUsService
    {
        private readonly IMapper _mapper;
        private readonly IMongoCollection<AboutUs> _aboutUsCollection;

        public AboutUsService(IMapper mapper, IDatabaseSettings databaseSettings)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _aboutUsCollection = database.GetCollection<AboutUs>(databaseSettings.AboutUsCollectionName);
            _mapper = mapper;
        }

        public async Task CreateAboutUsAsync(CreateAboutUsDto createAboutUsDto)
        {
            var value = _mapper.Map<AboutUs>(createAboutUsDto);
            await _aboutUsCollection.InsertOneAsync(value);
        }

        public async Task DeleteAboutUsAsync(string id)
        {
            await _aboutUsCollection.DeleteOneAsync(x => x.AboutUsId == id);
        }

        public async Task<List<ResultAboutUsDto>> GetAllAboutUsAsync()
        {
            var values = await _aboutUsCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultAboutUsDto>>(values);
        }

        public async Task<GetAboutUsByIdDto> GetAboutUsByIdAsync(string id)
        {
            var value = await _aboutUsCollection.Find(x => x.AboutUsId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetAboutUsByIdDto>(value);
        }

        public async Task UpdateAboutUsAsync(UpdateAboutUsDto updateAboutUsDto)
        {
            var value = _mapper.Map<AboutUs>(updateAboutUsDto);
            await _aboutUsCollection.FindOneAndReplaceAsync(x => x.AboutUsId == updateAboutUsDto.AboutUsId, value);
        }
    }
}
