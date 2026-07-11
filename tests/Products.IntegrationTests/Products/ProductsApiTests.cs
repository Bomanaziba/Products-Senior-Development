using System.Net;
using System.Net.Http.Json;
using Products.Application.Products;

namespace Products.IntegrationTests.Products;

public sealed class ProductsApiTests : IClassFixture<ProductsApiFactory>
{
    private readonly ProductsApiFactory _factory;

    public ProductsApiTests(ProductsApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Health_endpoint_is_anonymous()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Product_endpoints_require_api_key()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/products");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Can_create_list_and_filter_products_by_colour()
    {
        using var client = _factory.CreateClient();

        var createResponse = await SendWithApiKeyAsync(
            client,
            HttpMethod.Post,
            "/api/products",
            JsonContent.Create(new
            {
                name = "Trail Bottle",
                colour = "Blue",
                price = 24.99m,
                description = "Insulated stainless steel bottle",
                sku = $"BOT-BLU-{Guid.NewGuid():N}"
            }));

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var created = await createResponse.Content.ReadFromJsonAsync<ProductDto>();
        Assert.NotNull(created);
        Assert.Equal("blue", created.Colour);

        var allResponse = await SendWithApiKeyAsync(client, HttpMethod.Get, "/api/products", content: null);
        Assert.Equal(HttpStatusCode.OK, allResponse.StatusCode);
        var allProducts = await allResponse.Content.ReadFromJsonAsync<List<ProductDto>>();
        Assert.Contains(allProducts ?? [], product => product.Id == created.Id);

        var blueResponse = await SendWithApiKeyAsync(client, HttpMethod.Get, "/api/products/colour/BLUE", content: null);
        Assert.Equal(HttpStatusCode.OK, blueResponse.StatusCode);
        var blueProducts = await blueResponse.Content.ReadFromJsonAsync<List<ProductDto>>();
        Assert.Contains(blueProducts ?? [], product => product.Id == created.Id);
    }

    [Fact]
    public async Task Duplicate_sku_returns_conflict()
    {
        using var client = _factory.CreateClient();
        var sku = $"DUP-{Guid.NewGuid():N}";

        var firstResponse = await SendWithApiKeyAsync(
            client,
            HttpMethod.Post,
            "/api/products",
            JsonContent.Create(new { name = "First Bottle", colour = "Blue", price = 10m, sku }));
        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);

        var duplicateResponse = await SendWithApiKeyAsync(
            client,
            HttpMethod.Post,
            "/api/products",
            JsonContent.Create(new { name = "Second Bottle", colour = "Green", price = 12m, sku }));

        Assert.Equal(HttpStatusCode.Conflict, duplicateResponse.StatusCode);
    }

    [Fact]
    public async Task Invalid_product_request_returns_bad_request()
    {
        using var client = _factory.CreateClient();

        var response = await SendWithApiKeyAsync(
            client,
            HttpMethod.Post,
            "/api/products",
            JsonContent.Create(new { name = "", colour = "", price = 0m }));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private static async Task<HttpResponseMessage> SendWithApiKeyAsync(
        HttpClient client,
        HttpMethod method,
        string requestUri,
        HttpContent? content)
    {
        using var request = new HttpRequestMessage(method, requestUri)
        {
            Content = content
        };
        request.Headers.Add(ProductsApiFactory.ApiKeyHeaderName, ProductsApiFactory.ApiKey);

        return await client.SendAsync(request);
    }
}
