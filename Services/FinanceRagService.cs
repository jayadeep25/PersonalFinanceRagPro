using PersonalFinanceRagPro.Models;

namespace PersonalFinanceRagPro.Services;

public sealed class FinanceRagService(
    IVectorStore vectorStore,
    IOpenAiClient openAi,
    IConfiguration config,
    ILogger<FinanceRagService> logger) : IFinanceRagService
{
    public async Task<ChatResponse> AskAsync(string message, CancellationToken ct = default)
    {
        var topK = config.GetValue("FinanceRag:TopK", 8);
        var matches = vectorStore.Search(message, topK);
        var context = string.Join("\n", matches.Select((x, i) => $"[{i + 1}] {x.ToSearchText()}"));

        var system = "You are a personal finance assistant. Answer only from the provided Excel transaction context. " +
                     "When data is insufficient, say what is missing. Be concise and include useful totals when possible.";

        var prompt = $"User question: {message}\n\nRelevant Excel rows:\n{context}";
        logger.LogInformation("RAG query received: {Message}. Retrieved {Count} rows.", message, matches.Count);

        var answer = await openAi.AskAsync(system, prompt, ct);
        var wantsChart = message.Contains("chart", StringComparison.OrdinalIgnoreCase)
                      || message.Contains("pie", StringComparison.OrdinalIgnoreCase)
                      || message.Contains("category", StringComparison.OrdinalIgnoreCase);

        return new ChatResponse
        {
            Answer = answer,
            ShowPieChart = wantsChart,
            ChartTitle = "Expense by Category",
            ChartData = wantsChart ? vectorStore.GetCategoryTotals().ToList() : [],
            Sources = matches.Select(x => $"{x.Date:yyyy-MM-dd} | {x.Category} | {x.Merchant} | {x.Amount:C}").ToList()
        };
    }
}
