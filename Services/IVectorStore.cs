using PersonalFinanceRagPro.Models;

namespace PersonalFinanceRagPro.Services;

public interface IVectorStore
{
    void Load(IReadOnlyList<FinanceTransaction> rows);
    IReadOnlyList<FinanceTransaction> Search(string query, int topK);
    IReadOnlyList<CategoryTotal> GetCategoryTotals(string? category = null);
}
