using Vitour.Dtos.OfferPackageDtos;

namespace Vitour.Services.OfferPackageServices
{
    public interface IOfferPackageService
    {
        Task<List<ResultOfferPackageDto>> GetAllOfferPackageAsync();
        Task CreateOfferPackageAsync(CreateOfferPackageDto createOfferPackageDto);
        Task UpdateOfferPackageAsync(UpdateOfferPackageDto updateOfferPackageDto);
        Task DeleteOfferPackageAsync(string id);
        Task<GetOfferPackageByIdDto> GetOfferPackageByIdAsync(string id);
    }
}
