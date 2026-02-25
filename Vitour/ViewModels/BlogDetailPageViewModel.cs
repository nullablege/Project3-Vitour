namespace Vitour.ViewModels
{
    public class BlogDetailPageViewModel
    {
        public BlogCardViewModel Blog { get; set; }
        public List<BlogCardViewModel> RecentBlogs { get; set; }
        public List<CategoryListItemViewModel> Categories { get; set; }
        public List<string> Tags { get; set; }
    }
}
