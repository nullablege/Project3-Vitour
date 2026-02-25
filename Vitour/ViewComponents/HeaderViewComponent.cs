using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Vitour.Services.SocialMediaServices;
using Vitour.ViewModels;

namespace Vitour.ViewComponents
{
    public class HeaderViewComponent : ViewComponent
    {
        private readonly ISocialMediaService _socialMediaService;
        private readonly IMapper _mapper;

        public HeaderViewComponent(ISocialMediaService socialMediaService, IMapper mapper)
        {
            _socialMediaService = socialMediaService;
            _mapper = mapper;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var socialMedias = await _socialMediaService.GetAllSocialMediaAsync();
            var viewModel = new HeaderViewModel
            {
                SocialMedias = _mapper.Map<List<SocialMediaViewModel>>(socialMedias)
            };

            return View(viewModel);
        }
    }
}
