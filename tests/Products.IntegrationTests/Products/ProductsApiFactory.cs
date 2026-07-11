using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace Products.IntegrationTests.Products;

public sealed class ProductsApiFactory : WebApplicationFactory<Program>
{
    public const string ApiKeyHeaderName = "X-Api-Key";
    public const string ApiKey = "integration-test-api-key";

    private readonly string _storageFilePath = Path.Combine(
        Path.GetTempPath(),
        $"products-api-tests-{Guid.NewGuid():N}.json");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, configurationBuilder) =>
        {
            configurationBuilder.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ApiKeyAuthentication:HeaderName"] = ApiKeyHeaderName,
                ["ApiKeyAuthentication:ApiKey"] = ApiKey,
                ["ProductStorage:FilePath"] = _storageFilePath,
                ["Cors:AllowedOrigins:0"] = "http://localhost:5173"
            });
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing && File.Exists(_storageFilePath))
        {
            File.Delete(_storageFilePath);
        }
    }
}
