using Vitour.Dtos.SocialMediaDtos;

namespace Vitour.Services.SocialMediaServices
{
    public interface ISocialMediaService
    {
        Task<List<ResultSocialMediaDto>> GetAllSocialMediaAsync();
        Task CreateSocialMediaAsync(CreateSocialMediaDto createSocialMediaDto);
        Task UpdateSocialMediaAsync(UpdateSocialMediaDto updateSocialMediaDto);
        Task DeleteSocialMediaAsync(string id);
        Task<ResultSocialMediaDto> GetSocialMediaByIdAsync(string id);
    }
}
