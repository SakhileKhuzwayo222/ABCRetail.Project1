using ABCRetail.Project1.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace ABCRetail.Project1.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    public DbSet<InventoryTransaction> InventoryTransactions =>
        Set<InventoryTransaction>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Order>()
            .HasMany(o => o.Items)
            .WithOne(i => i.Order)
            .HasForeignKey(i => i.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrderItem>()
            .Property(i => i.UnitPrice)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<OrderItem>()
            .Property(i => i.LineTotal)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<Order>()
            .Property(o => o.TotalAmount)
            .HasColumnType("decimal(18,2)");

        modelBuilder.Entity<InventoryTransaction>()
            .Property(i => i.QuantityChange)
            .IsRequired();

        modelBuilder.Entity<InventoryTransaction>()
            .Property(i => i.TransactionType)
            .HasMaxLength(100);

        modelBuilder.Entity<InventoryTransaction>()
            .Property(i => i.ReferenceNumber)
            .HasMaxLength(100);

        modelBuilder.Entity<InventoryTransaction>()
            .Property(i => i.Status)
            .HasMaxLength(50);
    }
}
