using ABCRetail.Project1.Models;
using ABCRetail.Project1.Services.AzureStorage;
using Microsoft.AspNetCore.Mvc;

namespace ABCRetail.Project1.Controllers;

public class ProductsController : Controller
{
    private readonly ProductTableService _productService;

    public ProductsController(ProductTableService productService)
    {
        _productService = productService;
    }

    public async Task<IActionResult> Index(
        CancellationToken cancellationToken)
    {
        var products = await _productService.GetAllAsync(
            cancellationToken);

        return View(products);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        Product product,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(product);

        product.PartitionKey = "Products";
        product.RowKey = Guid.NewGuid().ToString();

        await _productService.CreateAsync(
            product,
            cancellationToken);

        return RedirectToAction(nameof(Index));
    }
}
