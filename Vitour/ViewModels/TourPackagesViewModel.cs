namespace Vitour.ViewModels
{
    public class TourPackagesViewModel
    {
        public string TourPackagesSectionId { get; set; }
        public string Subtitle { get; set; }
        public string Title { get; set; }
        public string ViewAllButtonText { get; set; }
        public string ViewAllButtonUrl { get; set; }
        public int MaxTourCountPerTab { get; set; }
        public List<string> TabNames { get; set; }
        public List<string> TourIds { get; set; }
        public bool IsStatus { get; set; }
        public List<TourPackagesTabViewModel> Tabs { get; set; }
    }
}
