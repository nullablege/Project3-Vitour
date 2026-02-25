using Vitour.Dtos.DestinationDtos;

namespace Vitour.Services.DestinationServices
{
    public interface IDestinationService
    {
        Task DeleteDestinationAsync(string id);
        Task UpdateDestinationAsync(UpdateDestinationDto updateDestinationDto);
        Task CreateDestinationAsync(CreateDestinationDto createDestinationDto);
        Task<List<ResultDestinationDto>> GetAllDestinationAsync();

        Task<ResultDestinationDto> GetDestinationByIdAsync(string id);
    }
}
