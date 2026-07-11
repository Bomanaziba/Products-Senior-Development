namespace Products.Application.Products;

public sealed record ProductCreatedEvent(
    Guid ProductId,
    string Name,
    string Colour,
    decimal Price,
    string? Sku,
    DateTimeOffset CreatedAt);
