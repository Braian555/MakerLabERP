using FluentValidation;
using MakerLabERP.Api.Common.Data;
using MediatR;

namespace MakerLabERP.Api.Features.Inventory;

public static class CreateFilament
{
    public record Command(string Name, string Color, string MaterialType, decimal WeightInGrams, decimal CostPerGram) : IRequest<Guid>;

    public class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Color).NotEmpty().MaximumLength(50);
            RuleFor(x => x.MaterialType).NotEmpty().MaximumLength(50);
            RuleFor(x => x.WeightInGrams).GreaterThan(0);
            RuleFor(x => x.CostPerGram).GreaterThan(0);
        }
    }

    public class Handler : IRequestHandler<Command, Guid>
    {
        private readonly AppDbContext _context;

        public Handler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Guid> Handle(Command request, CancellationToken cancellationToken)
        {
            var filament = new Filament(
                request.Name, 
                request.Color, 
                request.MaterialType, 
                request.WeightInGrams, 
                request.CostPerGram);
            
            _context.Set<Filament>().Add(filament);
            await _context.SaveChangesAsync(cancellationToken);

            return filament.Id;
        }
    }

    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/inventory/filaments", async (Command command, IMediator mediator) =>
        {
            var id = await mediator.Send(command);
            return Results.Created($"/api/inventory/filaments/{id}", new { Id = id });
        })
        .WithTags("Inventory")
        .WithName("CreateFilament");
    }
}