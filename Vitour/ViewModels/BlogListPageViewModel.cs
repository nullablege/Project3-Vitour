namespace Vitour.ViewModels
{
    public class BlogListPageViewModel
    {
        public string SelectedCategoryId { get; set; }
        public string SelectedTag { get; set; }
        public List<BlogCardViewModel> Blogs { get; set; }
        public List<BlogCardViewModel> RecentBlogs { get; set; }
        public List<CategoryListItemViewModel> Categories { get; set; }
        public List<string> Tags { get; set; }
    }
}
