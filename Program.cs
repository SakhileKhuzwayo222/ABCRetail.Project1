using Azure.Identity;
using ABCRetail.Project1.Data;
using ABCRetail.Project1.Services.AzureStorage;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ============================================================
// Azure
// ============================================================

var azureStorageAccountName =
    builder.Configuration["AzureStorage:AccountName"]
    ?? throw new InvalidOperationException(
        "AzureStorage:AccountName is not configured.");

var credential = new AzureCliCredential();

builder.Services.AddSingleton(credential);

builder.Services.AddSingleton(
    new Azure.Data.Tables.TableServiceClient(
        new Uri(
            $"https://{azureStorageAccountName}.table.core.windows.net"),
        credential));

builder.Services.AddSingleton(
    new Azure.Storage.Blobs.BlobServiceClient(
        new Uri(
            $"https://{azureStorageAccountName}.blob.core.windows.net"),
        credential));

builder.Services.AddSingleton(
    new Azure.Storage.Queues.QueueServiceClient(
        new Uri(
            $"https://{azureStorageAccountName}.queue.core.windows.net"),
        credential));

builder.Services.AddSingleton(
    new Azure.Storage.Files.Shares.ShareServiceClient(
        new Uri(
            $"https://{azureStorageAccountName}.file.core.windows.net"),
        credential));

// ============================================================
// Azure Table Services
// ============================================================

builder.Services.AddSingleton<CustomerTableService>();
builder.Services.AddSingleton<ProductTableService>();

// ============================================================
// SQL Server / Entity Framework
// ============================================================

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString(
            "DefaultConnection")));

// ============================================================
// MVC
// ============================================================

builder.Services.AddControllersWithViews();

var app = builder.Build();

// ============================================================
// Startup
// ============================================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// HTTPS redirection can cause the
// "Failed to determine the https port" warning when
// only HTTP is configured locally.
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// ============================================================
// MVC Routes
// ============================================================

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// ============================================================
// Database / Azure Storage Seeding
// ============================================================

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    try
    {
        await DatabaseSeeder.SeedAsync(
            services);
    }
    catch (Exception ex)
    {
        var logger =
            services.GetRequiredService<
                ILogger<Program>>();

        logger.LogError(
            ex,
            "An error occurred while seeding the application data.");
    }
}

app.Run();
