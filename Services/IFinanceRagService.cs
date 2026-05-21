using PersonalFinanceRagPro.Models;

namespace PersonalFinanceRagPro.Services;

public interface IFinanceRagService
{
    Task<ChatResponse> AskAsync(string message, CancellationToken ct = default);
}
