using MakerLabERP.Api.Common.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace MakerLabERP.Api.Features.Inventory;

public static class GetFilaments
{
    public static void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/filaments", async (AppDbContext context) =>
        {
            var filaments = await context.Set<Filament>().ToListAsync();
            return Results.Ok(filaments);
        })
        .WithName("GetFilaments")
        .WithTags("Filaments");
    }
}