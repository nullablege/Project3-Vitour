using Vitour.Dtos.BannerContactDtos;

namespace Vitour.Services.BannerContactServices
{
    public interface IBannerContactService
    {
        Task<List<ResultBannerContactDto>> GetAllBannerContactAsync();
        Task CreateBannerContactAsync(CreateBannerContactDto createBannerContactDto);
        Task UpdateBannerContactAsync(UpdateBannerContactDto updateBannerContactDto);
        Task DeleteBannerContactAsync(string id);
        Task<GetBannerContactByIdDto> GetBannerContactByIdAsync(string id);
    }
}
