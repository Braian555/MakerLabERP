using MakerLabERP.Api.Common.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MakerLabERP.Api.Features.PrintJobs;

public class PrintJob : ISoftDeletable
{
    public Guid Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public Guid FilamentId { get; private set; }
    public decimal WeightUsedInGrams { get; private set; }
    public TimeSpan PrintDuration { get; private set; }
    public decimal MachineHourlyRate { get; private set; }
    public decimal FilamentCost { get; private set; }
    public decimal MachineCost { get; private set; }
    public decimal TotalCost { get; private set; }
    public bool IsDeleted { get; set; }

#pragma warning disable CS8618
    private PrintJob() { }
#pragma warning restore CS8618

    public PrintJob(
        string title, 
        Guid filamentId, 
        decimal weightUsedInGrams, 
        TimeSpan printDuration, 
        decimal machineHourlyRate, 
        decimal filamentCostPerGram)
    {
        Id = Guid.NewGuid();
        Title = title;
        FilamentId = filamentId;
        WeightUsedInGrams = weightUsedInGrams;
        PrintDuration = printDuration;
        MachineHourlyRate = machineHourlyRate;
        IsDeleted = false;

        CalculateCosts(filamentCostPerGram);
    }

    private void CalculateCosts(decimal filamentCostPerGram)
    {
        FilamentCost = WeightUsedInGrams * filamentCostPerGram;
        MachineCost = (decimal)PrintDuration.TotalHours * MachineHourlyRate;
        TotalCost = FilamentCost + MachineCost;
    }
}

public class PrintJobConfiguration : IEntityTypeConfiguration<PrintJob>
{
    public void Configure(EntityTypeBuilder<PrintJob> builder)
    {
        builder.ToTable("PrintJobs");
        builder.HasKey(p => p.Id);
        
        builder.Property(p => p.Title).IsRequired().HasMaxLength(200);

        builder.Property(p => p.WeightUsedInGrams).HasPrecision(10, 4);
        builder.Property(p => p.MachineHourlyRate).HasPrecision(10, 4);
        builder.Property(p => p.FilamentCost).HasPrecision(10, 4);
        builder.Property(p => p.MachineCost).HasPrecision(10, 4);
        builder.Property(p => p.TotalCost).HasPrecision(10, 4);
        
        builder.HasIndex(p => p.FilamentId);

        builder.HasQueryFilter(p => !p.IsDeleted);
    }
}