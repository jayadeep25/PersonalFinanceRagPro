using Microsoft.AspNetCore.Mvc;
using PersonalFinanceRagPro.Models;
using PersonalFinanceRagPro.Services;

namespace PersonalFinanceRagPro.Controllers;

public sealed class FinanceController(IFinanceRagService rag, ILogger<FinanceController> logger) : Controller
{
    [HttpGet]
    public IActionResult Index() => View();

    [HttpPost]
    public async Task<IActionResult> Ask([FromBody] ChatRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
            return BadRequest("Message is required.");

        logger.LogInformation("Finance chat request submitted.");
        var response = await rag.AskAsync(request.Message, ct);
        return Json(response);
    }
}
