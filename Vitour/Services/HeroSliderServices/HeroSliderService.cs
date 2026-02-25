using AutoMapper;
using MongoDB.Driver;
using Vitour.Dtos.HeroSliderDtos;
using Vitour.Entities;
using Vitour.Settings;

namespace Vitour.Services.HeroSliderServices
{
    public class HeroSliderService : IHeroSliderService
    {
        private readonly IMapper _mapper;
        private readonly IMongoCollection<HeroSlider> _heroSliderCollection;

        public HeroSliderService(IMapper mapper, IDatabaseSettings databaseSettings)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _heroSliderCollection = database.GetCollection<HeroSlider>(databaseSettings.HeroSliderCollectionName);
            _mapper = mapper;
        }

        public async Task CreateHeroSliderAsync(CreateHeroSliderDto createHeroSliderDto)
        {
            var value = _mapper.Map<HeroSlider>(createHeroSliderDto);
            await _heroSliderCollection.InsertOneAsync(value);
        }

        public async Task DeleteHeroSliderAsync(string id)
        {
            await _heroSliderCollection.DeleteOneAsync(x => x.HeroSliderId == id);
        }

        public async Task<List<ResultHeroSliderDto>> GetAllHeroSliderAsync()
        {
            var values = await _heroSliderCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultHeroSliderDto>>(values);
        }

        public async Task<GetHeroSliderByIdDto> GetHeroSliderByIdAsync(string id)
        {
            var value = await _heroSliderCollection.Find(x => x.HeroSliderId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetHeroSliderByIdDto>(value);
        }

        public async Task UpdateHeroSliderAsync(UpdateHeroSliderDto updateHeroSliderDto)
        {
            var value = _mapper.Map<HeroSlider>(updateHeroSliderDto);
            await _heroSliderCollection.FindOneAndReplaceAsync(x => x.HeroSliderId == updateHeroSliderDto.HeroSliderId, value);
        }
    }
}
