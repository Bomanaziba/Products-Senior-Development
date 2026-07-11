using System.Text.Json;
using Products.Application.Products;
using Products.Domain.Products;

namespace Products.Infrastructure.Products;

public sealed class FileProductRepository : IProductRepository
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    private readonly string _filePath;
    private readonly SemaphoreSlim _gate = new(1, 1);

    public FileProductRepository(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("Storage file path is required.", nameof(filePath));
        }

        _filePath = filePath;
    }

    public async Task AddAsync(Product product, CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);

        try
        {
            var products = await ReadStoredProductsNoLockAsync(cancellationToken);
            products.Add(ToStoredProduct(product));
            await WriteStoredProductsNoLockAsync(products, cancellationToken);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<bool> ExistsBySkuAsync(string sku, CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);

        try
        {
            var products = await ReadStoredProductsNoLockAsync(cancellationToken);
            return products.Any(product =>
                product.Sku is not null &&
                product.Sku.Equals(sku, StringComparison.OrdinalIgnoreCase));
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);

        try
        {
            var products = await ReadStoredProductsNoLockAsync(cancellationToken);
            return products
                .Where(product => product.Id == id)
                .Select(ToDomainProduct)
                .SingleOrDefault();
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<IReadOnlyCollection<Product>> ListAsync(
        ProductColour? colour,
        CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken);

        try
        {
            var products = await ReadStoredProductsNoLockAsync(cancellationToken);
            var query = products.Select(ToDomainProduct);

            if (colour is not null)
            {
                query = query.Where(product => product.Colour.Value == colour.Value);
            }

            return query
                .OrderBy(product => product.Name, StringComparer.OrdinalIgnoreCase)
                .ThenBy(product => product.CreatedAt)
                .ToArray();
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task<List<StoredProduct>> ReadStoredProductsNoLockAsync(CancellationToken cancellationToken)
    {
        if (!File.Exists(_filePath))
        {
            return [];
        }

        await using var stream = File.OpenRead(_filePath);
        if (stream.Length == 0)
        {
            return [];
        }

        var products = await JsonSerializer.DeserializeAsync<List<StoredProduct>>(
            stream,
            SerializerOptions,
            cancellationToken);

        return products ?? [];
    }

    private async Task WriteStoredProductsNoLockAsync(
        List<StoredProduct> products,
        CancellationToken cancellationToken)
    {
        var directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var temporaryFilePath = $"{_filePath}.{Guid.NewGuid():N}.tmp";
        await using (var stream = File.Create(temporaryFilePath))
        {
            await JsonSerializer.SerializeAsync(stream, products, SerializerOptions, cancellationToken);
        }

        File.Move(temporaryFilePath, _filePath, overwrite: true);
    }

    private static StoredProduct ToStoredProduct(Product product) =>
        new(
            product.Id,
            product.Name,
            product.Colour.Value,
            product.Price,
            product.Description,
            product.Sku,
            product.CreatedAt);

    private static Product ToDomainProduct(StoredProduct product) =>
        Product.Create(
            product.Id,
            product.Name,
            ProductColour.Create(product.Colour),
            product.Price,
            product.Description,
            product.Sku,
            product.CreatedAt);

    private sealed record StoredProduct(
        Guid Id,
        string Name,
        string Colour,
        decimal Price,
        string? Description,
        string? Sku,
        DateTimeOffset CreatedAt);
}
