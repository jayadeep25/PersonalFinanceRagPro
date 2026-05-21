namespace PersonalFinanceRagPro.Models;

public sealed record FinanceTransaction(
    DateTime Date,
    string Description,
    string Category,
    string Merchant,
    string Type,
    decimal Amount,
    string PaymentMethod,
    string Notes)
{
    public string ToSearchText() =>
        $"Date: {Date:yyyy-MM-dd}; Description: {Description}; Category: {Category}; Merchant: {Merchant}; Type: {Type}; Amount: {Amount:C}; Payment: {PaymentMethod}; Notes: {Notes}";
}
