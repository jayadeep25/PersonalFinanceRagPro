using PersonalFinanceRagPro.Models;

namespace PersonalFinanceRagPro.Services;

public sealed class InMemoryVectorStore : IVectorStore
{
    private List<FinanceTransaction> _rows = [];

    public void Load(IReadOnlyList<FinanceTransaction> rows) => _rows = rows.ToList();

    // Simple lexical retrieval for local demo. Replace with embedding similarity store later.
    public IReadOnlyList<FinanceTransaction> Search(string query, int topK)
    {
        var terms = query.ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return _rows
            .Select(r => new { Row = r, Score = terms.Count(t => r.ToSearchText().ToLowerInvariant().Contains(t)) })
            .OrderByDescending(x => x.Score)
            .ThenByDescending(x => x.Row.Amount)
            .Take(topK)
            .Select(x => x.Row)
            .ToList();
    }

    public IReadOnlyList<CategoryTotal> GetCategoryTotals(string? category = null)
    {
        var rows = _rows.Where(x => x.Type.Equals("Expense", StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(category))
            rows = rows.Where(x => x.Category.Contains(category, StringComparison.OrdinalIgnoreCase));

        return rows.GroupBy(x => x.Category)
            .Select(g => new CategoryTotal(g.Key, g.Sum(x => x.Amount)))
            .OrderByDescending(x => x.Total)
            .ToList();
    }
}
