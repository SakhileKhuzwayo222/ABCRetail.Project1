using InventoryTransactionEntity = ABCRetail.Project1.Data.Entities.InventoryTransaction;
using OrderEntity = ABCRetail.Project1.Data.Entities.Order;
using OrderItemEntity = ABCRetail.Project1.Data.Entities.OrderItem;
using ABCRetail.Project1.Models;
using ABCRetail.Project1.Services.AzureStorage;
using Microsoft.EntityFrameworkCore;

namespace ABCRetail.Project1.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(
        IServiceProvider services,
        CancellationToken cancellationToken = default)
    {
        var customerService =
            services.GetRequiredService<CustomerTableService>();

        var productService =
            services.GetRequiredService<ProductTableService>();

        var db =
            services.GetRequiredService<ApplicationDbContext>();

        await customerService.EnsureTableAsync(cancellationToken);
        await productService.EnsureTableAsync(cancellationToken);

        var customers =
            await customerService.GetAllAsync(cancellationToken);

        if (customers.Count == 0)
        {
            customers = await SeedCustomersAsync(
                customerService,
                cancellationToken);
        }

        var products =
            await productService.GetAllAsync(cancellationToken);

        if (products.Count == 0)
        {
            products = await SeedProductsAsync(
                productService,
                cancellationToken);
        }

        if (!await db.Orders.AnyAsync(cancellationToken))
        {
            await SeedOrdersAsync(
                db,
                customers,
                products,
                cancellationToken);
        }

        if (!await db.InventoryTransactions.AnyAsync(cancellationToken))
        {
            await SeedInventoryTransactionsAsync(
                db,
                products,
                cancellationToken);
        }
    }

    private static async Task<List<Customer>> SeedCustomersAsync(
        CustomerTableService service,
        CancellationToken cancellationToken)
    {
        var firstNames = new[]
        {
            "Thabo", "Lerato", "Sipho", "Nomsa", "Mandla",
            "Ayanda", "Zanele", "Sibusiso", "Nandi", "Bongani",
            "Karabo", "Precious", "Themba", "Lindiwe", "Mpho",
            "Kagiso", "Busisiwe", "Andile", "Nokuthula", "Dumisani",
            "Ntokozo", "Khanyisile", "Siyabonga", "Phindile", "Vusi"
        };

        var lastNames = new[]
        {
            "Dlamini", "Mkhize", "Nkosi", "Ndlovu", "Zulu",
            "Khumalo", "Mthembu", "Cele", "Naidoo", "Pillay",
            "Molefe", "Mokoena", "Mabena", "Mahlangu", "Sithole",
            "Ngcobo", "Buthelezi", "Hadebe", "Mbatha", "Radebe",
            "Mthethwa", "Zungu", "Shabalala", "Vilakazi", "Msimang"
        };

        var customers = new List<Customer>();

        for (var i = 0; i < firstNames.Length; i++)
        {
            var firstName = firstNames[i];
            var lastName = lastNames[i];

            var customer = new Customer
            {
                PartitionKey = "Customers",
                RowKey = Guid.NewGuid().ToString(),
                FirstName = firstName,
                LastName = lastName,
                Email =
                    $"{firstName.ToLowerInvariant()}.{lastName.ToLowerInvariant()}@example.com",
                PhoneNumber =
                    $"+27 82 {100 + i:D3} {1000 + i:D4}",
                Address =
                    $"{10 + i} Main Street, Durban, KwaZulu-Natal"
            };

            await service.CreateAsync(
                customer,
                cancellationToken);

            customers.Add(customer);
        }

        return customers;
    }

    private static async Task<List<Product>> SeedProductsAsync(
        ProductTableService service,
        CancellationToken cancellationToken)
    {
        var productDefinitions = new[]
        {
            ("Wireless Headphones", "Premium wireless headphones", 1299.99m, 45),
            ("Bluetooth Speaker", "Portable Bluetooth speaker", 899.99m, 32),
            ("USB-C Charger", "65W fast USB-C charger", 499.99m, 75),
            ("Mechanical Keyboard", "RGB mechanical keyboard", 1599.99m, 28),
            ("Wireless Mouse", "Ergonomic wireless mouse", 699.99m, 54),
            ("Laptop Stand", "Adjustable aluminium laptop stand", 799.99m, 36),
            ("Webcam HD", "1080p USB webcam", 1099.99m, 22),
            ("USB-C Hub", "7-in-1 USB-C hub", 899.99m, 41),
            ("Power Bank", "20000mAh fast charging power bank", 749.99m, 63),
            ("Smart Watch", "Fitness and notifications smartwatch", 2199.99m, 18),
            ("Gaming Mouse", "High precision gaming mouse", 1199.99m, 31),
            ("Gaming Headset", "Surround sound gaming headset", 1799.99m, 25),
            ("Monitor 24 Inch", "Full HD 24-inch monitor", 2499.99m, 16),
            ("Monitor 27 Inch", "QHD 27-inch monitor", 3999.99m, 12),
            ("Laptop Backpack", "Water-resistant laptop backpack", 899.99m, 39),
            ("HDMI Cable", "High-speed HDMI 2.1 cable", 349.99m, 84),
            ("Ethernet Cable", "Cat6 network cable", 199.99m, 120),
            ("Desk Mat", "Large premium desk mat", 399.99m, 57),
            ("Phone Stand", "Adjustable desktop phone stand", 299.99m, 68),
            ("Smart Plug", "Wi-Fi enabled smart plug", 349.99m, 46)
        };

        var products = new List<Product>();

        foreach (var definition in productDefinitions)
        {
            var product = new Product
            {
                PartitionKey = "Products",
                RowKey = Guid.NewGuid().ToString(),
                Name = definition.Item1,
                Description = definition.Item2,
                Price = definition.Item3,
                StockQuantity = definition.Item4,
                ImageName = string.Empty,
                ImageUrl = string.Empty
            };

            await service.CreateAsync(
                product,
                cancellationToken);

            products.Add(product);
        }

        return products;
    }

    private static async Task SeedOrdersAsync(
        ApplicationDbContext db,
        List<Customer> customers,
        List<Product> products,
        CancellationToken cancellationToken)
    {
        var random = new Random(42);

        for (var i = 1; i <= 30; i++)
        {
            var customer =
                customers[random.Next(customers.Count)];

            var order = new OrderEntity
            {
                OrderNumber = $"ORD-2026-{i:D5}",
                CustomerId = customer.RowKey,
                OrderDate =
                    DateTime.UtcNow.AddDays(-random.Next(0, 45)),
                Status =
                    i % 7 == 0
                        ? "Cancelled"
                        : i % 4 == 0
                            ? "Completed"
                            : "Pending"
            };

            var itemCount = random.Next(1, 4);

            for (var j = 0; j < itemCount; j++)
            {
                var product =
                    products[random.Next(products.Count)];

                var quantity = random.Next(1, 4);

                order.Items.Add(
                    new OrderItemEntity
                    {
                        ProductId = product.RowKey,
                        Quantity = quantity,
                        UnitPrice = product.Price,
                        LineTotal =
                            product.Price * quantity
                    });
            }

            order.TotalAmount =
                order.Items.Sum(i => i.LineTotal);

            db.Orders.Add(order);
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    private static async Task SeedInventoryTransactionsAsync(
        ApplicationDbContext db,
        List<Product> products,
        CancellationToken cancellationToken)
    {
        var random = new Random(99);

        foreach (var product in products)
        {
            db.InventoryTransactions.Add(
                new InventoryTransactionEntity
                {
                    ProductId = product.RowKey,
                    QuantityChange = random.Next(5, 31),
                    TransactionType = "Stock Received",
                    ReferenceNumber =
                        $"GRN-{random.Next(10000, 99999)}",
                    TransactionDate =
                        DateTime.UtcNow.AddDays(
                            -random.Next(1, 30)),
                    Status = "Completed"
                });
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}
