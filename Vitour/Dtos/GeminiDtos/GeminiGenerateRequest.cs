namespace Vitour.Dtos.GeminiDtos
{
    public class GeminiGenerateRequest
    {
        public List<Content> Contents { get; set; }
        public GenerationConfig GenerationConfig { get; set; }
    }
}
