using ABCRetail.Project1.Data;
using ABCRetail.Project1.Services.AzureStorage;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ABCRetail.Project1.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly CustomerTableService _customers;
    private readonly ProductTableService _products;

    public HomeController(
        ApplicationDbContext db,
        CustomerTableService customers,
        ProductTableService products)
    {
        _db = db;
        _customers = customers;
        _products = products;
    }

    public async Task<IActionResult> Index(
        CancellationToken cancellationToken)
    {
        var customers = await _customers.GetAllAsync(
            cancellationToken);

        var products = await _products.GetAllAsync(
            cancellationToken);

        var orders = await _db.Orders
            .AsNoTracking()
            .OrderByDescending(x => x.OrderDate)
            .Take(5)
            .ToListAsync(cancellationToken);

        ViewBag.CustomerCount = customers.Count;
        ViewBag.ProductCount = products.Count;
        ViewBag.OrderCount = await _db.Orders.CountAsync(
            cancellationToken);

        ViewBag.InventoryTransactions =
            await _db.InventoryTransactions.CountAsync(
                cancellationToken);

        ViewBag.RecentOrders = orders;

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public IActionResult Error()
    {
        return View();
    }
}
