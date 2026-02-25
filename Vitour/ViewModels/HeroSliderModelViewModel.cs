namespace Vitour.ViewModels
{
    public class HeroSliderModelViewModel
    {
        public string BackgroundImageUrl { get; set; }
        public string MaskImageUrl { get; set; }
        public string MaskFlyImageUrl { get; set; }
        public string Subtitle { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public List<string> AnimatedWords { get; set; }
        public List<HeroButtonViewModel> Buttons { get; set; }
    }
}
