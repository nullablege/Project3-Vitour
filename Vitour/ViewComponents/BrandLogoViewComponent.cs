using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Vitour.Services.BrandServices;
using Vitour.ViewModels;

namespace Vitour.ViewComponents
{
    public class BrandLogoViewComponent : ViewComponent
    {
        private readonly IBrandService _brandService;
        private readonly IMapper _mapper;

        public BrandLogoViewComponent(IBrandService brandService, IMapper mapper)
        {
            _brandService = brandService;
            _mapper = mapper;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _brandService.GetAllBrandAsync();
            var activeValues = values.Where(x => x.BrandStatus).ToList();
            var sourceValues = activeValues.Count > 0 ? activeValues : values;
            var viewModel = _mapper.Map<List<BrandViewModel>>(sourceValues);
            return View(viewModel);
        }
    }
}
