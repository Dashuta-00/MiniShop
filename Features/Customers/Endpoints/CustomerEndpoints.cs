using LinqToDB.Async;
using Microsoft.AspNetCore.Http.HttpResults;
using MiniShop.Features.Customers.Dto;
using MiniShop.Generated;

namespace MiniShop.Features.Customers.Endpoints;

public static class CustomerEndpoints
{
    extension(IEndpointRouteBuilder routeBuilder)
    {
        public IEndpointRouteBuilder MapCustomersEndpoints()
        {
            var group = routeBuilder.MapGroup("/api/customers")
                .WithTags("Customers");

            group.MapGet("/count", GetCustomerCount);
            group.MapGet("/{id:int}", GetCustomerById);

            return routeBuilder;
        }

        public static async Task<Ok<int>> GetCustomerCount(
            MiniShopDb db,
            CancellationToken ct)
        {
            var customerCount = await db.Customers.CountAsync(ct);
            return TypedResults.Ok(customerCount);
        }

        private static async Task<Results<Ok<CustomerDto>, NotFound>> GetCustomerById (
        int id,
        MiniShopDb db,
        CancellationToken ct)
        {
            var customer = await db.Customers
                .Where(c => c.Id == id)
                .Select(c => new CustomerDto(
                    Id: c.Id,
                    Name: c.Name,
                    Email: c.Email,
                    OrdersCount: c.Orders.Count()))
                .SingleOrDefaultAsync(ct);

            return customer is null
                ? TypedResults.NotFound()
                : TypedResults.Ok(customer);
        }
    }
}