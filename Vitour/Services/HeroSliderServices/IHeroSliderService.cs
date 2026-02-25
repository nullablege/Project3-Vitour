using Vitour.Dtos.HeroSliderDtos;

namespace Vitour.Services.HeroSliderServices
{
    public interface IHeroSliderService
    {
        Task<List<ResultHeroSliderDto>> GetAllHeroSliderAsync();
        Task CreateHeroSliderAsync(CreateHeroSliderDto createHeroSliderDto);
        Task UpdateHeroSliderAsync(UpdateHeroSliderDto updateHeroSliderDto);
        Task DeleteHeroSliderAsync(string id);
        Task<GetHeroSliderByIdDto> GetHeroSliderByIdAsync(string id);
    }
}
