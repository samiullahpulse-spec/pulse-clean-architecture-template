using MyProject.Domain.Common;
using MyProject.Domain.Enums;
using MyProject.Domain.Events;

namespace MyProject.Domain.Entities;

/// <summary>
/// Sample aggregate. State changes only through methods, so invariants are always enforced
/// no matter which handler (or test) manipulates the entity.
/// </summary>
public sealed class Product : AuditableEntity, ISoftDelete
{
    public const int NameMaxLength = 200;
    public const int DescriptionMaxLength = 2000;
    public const int SkuMaxLength = 64;

    // Required by EF Core for materialization.
    private Product()
    {
    }

    public string Name { get; private set; } = string.Empty;

    public string? Description { get; private set; }

    /// <summary>Stock keeping unit. Unique, stored upper-case.</summary>
    public string Sku { get; private set; } = string.Empty;

    public decimal Price { get; private set; }

    public int StockQuantity { get; private set; }

    public ProductStatus Status { get; private set; }

    public bool IsDeleted { get; private set; }

    public DateTime? DeletedAt { get; private set; }

    public string? DeletedBy { get; private set; }

    public static Product Create(string name, string? description, string sku, decimal price, int stockQuantity)
    {
        var product = new Product
        {
            Sku = NormalizeSku(sku),
            Status = ProductStatus.Active,
        };

        product.SetDetails(name, description, price, stockQuantity);
        product.AddDomainEvent(new ProductCreatedEvent(product.Id, product.Sku));

        return product;
    }

    public void Update(string name, string? description, decimal price, int stockQuantity, ProductStatus status)
    {
        if (!Enum.IsDefined(status))
        {
            throw new DomainException($"Unknown product status '{status}'.");
        }

        SetDetails(name, description, price, stockQuantity);
        Status = status;
    }

    /// <summary>Single source of truth for SKU normalization (also used for uniqueness checks).</summary>
    public static string NormalizeSku(string sku)
    {
        if (string.IsNullOrWhiteSpace(sku))
        {
            throw new DomainException("Product SKU is required.");
        }

        return sku.Trim().ToUpperInvariant();
    }

    public void MarkAsDeleted(DateTime deletedAt, string? deletedBy)
    {
        IsDeleted = true;
        DeletedAt = deletedAt;
        DeletedBy = deletedBy;
    }

    public void Restore()
    {
        IsDeleted = false;
        DeletedAt = null;
        DeletedBy = null;
    }

    private void SetDetails(string name, string? description, decimal price, int stockQuantity)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Product name is required.");
        }

        if (price < 0)
        {
            throw new DomainException("Product price cannot be negative.");
        }

        if (stockQuantity < 0)
        {
            throw new DomainException("Stock quantity cannot be negative.");
        }

        Name = name.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        Price = price;
        StockQuantity = stockQuantity;
    }
}
