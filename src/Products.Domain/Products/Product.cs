namespace Products.Domain.Products;

public sealed class Product
{
    public const int MaxNameLength = 120;
    public const int MaxDescriptionLength = 1_000;
    public const int MaxSkuLength = 64;
    public const decimal MaxPrice = 999_999.99m;

    private Product(
        Guid id,
        string name,
        ProductColour colour,
        decimal price,
        string? description,
        string? sku,
        DateTimeOffset createdAt)
    {
        Id = id;
        Name = name;
        Colour = colour;
        Price = price;
        Description = description;
        Sku = sku;
        CreatedAt = createdAt;
    }

    public Guid Id { get; }

    public string Name { get; }

    public ProductColour Colour { get; }

    public decimal Price { get; }

    public string? Description { get; }

    public string? Sku { get; }

    public DateTimeOffset CreatedAt { get; }

    public static Product Create(
        Guid id,
        string name,
        ProductColour colour,
        decimal price,
        string? description,
        string? sku,
        DateTimeOffset createdAt)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Product id is required.", nameof(id));
        }

        var normalisedName = NormaliseRequiredText(name, nameof(name), MaxNameLength);
        var normalisedDescription = NormaliseOptionalText(description, nameof(description), MaxDescriptionLength);
        var normalisedSku = NormaliseOptionalText(sku, nameof(sku), MaxSkuLength)?.ToUpperInvariant();

        if (price <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price), "Price must be greater than zero.");
        }

        if (price > MaxPrice)
        {
            throw new ArgumentOutOfRangeException(nameof(price), $"Price cannot exceed {MaxPrice}.");
        }

        return new Product(
            id,
            normalisedName,
            colour,
            decimal.Round(price, 2, MidpointRounding.AwayFromZero),
            normalisedDescription,
            normalisedSku,
            createdAt);
    }

    private static string NormaliseRequiredText(string value, string parameterName, int maxLength)
    {
        var normalised = NormaliseWhitespace(value);

        if (string.IsNullOrWhiteSpace(normalised))
        {
            throw new ArgumentException("Value is required.", parameterName);
        }

        if (normalised.Length > maxLength)
        {
            throw new ArgumentOutOfRangeException(parameterName, $"Value cannot exceed {maxLength} characters.");
        }

        if (normalised.Any(char.IsControl))
        {
            throw new ArgumentException("Value cannot contain control characters.", parameterName);
        }

        return normalised;
    }

    private static string? NormaliseOptionalText(string? value, string parameterName, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var normalised = NormaliseWhitespace(value);

        if (normalised.Length > maxLength)
        {
            throw new ArgumentOutOfRangeException(parameterName, $"Value cannot exceed {maxLength} characters.");
        }

        if (normalised.Any(char.IsControl))
        {
            throw new ArgumentException("Value cannot contain control characters.", parameterName);
        }

        return normalised;
    }

    private static string NormaliseWhitespace(string value) =>
        string.Join(' ', value.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries));
}
