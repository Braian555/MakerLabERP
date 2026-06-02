using FluentValidation;
using MakerLabERP.Api.Common.Data;
using MakerLabERP.Api.Features.Inventory;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace MakerLabERP.Api.Features.PrintJobs;

public static class CreatePrintJob
{

    public record Command(
        string Title, 
        Guid FilamentId, 
        decimal WeightUsedInGrams, 
        int DurationInMinutes, 
        decimal MachineHourlyRate) : IRequest<IResult>;

    public class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
            RuleFor(x => x.FilamentId).NotEmpty();
            RuleFor(x => x.WeightUsedInGrams).GreaterThan(0);
            RuleFor(x => x.DurationInMinutes).GreaterThan(0);
            RuleFor(x => x.MachineHourlyRate).GreaterThanOrEqualTo(0);
        }
    }

    public class Handler : IRequestHandler<Command, IResult>
    {
        private readonly AppDbContext _context;

        public Handler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IResult> Handle(Command request, CancellationToken cancellationToken)
        {
        
            var filament = await _context.Set<Filament>()
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.Id == request.FilamentId, cancellationToken);

            if (filament is null)
            {
                return Results.NotFound(new { Message = "Filamento não encontrado no sistema." });
            }

            var duration = TimeSpan.FromMinutes(request.DurationInMinutes);
   
            var printJob = new PrintJob(
                request.Title,
                request.FilamentId,
                request.WeightUsedInGrams,
                duration,
                request.MachineHourlyRate,
                filament.CostPerGram);

            _context.Set<PrintJob>().Add(printJob);
            await _context.SaveChangesAsync(cancellationToken);
        
            return Results.Created($"/api/printjobs/{printJob.Id}", new { 
                Id = printJob.Id,
                TotalCost = printJob.TotalCost,
                MachineCost = printJob.MachineCost,
                FilamentCost = printJob.FilamentCost
            });
        }
    }

    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/printjobs", async (Command command, IMediator mediator) =>
        {        
            return await mediator.Send(command);
        })
        .WithTags("PrintJobs")
        .WithName("CreatePrintJob");
    }
}