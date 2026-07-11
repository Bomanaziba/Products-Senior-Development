using Products.Application.Products;

namespace Products.Infrastructure.Products;

public sealed class NoOpProductEventPublisher : IProductEventPublisher
{
    public Task PublishAsync(ProductCreatedEvent productCreated, CancellationToken cancellationToken) =>
        Task.CompletedTask;
}
