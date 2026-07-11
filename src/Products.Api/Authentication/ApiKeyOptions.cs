namespace Products.Api.Authentication;

public sealed class ApiKeyOptions
{
    public const string SectionName = "ApiKeyAuthentication";
    public const string DefaultHeaderName = "X-Api-Key";

    public string HeaderName { get; init; } = DefaultHeaderName;

    public string ApiKey { get; init; } = string.Empty;
}
