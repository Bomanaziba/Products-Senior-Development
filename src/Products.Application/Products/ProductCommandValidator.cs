using Products.Domain.Products;

namespace Products.Application.Products;

internal static class ProductCommandValidator
{
    public static IReadOnlyDictionary<string, string[]> Validate(CreateProductCommand command)
    {
        var errors = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

        ValidateRequiredText(errors, "name", command.Name, Product.MaxNameLength, minLength: 2);
        ValidateRequiredText(errors, "colour", command.Colour, ProductColour.MaxLength, minLength: 2);
        ValidateOptionalText(errors, "description", command.Description, Product.MaxDescriptionLength);
        ValidateOptionalText(errors, "sku", command.Sku, Product.MaxSkuLength);

        if (command.Price <= 0)
        {
            Add(errors, "price", "Price must be greater than zero.");
        }
        else if (command.Price > Product.MaxPrice)
        {
            Add(errors, "price", $"Price cannot exceed {Product.MaxPrice}.");
        }

        return errors.ToDictionary(
            pair => pair.Key,
            pair => pair.Value.ToArray(),
            StringComparer.OrdinalIgnoreCase);
    }

    private static void ValidateRequiredText(
        Dictionary<string, List<string>> errors,
        string field,
        string? value,
        int maxLength,
        int minLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            Add(errors, field, $"{field} is required.");
            return;
        }

        var normalised = value.Trim();

        if (normalised.Length < minLength)
        {
            Add(errors, field, $"{field} must be at least {minLength} characters.");
        }

        ValidateTextContent(errors, field, normalised, maxLength);
    }

    private static void ValidateOptionalText(
        Dictionary<string, List<string>> errors,
        string field,
        string? value,
        int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return;
        }

        ValidateTextContent(errors, field, value.Trim(), maxLength);
    }

    private static void ValidateTextContent(
        Dictionary<string, List<string>> errors,
        string field,
        string value,
        int maxLength)
    {
        if (value.Length > maxLength)
        {
            Add(errors, field, $"{field} cannot exceed {maxLength} characters.");
        }

        if (value.Any(char.IsControl))
        {
            Add(errors, field, $"{field} cannot contain control characters.");
        }
    }

    private static void Add(Dictionary<string, List<string>> errors, string field, string message)
    {
        if (!errors.TryGetValue(field, out var fieldErrors))
        {
            fieldErrors = [];
            errors[field] = fieldErrors;
        }

        fieldErrors.Add(message);
    }
}
