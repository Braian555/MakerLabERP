using FluentValidation;
using MakerLabERP.Api.Common.Data;
using MakerLabERP.Api.Features.Inventory;
using MakerLabERP.Api.Features.PrintJobs;
using MakerLabERP.Api.Features.ProductionOrders;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.CustomSchemaIds(type => type.DeclaringType is null ? type.Name : $"{type.DeclaringType.Name}_{type.Name}");
});
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

CreateFilament.MapEndpoint(app);
GetFilaments.MapEndpoint(app);
DeleteFilament.MapEndpoint(app);  

CreatePrintJob.MapEndpoint(app);
CreateProductionOrder.MapEndpoint(app);

app.Run();