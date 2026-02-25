using Vitour.Dtos.BrandDtos;

namespace Vitour.Services.BrandServices
{
    public interface IBrandService
    {        
        public Task<List<ResultBrandDto>> GetAllBrandAsync();
        public Task DeleteBrandAsync(string id);
        public Task UpdateBrandAsync(UpdateBrandDto updateBrandDto);
        public Task CreateBrandAsync(CreateBrandDto createBrandDto);
        public Task<ResultBrandDto> GetBrandByIdAsync(string id);


    }
}
