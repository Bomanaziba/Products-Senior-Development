namespace Products.Infrastructure.Products;

public sealed class ProductStorageOptions
{
    public const string SectionName = "ProductStorage";

    public string FilePath { get; init; } = "App_Data/products.json";
}
