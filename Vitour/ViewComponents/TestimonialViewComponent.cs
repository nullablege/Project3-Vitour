using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Vitour.Services.TestimonialServices;
using Vitour.ViewModels;

namespace Vitour.ViewComponents
{
    public class TestimonialViewComponent : ViewComponent
    {
        private readonly ITestimonialService _testimonialService;
        private readonly IMapper _mapper;

        public TestimonialViewComponent(ITestimonialService testimonialService, IMapper mapper)
        {
            _testimonialService = testimonialService;
            _mapper = mapper;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _testimonialService.GetAllTestimonialAsync();
            var activeValues = values.Where(x => x.TestimonialStatus).ToList();
            var sourceValues = activeValues.Count > 0 ? activeValues : values;
            var viewModel = _mapper.Map<List<TestimonialViewModel>>(sourceValues);
            return View(viewModel);
        }
    }
}
