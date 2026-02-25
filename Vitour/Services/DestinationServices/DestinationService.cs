using AutoMapper;
using MongoDB.Driver;
using Vitour.Dtos.DestinationDtos;
using Vitour.Entities;
using Vitour.Settings;

namespace Vitour.Services.DestinationServices
{
    public class DestinationService : IDestinationService
    {
        private readonly IMapper _mapper;
        private readonly IMongoCollection<Destination> _destinationClient;

        public DestinationService(IMapper mapper, IDatabaseSettings databaseSettings)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _destinationClient = database.GetCollection<Destination>(databaseSettings.DestinationCollectionName);
            _mapper = mapper;
        }

        public async Task CreateDestinationAsync(CreateDestinationDto createDestinationDto)
        {
            var value = _mapper.Map<Destination>(createDestinationDto);
            value.DestinationTourCount = 0;
            await _destinationClient.InsertOneAsync(value);
        }

        public async Task DeleteDestinationAsync(string id)
        {
            await _destinationClient.DeleteOneAsync(x => x.DestinationId == id);
        }

        public async Task<List<ResultDestinationDto>> GetAllDestinationAsync()
        {
            var values = await _destinationClient.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultDestinationDto>>(values);
        }

        public async Task<ResultDestinationDto> GetDestinationByIdAsync(string id)
        {
            var value = await _destinationClient.Find(x => x.DestinationId == id).FirstOrDefaultAsync();
            return _mapper.Map<ResultDestinationDto>(value);
        }

        public async Task UpdateDestinationAsync(UpdateDestinationDto updateDestinationDto)
        {
            var currentDestination = await _destinationClient
                .Find(x => x.DestinationId == updateDestinationDto.DestinationId)
                .FirstOrDefaultAsync();

            var value = _mapper.Map<Destination>(updateDestinationDto);
            value.DestinationTourCount = currentDestination?.DestinationTourCount ?? 0;

            await _destinationClient.FindOneAndReplaceAsync(x => x.DestinationId == updateDestinationDto.DestinationId, value);
        }
    }
}
