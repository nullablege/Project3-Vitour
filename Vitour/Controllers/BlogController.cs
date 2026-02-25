using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Vitour.Services.BlogPostServices;
using Vitour.Services.CategoryServices;
using Vitour.ViewModels;

namespace Vitour.Controllers
{
    public class BlogController : Controller
    {
        private readonly IBlogPostService _blogPostService;
        private readonly ICategoryService _categoryService;
        private readonly IMapper _mapper;

        public BlogController(IBlogPostService blogPostService, ICategoryService categoryService, IMapper mapper)
        {
            _blogPostService = blogPostService;
            _categoryService = categoryService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string categoryId, string tag)
        {
            var filteredBlogs = await _blogPostService.GetFilteredBlogPostsAsync(categoryId, tag);
            var allBlogs = await _blogPostService.GetAllBlogPostAsync();
            var categories = await _categoryService.GetAllACategoryAsync();

            var filteredActiveBlogs = filteredBlogs.Where(x => x.BlogStatus).OrderByDescending(x => x.BlogDate).ToList();
            var allActiveBlogs = allBlogs.Where(x => x.BlogStatus).OrderByDescending(x => x.BlogDate).ToList();

            var model = new BlogListPageViewModel
            {
                SelectedCategoryId = categoryId,
                SelectedTag = tag,
                Blogs = _mapper.Map<List<BlogCardViewModel>>(filteredActiveBlogs),
                RecentBlogs = _mapper.Map<List<BlogCardViewModel>>(allActiveBlogs.Take(4).ToList()),
                Categories = _mapper.Map<List<CategoryListItemViewModel>>(categories.Where(x => x.CategoryStatus).ToList()),
                Tags = allActiveBlogs
                    .Where(x => x.BlogTags != null)
                    .SelectMany(x => x.BlogTags)
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(x => x)
                    .ToList()
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Detail(string id)
        {
            var blog = await _blogPostService.GetBlogPostByIdAsync(id);
            if (blog == null)
            {
                blog = await _blogPostService.GetBlogPostByUrlAsync(id);
            }

            if (blog == null || !blog.BlogStatus)
            {
                return NotFound();
            }

            var allBlogs = await _blogPostService.GetAllBlogPostAsync();
            var categories = await _categoryService.GetAllACategoryAsync();
            var activeBlogs = allBlogs.Where(x => x.BlogStatus).OrderByDescending(x => x.BlogDate).ToList();

            var model = new BlogDetailPageViewModel
            {
                Blog = _mapper.Map<BlogCardViewModel>(blog),
                RecentBlogs = _mapper.Map<List<BlogCardViewModel>>(activeBlogs.Where(x => x.BlogId != blog.BlogId).Take(4).ToList()),
                Categories = _mapper.Map<List<CategoryListItemViewModel>>(categories.Where(x => x.CategoryStatus).ToList()),
                Tags = activeBlogs
                    .Where(x => x.BlogTags != null)
                    .SelectMany(x => x.BlogTags)
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(x => x)
                    .ToList()
            };

            return View(model);
        }
    }
}
