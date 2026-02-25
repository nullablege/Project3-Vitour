namespace Vitour.Dtos.HeroSliderDtos
{
    public class UpdateHeroSliderDto
    {
        public string HeroSliderId { get; set; }
        public string BackgroundImageUrl { get; set; }
        public string MaskImageUrl { get; set; }
        public string MaskFlyImageUrl { get; set; }
        public string Subtitle { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public List<string> AnimatedWords { get; set; }
        public List<HeroButtonDto> Buttons { get; set; }
        public bool IsStatus { get; set; }
    }
}
