namespace Products.Application.Products;

public sealed class DuplicateProductSkuException : Exception
{
    public DuplicateProductSkuException(string sku)
        : base($"A product with SKU '{sku}' already exists.")
    {
        Sku = sku;
    }

    public string Sku { get; }
}
