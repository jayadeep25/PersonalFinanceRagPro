using PersonalFinanceRagPro.Services;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File("Logs/personal-finance-rag-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient<IOpenAiClient, OpenAiClient>();
builder.Services.AddSingleton<IExcelFinanceReader, ExcelFinanceReader>();
builder.Services.AddSingleton<IVectorStore, InMemoryVectorStore>();
builder.Services.AddScoped<IFinanceRagService, FinanceRagService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute(name: "default", pattern: "{controller=Finance}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope())
{
    var store = scope.ServiceProvider.GetRequiredService<IVectorStore>();
    var reader = scope.ServiceProvider.GetRequiredService<IExcelFinanceReader>();
    var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    var path = config["FinanceRag:ExcelPath"]!;
    var rows = reader.ReadTransactions(path);
    store.Load(rows);
    logger.LogInformation("Loaded {Count} finance rows from {Path}", rows.Count, path);
}

app.Run();
