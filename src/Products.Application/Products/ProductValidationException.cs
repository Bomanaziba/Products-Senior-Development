namespace Products.Application.Products;

public sealed class ProductValidationException : Exception
{
    public ProductValidationException(IReadOnlyDictionary<string, string[]> errors)
        : base("The product request is invalid.")
    {
        Errors = errors;
    }

    public IReadOnlyDictionary<string, string[]> Errors { get; }

    public static ProductValidationException Single(string field, string message) =>
        new(new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            [field] = [message]
        });
}
