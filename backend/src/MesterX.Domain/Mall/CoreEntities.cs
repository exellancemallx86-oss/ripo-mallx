using System.ComponentModel.DataAnnotations;

namespace MesterX.Domain.Entities.Core;

public class Tenant
{
    [Key] public Guid Id { get; set; } = Guid.NewGuid();
    [Required, MaxLength(200)] public string Name { get; set; } = string.Empty;
    public string? NameAr { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; } = false;
    public string? LogoUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public class Product
{
    [Key] public Guid Id { get; set; } = Guid.NewGuid();
    [Required] public Guid TenantId { get; set; }
    [Required, MaxLength(200)] public string Name { get; set; } = string.Empty;
    public string? NameAr { get; set; }
    public string? Sku { get; set; }
    public string? Barcode { get; set; }
    public decimal Price { get; set; }
    public decimal SalePrice { get; set; }
    public decimal CostPrice { get; set; }
    public int MinStockLevel { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; } = false;
    public int StockItems { get; set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public virtual Tenant? Tenant { get; set; }
}

public class SubscriptionPlan
{
    [Key] public Guid Id { get; set; } = Guid.NewGuid();
    [Required, MaxLength(100)] public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int DurationDays { get; set; }
}

public class StoreSubscriptionEntity
{
    [Key] public Guid Id { get; set; } = Guid.NewGuid();
    [Required] public Guid StoreId { get; set; }
    [Required] public Guid MallId { get; set; }
    [Required] public Guid PlanId { get; set; }
    public DateTime StartsAt { get; set; }
    public DateTime EndsAt { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
