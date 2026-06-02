using MakerLabERP.Api.Common.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MakerLabERP.Api.Features.ProductionOrders;

public class ProductionOrder : ISoftDeletable
{
    public Guid Id { get; private set; }
    public string ClientName { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public DateTime ExpectedDeliveryDate { get; private set; }
    public decimal TotalAmount { get; private set; }
    public string Status { get; private set; } = string.Empty;
    public bool IsDeleted { get; set; }

#pragma warning disable CS8618
    private ProductionOrder() { }
#pragma warning restore CS8618

    public ProductionOrder(string clientName, string description, DateTime expectedDeliveryDate, decimal totalAmount)
    {
        Id = Guid.NewGuid();
        ClientName = clientName;
        Description = description;
        ExpectedDeliveryDate = expectedDeliveryDate;
        TotalAmount = totalAmount;
        Status = "Pending";
        IsDeleted = false;
    }
}

public class ProductionOrderConfiguration : IEntityTypeConfiguration<ProductionOrder>
{
    public void Configure(EntityTypeBuilder<ProductionOrder> builder)
    {
        builder.ToTable("ProductionOrders");
        builder.HasKey(o => o.Id);
        
        builder.Property(o => o.ClientName).IsRequired().HasMaxLength(150);
        builder.Property(o => o.Description).HasMaxLength(500);
        builder.Property(o => o.Status).IsRequired().HasMaxLength(50);
        builder.Property(o => o.TotalAmount).HasPrecision(10, 4);

        builder.HasQueryFilter(o => !o.IsDeleted);
    }
}