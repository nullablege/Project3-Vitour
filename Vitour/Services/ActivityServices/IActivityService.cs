using Vitour.Dtos.ActivityDtos;

namespace Vitour.Services.ActivityServices
{
    public interface IActivityService
    {
        Task UpdateActivityAsync(UpdateActivityDto updateActivityDto);
        Task DeleteActivityAsync(string id);
        Task<ResultActivityDto> GetActivityById(string id);
        Task<List<ResultActivityDto>> GetAllActivity();
        Task CreateActivityAsync(CreateActivityDto createActivityDto);

    }
}
