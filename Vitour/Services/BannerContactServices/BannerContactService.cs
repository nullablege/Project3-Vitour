using AutoMapper;
using MongoDB.Driver;
using Vitour.Dtos.BannerContactDtos;
using Vitour.Entities;
using Vitour.Settings;

namespace Vitour.Services.BannerContactServices
{
    public class BannerContactService : IBannerContactService
    {
        private readonly IMapper _mapper;
        private readonly IMongoCollection<BannerContact> _bannerContactCollection;

        public BannerContactService(IMapper mapper, IDatabaseSettings databaseSettings)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _bannerContactCollection = database.GetCollection<BannerContact>(databaseSettings.BannerContactCollectionName);
            _mapper = mapper;
        }

        public async Task CreateBannerContactAsync(CreateBannerContactDto createBannerContactDto)
        {
            var bannerContact = _mapper.Map<BannerContact>(createBannerContactDto);
            await _bannerContactCollection.InsertOneAsync(bannerContact);
        }

        public async Task DeleteBannerContactAsync(string id)
        {
            await _bannerContactCollection.DeleteOneAsync(x => x.BannerContactId == id);
        }

        public async Task<List<ResultBannerContactDto>> GetAllBannerContactAsync()
        {
            var values = await _bannerContactCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultBannerContactDto>>(values);
        }

        public async Task<GetBannerContactByIdDto> GetBannerContactByIdAsync(string id)
        {
            var value = await _bannerContactCollection.Find(x => x.BannerContactId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetBannerContactByIdDto>(value);
        }

        public async Task UpdateBannerContactAsync(UpdateBannerContactDto updateBannerContactDto)
        {
            var value = _mapper.Map<BannerContact>(updateBannerContactDto);
            await _bannerContactCollection.FindOneAndReplaceAsync(x => x.BannerContactId == updateBannerContactDto.BannerContactId, value);
        }
    }
}
