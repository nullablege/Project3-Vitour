using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Vitour.Services.HeroSliderServices;
using Vitour.ViewModels;

namespace Vitour.ViewComponents
{
    public class HeroSliderViewComponent : ViewComponent
    {
        private readonly IHeroSliderService _heroSliderService;
        private readonly IMapper _mapper;

        public HeroSliderViewComponent(IHeroSliderService heroSliderService, IMapper mapper)
        {
            _heroSliderService = heroSliderService;
            _mapper = mapper;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _heroSliderService.GetAllHeroSliderAsync();
            var activeValues = values.Where(x => x.IsStatus).ToList();
            var sourceValues = activeValues.Count > 0 ? activeValues : values;
            var viewModels = _mapper.Map<List<HeroSliderModelViewModel>>(sourceValues);
            return View(viewModels);
        }
    }
}
