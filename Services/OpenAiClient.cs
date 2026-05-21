using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace PersonalFinanceRagPro.Services;

public sealed class OpenAiClient(HttpClient http, IConfiguration config, ILogger<OpenAiClient> logger) : IOpenAiClient
{
    private readonly string _apiKey = config["OpenAI:ApiKey"] ?? throw new InvalidOperationException("OpenAI:ApiKey missing");
    private readonly string _chatModel = config["OpenAI:ChatModel"] ?? "gpt-4.1-mini";
    private readonly string _embeddingModel = config["OpenAI:EmbeddingModel"] ?? "text-embedding-3-small";

    public async Task<string> AskAsync(string systemPrompt, string userPrompt, CancellationToken ct = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/responses");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
        request.Content = new StringContent(JsonSerializer.Serialize(new
        {
            model = _chatModel,
            input = new object[]
            {
                new { role = "developer", content = systemPrompt },
                new { role = "user", content = userPrompt }
            }
        }), Encoding.UTF8, "application/json");

        using var response = await http.SendAsync(request, ct);
        var json = await response.Content.ReadAsStringAsync(ct);
        if (!response.IsSuccessStatusCode)
        {
            logger.LogError("OpenAI Responses API failed: {Status} {Body}", response.StatusCode, json);
            throw new InvalidOperationException("OpenAI request failed. Check API key, model, and billing.");
        }

        using var doc = JsonDocument.Parse(json);        
        var output = ExtractOutputText(json);
        return output;
    }

    private static string ExtractOutputText(string json)
    {
        using var doc = JsonDocument.Parse(json);

        var output = doc.RootElement.GetProperty("output");

        foreach (var item in output.EnumerateArray())
        {
            if (item.GetProperty("type").GetString() == "message")
            {
                foreach (var content in item.GetProperty("content").EnumerateArray())
                {
                    if (content.GetProperty("type").GetString() == "output_text")
                    {
                        return content.GetProperty("text").GetString() ?? "";
                    }
                }
            }
        }

        return "No text response returned.";
    }
}
