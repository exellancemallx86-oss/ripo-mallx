using MesterX.Domain.Entities.Mall;
using MesterX.Domain.Entities.Payment;
using MesterX.Domain.Entities.Phase3;
using MesterX.Domain.Entities.Phase4;
using Microsoft.EntityFrameworkCore;

namespace MesterX.Infrastructure.Data;

public partial class MesterXDbContext
{
    // DB Sets are now in MesterXDbContext.cs
}

public static class MallXModelBuilderExtension
{
    public static ModelBuilder ConfigureMallXEntities(this ModelBuilder mb)
    {
        mb.Entity<Mall>(e =>
        {
            e.ToTable("malls");
            e.HasKey(x => x.Id);
        });

        mb.Entity<MallCustomer>(e =>
        {
            e.ToTable("mall_customers");
            e.HasKey(x => x.Id);
        });

        mb.Entity<MallOrder>(e =>
        {
            e.ToTable("mall_orders");
            e.HasKey(x => x.Id);
        });

        mb.Entity<StoreOrder>(e =>
        {
            e.ToTable("store_orders");
            e.HasKey(x => x.Id);
        });

        mb.Entity<Cart>(e =>
        {
            e.ToTable("carts");
            e.HasKey(x => x.Id);
        });

        mb.Entity<CartItem>(e =>
        {
            e.ToTable("cart_items");
            e.HasKey(x => x.Id);
        });

        return mb;
    }
}
