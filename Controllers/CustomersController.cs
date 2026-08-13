using ABCRetail.Project1.Models;
using ABCRetail.Project1.Services.AzureStorage;
using Microsoft.AspNetCore.Mvc;

namespace ABCRetail.Project1.Controllers;

public class CustomersController : Controller
{
    private readonly CustomerTableService _customerService;

    public CustomersController(CustomerTableService customerService)
    {
        _customerService = customerService;
    }

    public async Task<IActionResult> Index(
        CancellationToken cancellationToken)
    {
        var customers = await _customerService.GetAllAsync(
            cancellationToken);

        return View(customers);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        Customer customer,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(customer);
        }

        customer.PartitionKey = "Customers";
        customer.RowKey = Guid.NewGuid().ToString();

        await _customerService.CreateAsync(
            customer,
            cancellationToken);

        return RedirectToAction(nameof(Index));
    }
}
