using AutoMapper;
using MongoDB.Driver;
using Vitour.Dtos.SearchFormDtos;
using Vitour.Entities;
using Vitour.Settings;

namespace Vitour.Services.SearchFormServices
{
    public class SearchFormService : ISearchFormService
    {
        private readonly IMapper _mapper;
        private readonly IMongoCollection<SearchForm> _searchFormCollection;

        public SearchFormService(IMapper mapper, IDatabaseSettings databaseSettings)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _searchFormCollection = database.GetCollection<SearchForm>(databaseSettings.SearchFormCollectionName);
            _mapper = mapper;
        }

        public async Task CreateSearchFormAsync(CreateSearchFormDto createSearchFormDto)
        {
            var value = _mapper.Map<SearchForm>(createSearchFormDto);
            await _searchFormCollection.InsertOneAsync(value);
        }

        public async Task DeleteSearchFormAsync(string id)
        {
            await _searchFormCollection.DeleteOneAsync(x => x.SearchFormId == id);
        }

        public async Task<List<ResultSearchFormDto>> GetAllSearchFormAsync()
        {
            var values = await _searchFormCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultSearchFormDto>>(values);
        }

        public async Task<GetSearchFormByIdDto> GetSearchFormByIdAsync(string id)
        {
            var value = await _searchFormCollection.Find(x => x.SearchFormId == id).FirstOrDefaultAsync();
            return _mapper.Map<GetSearchFormByIdDto>(value);
        }

        public async Task UpdateSearchFormAsync(UpdateSearchFormDto updateSearchFormDto)
        {
            var value = _mapper.Map<SearchForm>(updateSearchFormDto);
            await _searchFormCollection.FindOneAndReplaceAsync(x => x.SearchFormId == updateSearchFormDto.SearchFormId, value);
        }
    }
}
