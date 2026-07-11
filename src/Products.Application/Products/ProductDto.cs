namespace Products.Application.Products;

public sealed record ProductDto(
    Guid Id,
    string Name,
    string Colour,
    decimal Price,
    string? Description,
    string? Sku,
    DateTimeOffset CreatedAt);
