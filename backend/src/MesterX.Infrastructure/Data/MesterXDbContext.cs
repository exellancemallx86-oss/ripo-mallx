using Microsoft.EntityFrameworkCore;
using MesterX.Domain.Entities.Mall;
using MesterX.Domain.Entities.Payment;
using MesterX.Domain.Entities.Phase3;
using MesterX.Domain.Entities.Phase4;
using MesterX.Domain.Entities.Core;

namespace MesterX.Infrastructure.Data;

public partial class MesterXDbContext : DbContext
{
    public MesterXDbContext(DbContextOptions<MesterXDbContext> options) : base(options)
    {
    }

    public DbSet<Mall> Malls { get; set; } = null!;
    public DbSet<MallCustomer> MallCustomers { get; set; } = null!;
    public DbSet<MallOrder> MallOrders { get; set; } = null!;
    public DbSet<StoreOrder> StoreOrders { get; set; } = null!;
    public DbSet<Cart> Carts { get; set; } = null!;
    public DbSet<CartItem> CartItems { get; set; } = null!;
    public DbSet<Tenant> Tenants { get; set; } = null!;
    public DbSet<Product> Products { get; set; } = null!;
    public DbSet<SubscriptionPlan> SubscriptionPlans { get; set; } = null!;
    public DbSet<StoreSubscriptionEntity> StoreSubscriptions { get; set; } = null!;
    public DbSet<LoyaltyAccount> LoyaltyAccounts { get; set; } = null!;
    public DbSet<PointsTransaction> PointsTransactions { get; set; } = null!;
    public DbSet<FlashSale> FlashSales { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ConfigureMallXEntities();
    }
}
