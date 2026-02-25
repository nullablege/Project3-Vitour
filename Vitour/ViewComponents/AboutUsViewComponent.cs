using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Vitour.Services.AboutUsServices;
using Vitour.ViewModels;

namespace Vitour.ViewComponents
{
    public class AboutUsViewComponent : ViewComponent
    {
        private readonly IAboutUsService _aboutUsService;
        private readonly IMapper _mapper;

        public AboutUsViewComponent(IAboutUsService aboutUsService, IMapper mapper)
        {
            _aboutUsService = aboutUsService;
            _mapper = mapper;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _aboutUsService.GetAllAboutUsAsync();
            var value = values.FirstOrDefault(x => x.IsStatus) ?? values.FirstOrDefault();

            if (value == null)
            {
                return View(new AboutUsViewModel
                {
                    TopImageUrls = new List<string>()
                });
            }

            var viewModel = _mapper.Map<AboutUsViewModel>(value);
            viewModel.TopImageUrls ??= new List<string>();

            return View(viewModel);
        }
    }
}
