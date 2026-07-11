namespace Products.Domain.Products;

public sealed record ProductColour
{
    public const int MaxLength = 40;

    private ProductColour(string value)
    {
        Value = value;
    }

    public string Value { get; }

    public static ProductColour Create(string colour)
    {
        if (string.IsNullOrWhiteSpace(colour))
        {
            throw new ArgumentException("Colour is required.", nameof(colour));
        }

        var normalised = string.Join(' ', colour.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries));

        if (normalised.Length > MaxLength)
        {
            throw new ArgumentOutOfRangeException(nameof(colour), $"Colour cannot exceed {MaxLength} characters.");
        }

        if (normalised.Any(char.IsControl))
        {
            throw new ArgumentException("Colour cannot contain control characters.", nameof(colour));
        }

        return new ProductColour(normalised.ToLowerInvariant());
    }

    public override string ToString() => Value;
}
