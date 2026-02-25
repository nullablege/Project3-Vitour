using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Vitour.Services.SocialMediaServices;
using Vitour.ViewModels;

namespace Vitour.ViewComponents
{
    public class OffcanvasViewComponent : ViewComponent
    {
        private readonly ISocialMediaService _socialMediaService;
        private readonly IMapper _mapper;

        public OffcanvasViewComponent(ISocialMediaService socialMediaService, IMapper mapper)
        {
            _socialMediaService = socialMediaService;
            _mapper = mapper;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var socialMedias = await _socialMediaService.GetAllSocialMediaAsync();
            var viewModel = new OffcanvasViewModel
            {
                Mail = "info@vitour.com",
                Tel = "+90 555 000 00 00",
                Address = "Istanbul, Turkiye",
                SocialMedias = _mapper.Map<List<SocialMediaViewModel>>(socialMedias)
            };

            return View(viewModel);
        }
    }
}
