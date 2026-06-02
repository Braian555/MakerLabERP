using FluentValidation;
using MakerLabERP.Api.Common.Data;
using MediatR;

namespace MakerLabERP.Api.Features.ProductionOrders;

public static class CreateProductionOrder
{
    public record Command(
        string ClientName,
        string Description,
        DateTime ExpectedDeliveryDate,
        decimal TotalAmount) : IRequest<IResult>;

    public class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(x => x.ClientName).NotEmpty().MaximumLength(150);
            RuleFor(x => x.Description).MaximumLength(500);
            RuleFor(x => x.TotalAmount).GreaterThanOrEqualTo(0);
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
            var productionOrder = new ProductionOrder(
                request.ClientName,
                request.Description,
                request.ExpectedDeliveryDate,
                request.TotalAmount);

            _context.Set<ProductionOrder>().Add(productionOrder);
            await _context.SaveChangesAsync(cancellationToken);

            return Results.Created($"/api/productionorders/{productionOrder.Id}", new
            {
                Id = productionOrder.Id,
                Status = productionOrder.Status
            });
        }
    }

    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/productionorders", async (Command command, IMediator mediator) =>
        {
            return await mediator.Send(command);
        })
        .WithTags("ProductionOrders")
        .WithName("CreateProductionOrder");
    }
}