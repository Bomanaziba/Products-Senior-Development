namespace Products.Application.Products;

public interface IProductService
{
    Task<ProductDto> CreateAsync(CreateProductCommand command, CancellationToken cancellationToken);

    Task<ProductDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<ProductDto>> ListAsync(string? colour, CancellationToken cancellationToken);
}
