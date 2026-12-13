using LinqToDB.Async;
using MiniShop.Extensions;
using MiniShop.Features.Customers.Dto;
using MiniShop.Generated;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDatabase(builder.Configuration);

var app = builder.Build();

app.MapGet("/", () => Results.Ok("MiniShop API is running."));

app.MapGet("/api/customers/count", async (MiniShopDb db, CancellationToken token) =>
{
    var count = await db.Customers.CountAsync(token);
    return Results.Ok(count);
});

app.MapGet("/api/customers/{id:int}", async (int id, MiniShopDb db, CancellationToken token) =>
{
    var customer = await db.Customers
        .Where(c => c.Id == id)
        .Select(c => new CustomerDto(
            Id: c.Id,
            Name: c.Name,
            Email: c.Email,
            OrdersCount: c.Orders.Count()))
        .FirstOrDefaultAsync(token);

    return customer is null
        ? Results.NotFound()
        : Results.Ok(customer);
});

app.Run();
