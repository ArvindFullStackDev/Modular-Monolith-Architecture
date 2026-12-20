namespace ModularMonolith.Modules.Orders.Contracts;

public record OrderDto(
    Guid Id,
    string CustomerName,
    string CustomerEmail,
    string ShippingAddress,
    decimal TotalAmount,
    string Status,
    DateTime CreatedAt,
    List<OrderItemDto> Items);

public record OrderItemDto(
    Guid Id,
    Guid ProductId,
    string ProductName,
    decimal UnitPrice,
    int Quantity,
    decimal TotalPrice);

public record CreateOrderRequest(string CustomerName, string CustomerEmail, string ShippingAddress, List<CreateOrderItemRequest> Items);
public record CreateOrderItemRequest(Guid ProductId, string ProductName, decimal UnitPrice, int Quantity);
public record UpdateOrderStatusRequest(string Status);
