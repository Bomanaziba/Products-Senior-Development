using System.ComponentModel.DataAnnotations;
using Products.Application.Products;
using Products.Domain.Products;

namespace Products.Api.Contracts;

public sealed record CreateProductRequest(
    [Required]
    [StringLength(Product.MaxNameLength, MinimumLength = 2)]
    string? Name,

    [Required]
    [StringLength(ProductColour.MaxLength, MinimumLength = 2)]
    string? Colour,

    [Range(typeof(decimal), "0.01", "999999.99")]
    decimal Price,

    [StringLength(Product.MaxDescriptionLength)]
    string? Description,

    [StringLength(Product.MaxSkuLength)]
    string? Sku)
{
    public CreateProductCommand ToCommand() =>
        new(Name ?? string.Empty, Colour ?? string.Empty, Price, Description, Sku);
}
