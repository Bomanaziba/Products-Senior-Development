using Products.Domain.Products;

namespace Products.UnitTests.Products;

public sealed class ProductColourTests
{
    [Theory]
    [InlineData("Blue", "blue")]
    [InlineData("  Light   Green  ", "light green")]
    public void Create_normalises_colour_values(string input, string expected)
    {
        var colour = ProductColour.Create(input);

        Assert.Equal(expected, colour.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_rejects_missing_colour(string input)
    {
        Assert.Throws<ArgumentException>(() => ProductColour.Create(input));
    }
}
