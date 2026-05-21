using ClosedXML.Excel;
using PersonalFinanceRagPro.Models;

namespace PersonalFinanceRagPro.Services;

public sealed class ExcelFinanceReader : IExcelFinanceReader
{
    public IReadOnlyList<FinanceTransaction> ReadTransactions(string filePath)
    {
        using var workbook = new XLWorkbook(filePath);
        var ws = workbook.Worksheet("Transactions");
        var rows = ws.RangeUsed()!.RowsUsed().Skip(1);

        return rows.Select(r => new FinanceTransaction(
            r.Cell(1).GetDateTime(),
            r.Cell(2).GetString(),
            r.Cell(3).GetString(),
            r.Cell(4).GetString(),
            r.Cell(5).GetString(),
            r.Cell(6).GetValue<decimal>(),
            r.Cell(7).GetString(),
            r.Cell(8).GetString()
        )).ToList();
    }
}
