namespace Products.Application.Products;

public interface IProductEventPublisher
{
    Task PublishAsync(ProductCreatedEvent productCreated, CancellationToken cancellationToken);
}
