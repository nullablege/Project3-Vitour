using Vitour.Dtos.TourPackagesSectionDtos;

namespace Vitour.Services.TourPackagesSectionServices
{
    public interface ITourPackagesSectionService
    {
        Task<List<ResultTourPackagesSectionDto>> GetAllTourPackagesSectionAsync();
        Task CreateTourPackagesSectionAsync(CreateTourPackagesSectionDto createTourPackagesSectionDto);
        Task UpdateTourPackagesSectionAsync(UpdateTourPackagesSectionDto updateTourPackagesSectionDto);
        Task DeleteTourPackagesSectionAsync(string id);
        Task<GetTourPackagesSectionByIdDto> GetTourPackagesSectionByIdAsync(string id);
    }
}
