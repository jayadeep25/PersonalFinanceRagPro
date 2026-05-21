namespace PersonalFinanceRagPro.Services;

public interface IOpenAiClient
{
    Task<string> AskAsync(string systemPrompt, string userPrompt, CancellationToken ct = default);
}
