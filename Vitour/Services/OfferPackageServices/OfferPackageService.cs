using AutoMapper;
using MongoDB.Driver;
using Vitour.Dtos.OfferPackageDtos;
using Vitour.Entities;
using Vitour.Settings;

namespace Vitour.Services.OfferPackageServices
{
    public class OfferPackageService : IOfferPackageService
    {
        private readonly IMapper _mapper;
        private readonly IMongoCollection<OfferPackage> _offerPackageCollection;

        public OfferPackageService(IMapper mapper, IDatabaseSettings databaseSettings)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _offerPackageCollection = database.GetCollection<OfferPackage>(databaseSettings.OfferPackageCollectionName);
            _mapper = mapper;
        }

        public async Task CreateOfferPackageAsync(CreateOfferPackageDto createOfferPackageDto)
        {
            var offerPackage = _mapper.Map<OfferPackage>(createOfferPackageDto);
            await _offerPackageCollection.InsertOneAsync(offerPackage);
        }

        public async Task DeleteOfferPackageAsync(string id)
        {
            await _offerPackageCollection.DeleteOneAsync(x => x.OfferPackageId == id);
        }

        public async Task<List<ResultOfferPackageDto>> GetAllOfferPackageAsync()
        {
            var values = await _offerPackageCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultOfferPackageDto>>(values);
        }

        public async Task<GetOfferPackageByIdDto> GetOfferPackageByIdAsync(string id)
        {
            var value = await _offerPackageCollection.Find(x => x.OfferPackageId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetOfferPackageByIdDto>(value);
        }

        public async Task UpdateOfferPackageAsync(UpdateOfferPackageDto updateOfferPackageDto)
        {
            var value = _mapper.Map<OfferPackage>(updateOfferPackageDto);
            await _offerPackageCollection.FindOneAndReplaceAsync(x => x.OfferPackageId == updateOfferPackageDto.OfferPackageId, value);
        }
    }
}
