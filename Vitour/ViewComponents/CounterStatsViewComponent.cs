using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Vitour.Services.CounterStatsServices;
using Vitour.ViewModels;

namespace Vitour.ViewComponents
{
    public class CounterStatsViewComponent : ViewComponent
    {
        private readonly ICounterStatsService _counterStatsService;
        private readonly IMapper _mapper;

        public CounterStatsViewComponent(ICounterStatsService counterStatsService, IMapper mapper)
        {
            _counterStatsService = counterStatsService;
            _mapper = mapper;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _counterStatsService.GetAllCounterStatsAsync();
            var value = values.FirstOrDefault(x => x.IsStatus) ?? values.FirstOrDefault();

            if (value == null)
            {
                return View(new CounterStatsViewModel());
            }

            var viewModel = _mapper.Map<CounterStatsViewModel>(value);
            return View(viewModel);
        }
    }
}
