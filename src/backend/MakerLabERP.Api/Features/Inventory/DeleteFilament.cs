using MakerLabERP.Api.Common.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace MakerLabERP.Api.Features.Inventory;

public static class DeleteFilament
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/filaments/{id:guid}", async (Guid id, AppDbContext context) =>
        {
            var filament = await context.Set<Filament>().FindAsync(id);
            
            if (filament is null)
            {
                return Results.NotFound();
            }

            context.Set<Filament>().Remove(filament);
            await context.SaveChangesAsync();

            return Results.NoContent();
        })
        .WithName("DeleteFilament")
        .WithTags("Filaments");
    }
}