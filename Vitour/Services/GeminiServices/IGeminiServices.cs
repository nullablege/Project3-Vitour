using Vitour.Dtos.GeminiDtos;
using Vitour.Entities;

namespace Vitour.Services.GeminiServices
{
    public interface IGeminiServices
    {
        Task<ResponseCalculateToxicityDto> CalculateToxicity(RequestCalculateToxicityDto dto);



    }
}
