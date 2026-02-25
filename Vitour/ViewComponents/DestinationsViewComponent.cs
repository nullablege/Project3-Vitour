using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Vitour.Services.DestinationServices;
using Vitour.ViewModels;

namespace Vitour.ViewComponents
{
    public class DestinationsViewComponent : ViewComponent
    {
        private readonly IDestinationService _destinationService;
        private readonly IMapper _mapper;

        public DestinationsViewComponent(IDestinationService destinationService, IMapper mapper)
        {
            _destinationService = destinationService;
            _mapper = mapper;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _destinationService.GetAllDestinationAsync();
            var activeValues = values.Where(x => x.DestinationStatus).ToList();
            var sourceValues = activeValues.Count > 0 ? activeValues : values;
            var viewModel = _mapper.Map<List<DestinationCardViewModel>>(sourceValues);
            return View(viewModel);
        }
    }
}
