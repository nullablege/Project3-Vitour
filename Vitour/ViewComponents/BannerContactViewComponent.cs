using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Vitour.Services.BannerContactServices;
using Vitour.ViewModels;

namespace Vitour.ViewComponents
{
    public class BannerContactViewComponent : ViewComponent
    {
        private readonly IBannerContactService _bannerContactService;
        private readonly IMapper _mapper;

        public BannerContactViewComponent(IBannerContactService bannerContactService, IMapper mapper)
        {
            _bannerContactService = bannerContactService;
            _mapper = mapper;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _bannerContactService.GetAllBannerContactAsync();
            var value = values.FirstOrDefault(x => x.IsStatus) ?? values.FirstOrDefault();

            if (value == null)
            {
                return View(new BannerContactViewModel());
            }

            var viewModel = _mapper.Map<BannerContactViewModel>(value);
            return View(viewModel);
        }
    }
}
