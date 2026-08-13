using ABCRetail.Project1.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ABCRetail.Project1.Controllers;

public class InventoryController : Controller
{
    private readonly ApplicationDbContext _db;

    public InventoryController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(
        CancellationToken cancellationToken)
    {
        var transactions = await _db.InventoryTransactions
            .OrderByDescending(x => x.TransactionDate)
            .ToListAsync(cancellationToken);

        return View(transactions);
    }
}
