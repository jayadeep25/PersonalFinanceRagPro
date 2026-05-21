using PersonalFinanceRagPro.Models;

namespace PersonalFinanceRagPro.Services;

public interface IExcelFinanceReader
{
    IReadOnlyList<FinanceTransaction> ReadTransactions(string filePath);
}
