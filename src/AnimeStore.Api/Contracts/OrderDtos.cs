namespace AnimeStore.Api.Contracts;

public record CreateOrderItem(int ProductId, int Quantity);

public record CreateOrderRequest(
    string CustomerName,
    string Phone,
    string? Email,
    string Address,
    string? Note,
    IReadOnlyList<CreateOrderItem> Items);

public record OrderItemDto(string ProductName, decimal UnitPrice, int Quantity, decimal LineTotal);

public record OrderDto(
    string Code,
    string CustomerName,
    string Phone,
    string? Email,
    string Address,
    string? Note,
    decimal Total,
    string Status,
    DateTimeOffset CreatedAt,
    IReadOnlyList<OrderItemDto> Items);

public record MyOrderSummaryDto(
    string Code,
    decimal Total,
    string Status,
    DateTimeOffset CreatedAt,
    int ItemCount);
