using Products.Application.Products;
using Products.Domain.Products;

namespace Products.UnitTests.Products;

public sealed class ProductServiceTests
{
    private static readonly DateTimeOffset FixedNow = new(2026, 7, 11, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task CreateAsync_valid_command_saves_product_and_publishes_event()
    {
        var repository = new FakeProductRepository();
        var publisher = new CapturingProductEventPublisher();
        var service = new ProductService(repository, publisher, new FixedTimeProvider(FixedNow));

        var product = await service.CreateAsync(
            new CreateProductCommand(
                "  Trail   Bottle ",
                "Blue",
                24.987m,
                "  Insulated bottle  ",
                " bot-blue-001 "),
            CancellationToken.None);

        Assert.NotEqual(Guid.Empty, product.Id);
        Assert.Equal("Trail Bottle", product.Name);
        Assert.Equal("blue", product.Colour);
        Assert.Equal(24.99m, product.Price);
        Assert.Equal("Insulated bottle", product.Description);
        Assert.Equal("BOT-BLUE-001", product.Sku);
        Assert.Equal(FixedNow, product.CreatedAt);
        Assert.Single(repository.Products);
        Assert.Single(publisher.PublishedEvents);
        Assert.Equal(product.Id, publisher.PublishedEvents[0].ProductId);
    }

    [Fact]
    public async Task CreateAsync_rejects_duplicate_sku()
    {
        var repository = new FakeProductRepository();
        var service = new ProductService(
            repository,
            new CapturingProductEventPublisher(),
            new FixedTimeProvider(FixedNow));

        await service.CreateAsync(
            new CreateProductCommand("Trail Bottle", "Blue", 24.99m, null, "BOT-BLUE-001"),
            CancellationToken.None);

        await Assert.ThrowsAsync<DuplicateProductSkuException>(() =>
            service.CreateAsync(
                new CreateProductCommand("Second Bottle", "Green", 29.99m, null, "bot-blue-001"),
                CancellationToken.None));
    }

    [Fact]
    public async Task ListAsync_filters_by_colour_case_insensitively()
    {
        var repository = new FakeProductRepository();
        var service = new ProductService(
            repository,
            new CapturingProductEventPublisher(),
            new FixedTimeProvider(FixedNow));

        await service.CreateAsync(new CreateProductCommand("Blue Bottle", "Blue", 10m, null, null), CancellationToken.None);
        await service.CreateAsync(new CreateProductCommand("Green Bottle", "Green", 10m, null, null), CancellationToken.None);

        var blueProducts = await service.ListAsync("BLUE", CancellationToken.None);

        var product = Assert.Single(blueProducts);
        Assert.Equal("Blue Bottle", product.Name);
    }

    [Fact]
    public async Task CreateAsync_returns_all_validation_errors()
    {
        var service = new ProductService(
            new FakeProductRepository(),
            new CapturingProductEventPublisher(),
            new FixedTimeProvider(FixedNow));

        var exception = await Assert.ThrowsAsync<ProductValidationException>(() =>
            service.CreateAsync(
                new CreateProductCommand("", "", 0m, null, null),
                CancellationToken.None));

        Assert.Contains("name", exception.Errors.Keys);
        Assert.Contains("colour", exception.Errors.Keys);
        Assert.Contains("price", exception.Errors.Keys);
    }

    private sealed class FakeProductRepository : IProductRepository
    {
        public List<Product> Products { get; } = [];

        public Task AddAsync(Product product, CancellationToken cancellationToken)
        {
            Products.Add(product);
            return Task.CompletedTask;
        }

        public Task<bool> ExistsBySkuAsync(string sku, CancellationToken cancellationToken) =>
            Task.FromResult(Products.Any(product =>
                product.Sku is not null &&
                product.Sku.Equals(sku, StringComparison.OrdinalIgnoreCase)));

        public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult(Products.SingleOrDefault(product => product.Id == id));

        public Task<IReadOnlyCollection<Product>> ListAsync(
            ProductColour? colour,
            CancellationToken cancellationToken)
        {
            IEnumerable<Product> products = Products;

            if (colour is not null)
            {
                products = products.Where(product => product.Colour.Value == colour.Value);
            }

            return Task.FromResult<IReadOnlyCollection<Product>>(products.ToArray());
        }
    }

    private sealed class CapturingProductEventPublisher : IProductEventPublisher
    {
        public List<ProductCreatedEvent> PublishedEvents { get; } = [];

        public Task PublishAsync(ProductCreatedEvent productCreated, CancellationToken cancellationToken)
        {
            PublishedEvents.Add(productCreated);
            return Task.CompletedTask;
        }
    }

    private sealed class FixedTimeProvider : TimeProvider
    {
        private readonly DateTimeOffset _utcNow;

        public FixedTimeProvider(DateTimeOffset utcNow)
        {
            _utcNow = utcNow;
        }

        public override DateTimeOffset GetUtcNow() => _utcNow;
    }
}
