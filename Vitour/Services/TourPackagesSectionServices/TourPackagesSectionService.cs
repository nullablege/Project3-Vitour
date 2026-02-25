using AutoMapper;
using MongoDB.Driver;
using Vitour.Dtos.TourPackagesSectionDtos;
using Vitour.Entities;
using Vitour.Settings;

namespace Vitour.Services.TourPackagesSectionServices
{
    public class TourPackagesSectionService : ITourPackagesSectionService
    {
        private readonly IMapper _mapper;
        private readonly IMongoCollection<TourPackagesSection> _tourPackagesSectionCollection;

        public TourPackagesSectionService(IMapper mapper, IDatabaseSettings databaseSettings)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _tourPackagesSectionCollection = database.GetCollection<TourPackagesSection>(databaseSettings.TourPackagesSectionCollectionName);
            _mapper = mapper;
        }

        public async Task CreateTourPackagesSectionAsync(CreateTourPackagesSectionDto createTourPackagesSectionDto)
        {
            var value = _mapper.Map<TourPackagesSection>(createTourPackagesSectionDto);
            await _tourPackagesSectionCollection.InsertOneAsync(value);
        }

        public async Task DeleteTourPackagesSectionAsync(string id)
        {
            await _tourPackagesSectionCollection.DeleteOneAsync(x => x.TourPackagesSectionId == id);
        }

        public async Task<List<ResultTourPackagesSectionDto>> GetAllTourPackagesSectionAsync()
        {
            var values = await _tourPackagesSectionCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultTourPackagesSectionDto>>(values);
        }

        public async Task<GetTourPackagesSectionByIdDto> GetTourPackagesSectionByIdAsync(string id)
        {
            var value = await _tourPackagesSectionCollection.Find(x => x.TourPackagesSectionId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetTourPackagesSectionByIdDto>(value);
        }

        public async Task UpdateTourPackagesSectionAsync(UpdateTourPackagesSectionDto updateTourPackagesSectionDto)
        {
            var value = _mapper.Map<TourPackagesSection>(updateTourPackagesSectionDto);
            await _tourPackagesSectionCollection.FindOneAndReplaceAsync(x => x.TourPackagesSectionId == updateTourPackagesSectionDto.TourPackagesSectionId, value);
        }
    }
}
