namespace PersonalFinanceRagPro.Models;

public sealed class ChatResponse
{
    public string Answer { get; set; } = string.Empty;
    public bool ShowPieChart { get; set; }
    public string? ChartTitle { get; set; }
    public List<CategoryTotal> ChartData { get; set; } = [];
    public List<string> Sources { get; set; } = [];
}

public sealed record CategoryTotal(string Category, decimal Total);
