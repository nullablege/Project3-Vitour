using Vitour.Dtos.AboutUsDtos;

namespace Vitour.Services.AboutUsServices
{
    public interface IAboutUsService
    {
        Task<List<ResultAboutUsDto>> GetAllAboutUsAsync();
        Task CreateAboutUsAsync(CreateAboutUsDto createAboutUsDto);
        Task UpdateAboutUsAsync(UpdateAboutUsDto updateAboutUsDto);
        Task DeleteAboutUsAsync(string id);
        Task<GetAboutUsByIdDto> GetAboutUsByIdAsync(string id);
    }
}
