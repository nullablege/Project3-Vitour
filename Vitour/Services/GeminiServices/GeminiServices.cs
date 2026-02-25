using System.Text.Json;
using Vitour.Dtos.GeminiDtos;

namespace Vitour.Services.GeminiServices
{
    public class GeminiServices : IGeminiServices
    {

        private readonly HttpClient _http;

        public GeminiServices(HttpClient http)
        {
            _http = http;
        }

        public async Task<ResponseCalculateToxicityDto> CalculateToxicity(RequestCalculateToxicityDto dto)
        {
            var request = new GeminiGenerateRequest
            {
                Contents = new List<Content>
            {
                new Content
                {
                    Parts = new List<Part>
                    {
                        new Part
                        {
                            Text = $@"
                                    You are a content moderation system for a travel booking platform called Vitour.

                                    Evaluate the following user review and assign a toxicity score between 0 and 100.

                                    Toxicity definition:
                                    - Hate speech
                                    - Personal attacks
                                    - Harassment
                                    - Threats or violence
                                    - Discrimination
                                    - Profanity
                                    - Illegal encouragement

                                    Scoring scale:
                                    0 = Completely safe and respectful
                                    50 = Borderline offensive or mildly aggressive
                                    100 = Extremely toxic, hateful, threatening, or abusive

                                    Return ONLY valid JSON in the following format:
                                    {{""toxicity"": <integer between 0 and 100>}}

                                    User review:
                                    {dto.Detail}
                                    "
                        }
                    }
                }
            },
                GenerationConfig = new GenerationConfig
                {
                    ResponseMimeType = "application/json",
                    ResponseSchema = new
                    {
                        type = "object",
                        properties = new
                        {
                            toxicity = new { type = "integer" }
                        },
                        required = new[] { "toxicity" }
                    }
                }
            };

            using var res = await _http.PostAsJsonAsync(
                "v1beta/models/gemini-3-flash-preview:generateContent",
                request);

            res.EnsureSuccessStatusCode();

            var root = await res.Content.ReadFromJsonAsync<JsonElement>();

            var jsonText =
                root.GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString();

            if (string.IsNullOrWhiteSpace(jsonText))
                throw new InvalidOperationException("Gemini response text is empty.");

            var result = JsonSerializer.Deserialize<ResponseCalculateToxicityDto>(
                jsonText,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (result is null)
                throw new InvalidOperationException("Could not parse Gemini JSON response.");

            if (result.Toxicity < 0) result.Toxicity = 0;
            if (result.Toxicity > 100) result.Toxicity = 100;

            return result;
        }
    }
}
