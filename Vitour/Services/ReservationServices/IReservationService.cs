using Vitour.Dtos.ReservationDtos;

namespace Vitour.Services.ReservationServices
{
    public interface IReservationService
    {
        Task<List<ResultReservationDto>> GetAllReservationAsync();
        Task<List<ResultReservationDto>> GetReservationsByTourIdAsync(string tourId);
        Task<(bool IsSuccess, string Message)> CreateReservationAsync(CreateReservationDto createReservationDto);
    }
}
