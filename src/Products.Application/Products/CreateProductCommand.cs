namespace Products.Application.Products;

public sealed record CreateProductCommand(
    string Name,
    string Colour,
    decimal Price,
    string? Description,
    string? Sku);
