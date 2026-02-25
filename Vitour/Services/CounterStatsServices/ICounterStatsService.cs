using Vitour.Dtos.CounterStatsDtos;

namespace Vitour.Services.CounterStatsServices
{
    public interface ICounterStatsService
    {
        Task<List<ResultCounterStatsDto>> GetAllCounterStatsAsync();
        Task CreateCounterStatsAsync(CreateCounterStatsDto createCounterStatsDto);
        Task UpdateCounterStatsAsync(UpdateCounterStatsDto updateCounterStatsDto);
        Task DeleteCounterStatsAsync(string id);
        Task<GetCounterStatsByIdDto> GetCounterStatsByIdAsync(string id);
    }
}
