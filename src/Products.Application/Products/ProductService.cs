using Products.Domain.Products;

namespace Products.Application.Products;

public sealed class ProductService : IProductService
{
    private readonly IProductRepository _repository;
    private readonly IProductEventPublisher _eventPublisher;
    private readonly TimeProvider _timeProvider;

    public ProductService(
        IProductRepository repository,
        IProductEventPublisher eventPublisher,
        TimeProvider timeProvider)
    {
        _repository = repository;
        _eventPublisher = eventPublisher;
        _timeProvider = timeProvider;
    }

    public async Task<ProductDto> CreateAsync(CreateProductCommand command, CancellationToken cancellationToken)
    {
        var validationErrors = ProductCommandValidator.Validate(command);
        if (validationErrors.Count > 0)
        {
            throw new ProductValidationException(validationErrors);
        }

        var product = Product.Create(
            Guid.NewGuid(),
            command.Name,
            ProductColour.Create(command.Colour),
            command.Price,
            command.Description,
            command.Sku,
            _timeProvider.GetUtcNow());

        if (product.Sku is not null && await _repository.ExistsBySkuAsync(product.Sku, cancellationToken))
        {
            throw new DuplicateProductSkuException(product.Sku);
        }

        await _repository.AddAsync(product, cancellationToken);

        var productDto = ToDto(product);
        await _eventPublisher.PublishAsync(ToEvent(productDto), cancellationToken);

        return productDto;
    }

    public async Task<ProductDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var product = await _repository.GetByIdAsync(id, cancellationToken);
        return product is null ? null : ToDto(product);
    }

    public async Task<IReadOnlyCollection<ProductDto>> ListAsync(string? colour, CancellationToken cancellationToken)
    {
        ProductColour? colourFilter = null;

        if (!string.IsNullOrWhiteSpace(colour))
        {
            try
            {
                colourFilter = ProductColour.Create(colour);
            }
            catch (ArgumentException)
            {
                throw ProductValidationException.Single("colour", "colour is invalid.");
            }
        }

        var products = await _repository.ListAsync(colourFilter, cancellationToken);
        return products.Select(ToDto).ToArray();
    }

    private static ProductDto ToDto(Product product) =>
        new(
            product.Id,
            product.Name,
            product.Colour.Value,
            product.Price,
            product.Description,
            product.Sku,
            product.CreatedAt);

    private static ProductCreatedEvent ToEvent(ProductDto product) =>
        new(product.Id, product.Name, product.Colour, product.Price, product.Sku, product.CreatedAt);
}
