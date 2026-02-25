using Vitour.Dtos.SearchFormDtos;

namespace Vitour.Services.SearchFormServices
{
    public interface ISearchFormService
    {
        Task<List<ResultSearchFormDto>> GetAllSearchFormAsync();
        Task CreateSearchFormAsync(CreateSearchFormDto createSearchFormDto);
        Task UpdateSearchFormAsync(UpdateSearchFormDto updateSearchFormDto);
        Task DeleteSearchFormAsync(string id);
        Task<GetSearchFormByIdDto> GetSearchFormByIdAsync(string id);
    }
}
