using AutoMapper;
using MongoDB.Driver;
using Vitour.Dtos.AdventureDtos;
using Vitour.Entities;
using Vitour.Settings;

namespace Vitour.Services.AdventureServices
{
    public class AdventureService : IAdventureService
    {
        private readonly IMapper _mapper;
        private readonly IMongoCollection<Adventure> _adventureCollection;

        public AdventureService(IMapper mapper, IDatabaseSettings databaseSettings)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _adventureCollection = database.GetCollection<Adventure>(databaseSettings.AdventureCollectionName);
            _mapper = mapper;
        }

        public async Task CreateAdventureAsync(CreateAdventureDto createAdventureDto)
        {
            if (string.IsNullOrWhiteSpace(createAdventureDto.TourId))
            {
                throw new InvalidOperationException("Adventure requires a tour.");
            }

            var value = _mapper.Map<Adventure>(createAdventureDto);
            await _adventureCollection.InsertOneAsync(value);
        }

        public async Task DeleteAdventureAsync(string id)
        {
            await _adventureCollection.DeleteOneAsync(x => x.AdventureElementId == id);
        }

        public async Task<List<ResultAdventureDto>> GetAllAdventureAsync()
        {
            var values = await _adventureCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultAdventureDto>>(values);
        }

        public async Task<ResultAdventureDto> GetAdventureByIdAsync(string id)
        {
            var value = await _adventureCollection.Find(x => x.AdventureElementId == id).FirstOrDefaultAsync();
            return _mapper.Map<ResultAdventureDto>(value);
        }

        public async Task UpdateAdventureAsync(UpdateAdventureDto updateAdventureDto)
        {
            if (string.IsNullOrWhiteSpace(updateAdventureDto.TourId))
            {
                throw new InvalidOperationException("Adventure requires a tour.");
            }

            var value = _mapper.Map<Adventure>(updateAdventureDto);
            await _adventureCollection.FindOneAndReplaceAsync(x => x.AdventureElementId == updateAdventureDto.AdventureElementId, value);
        }
    }
}
