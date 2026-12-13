namespace MiniShop.Features.Customers.Dto;

public sealed record CustomerDto(
    int Id,
    string Name,
    string Email,
    int OrdersCount);