using AutoMapper;
using MongoDB.Driver;
using Vitour.Dtos.ActivityDtos;
using Vitour.Entities;
using Vitour.Settings;

namespace Vitour.Services.ActivityServices
{
    public class ActivityService : IActivityService
    {
        private readonly IMapper _mapper;
        private readonly IMongoCollection<Activity> _activityCollection;

        public ActivityService(IMapper mapper, IDatabaseSettings databaseSettings)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);
            _activityCollection = database.GetCollection<Activity>(databaseSettings.ActivityCollectionName);
            _mapper = mapper;
        }

        public async Task CreateActivityAsync(CreateActivityDto createActivityDto)
        {
            var value =  _mapper.Map<Activity>(createActivityDto);
            await _activityCollection.InsertOneAsync(value);
        }

        public async Task DeleteActivityAsync(string id)
        {
            await _activityCollection.DeleteOneAsync( x => x.ActivityId == id );
        }

        public async Task<ResultActivityDto> GetActivityById(string id)
        {
            var value = await _activityCollection.Find(x => x.ActivityId == id).FirstOrDefaultAsync();
            return _mapper.Map<ResultActivityDto>(value);
        }

        public async Task<List<ResultActivityDto>> GetAllActivity()
        {
            var values = await _activityCollection.Find(x => true).ToListAsync();
            return _mapper.Map<List<ResultActivityDto>>(values);
        }

        public async Task UpdateActivityAsync(UpdateActivityDto updateActivityDto)
        {
            var value = _mapper.Map<Activity>(updateActivityDto);
            await _activityCollection.FindOneAndReplaceAsync(x => x.ActivityId == updateActivityDto.ActivityId, value);
        }
    }
}
