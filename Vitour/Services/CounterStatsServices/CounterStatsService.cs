using AutoMapper;
using MongoDB.Driver;
using Vitour.Dtos.CounterStatsDtos;
using Vitour.Entities;
using Vitour.Settings;

namespace Vitour.Services.CounterStatsServices
{
    public class CounterStatsService : ICounterStatsService
    {
        private readonly IMapper _mapper;
        private readonly IMongoCollection<CounterStats> _counterStatsCollection;

        public CounterStatsService(IMapper mapper, IDatabaseSettings databaseSettings)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _counterStatsCollection = database.GetCollection<CounterStats>(databaseSettings.CounterStatsCollectionName);
            _mapper = mapper;
        }

        public async Task CreateCounterStatsAsync(CreateCounterStatsDto createCounterStatsDto)
        {
            var counterStats = _mapper.Map<CounterStats>(createCounterStatsDto);
            await _counterStatsCollection.InsertOneAsync(counterStats);
        }

        public async Task DeleteCounterStatsAsync(string id)
        {
            await _counterStatsCollection.DeleteOneAsync(x => x.CounterStatsId == id);
        }

        public async Task<List<ResultCounterStatsDto>> GetAllCounterStatsAsync()
        {
            var values = await _counterStatsCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultCounterStatsDto>>(values);
        }

        public async Task<GetCounterStatsByIdDto> GetCounterStatsByIdAsync(string id)
        {
            var value = await _counterStatsCollection.Find(x => x.CounterStatsId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetCounterStatsByIdDto>(value);
        }

        public async Task UpdateCounterStatsAsync(UpdateCounterStatsDto updateCounterStatsDto)
        {
            var value = _mapper.Map<CounterStats>(updateCounterStatsDto);
            await _counterStatsCollection.FindOneAndReplaceAsync(x => x.CounterStatsId == updateCounterStatsDto.CounterStatsId, value);
        }
    }
}
