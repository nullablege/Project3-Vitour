using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Vitour.Services.BlogPostServices;
using Vitour.ViewModels;

namespace Vitour.ViewComponents
{
    public class BannerBlogViewComponent : ViewComponent
    {
        private readonly IBlogPostService _blogPostService;
        private readonly IMapper _mapper;

        public BannerBlogViewComponent(IBlogPostService blogPostService, IMapper mapper)
        {
            _blogPostService = blogPostService;
            _mapper = mapper;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values = await _blogPostService.GetAllBlogPostAsync();
            var activeValues = values.Where(x => x.BlogStatus).OrderByDescending(x => x.BlogDate).Take(3).ToList();
            var sourceValues = activeValues.Count > 0 ? activeValues : values.OrderByDescending(x => x.BlogDate).Take(3).ToList();
            var viewModel = _mapper.Map<List<BlogBannerViewModel>>(sourceValues);
            return View(viewModel);
        }
    }
}
