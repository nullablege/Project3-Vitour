using Vitour.Dtos.AdventureDtos;

namespace Vitour.Services.AdventureServices
{
    public interface IAdventureService
    {
        Task<List<ResultAdventureDto>> GetAllAdventureAsync();
        Task CreateAdventureAsync(CreateAdventureDto createAdventureDto);
        Task UpdateAdventureAsync(UpdateAdventureDto updateAdventureDto);
        Task DeleteAdventureAsync(string id);
        Task<ResultAdventureDto> GetAdventureByIdAsync(string id);
    }
}
