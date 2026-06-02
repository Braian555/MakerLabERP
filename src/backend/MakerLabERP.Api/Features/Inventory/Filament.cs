using MakerLabERP.Api.Common.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MakerLabERP.Api.Features.Inventory;

public class Filament : ISoftDeletable
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Color { get; private set; } = string.Empty;
    public string MaterialType { get; private set; } = string.Empty;
    public decimal WeightInGrams { get; private set; }
    public decimal CostPerGram { get; private set; }
    public bool IsDeleted { get; set; }

#pragma warning disable CS8618
    private Filament() { } 
#pragma warning restore CS8618

    public Filament(string name, string color, string materialType, decimal weightInGrams, decimal costPerGram)
    {
        Id = Guid.NewGuid();
        Name = name;
        Color = color;
        MaterialType = materialType;
        WeightInGrams = weightInGrams;
        CostPerGram = costPerGram;
        IsDeleted = false;
    }
}

public class FilamentConfiguration : IEntityTypeConfiguration<Filament>
{
    public void Configure(EntityTypeBuilder<Filament> builder)
    {
        builder.ToTable("Filaments");
        builder.HasKey(f => f.Id);
        builder.Property(f => f.Name).IsRequired().HasMaxLength(100);
        builder.Property(f => f.Color).IsRequired().HasMaxLength(50);
        builder.Property(f => f.MaterialType).IsRequired().HasMaxLength(50);
        
        builder.Property(f => f.CostPerGram).HasPrecision(10, 4); 
        
        builder.HasIndex(f => f.MaterialType);

        builder.HasQueryFilter(f => !f.IsDeleted);
    }
}