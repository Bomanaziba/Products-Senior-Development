using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace Products.Api.Authentication;

public sealed class ApiKeyAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    private readonly IOptions<ApiKeyOptions> _apiKeyOptions;

#pragma warning disable CS0618
    public ApiKeyAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        ISystemClock clock,
        IOptions<ApiKeyOptions> apiKeyOptions)
        : base(options, logger, encoder, clock)
    {
        _apiKeyOptions = apiKeyOptions;
    }
#pragma warning restore CS0618

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var configuredApiKey = _apiKeyOptions.Value.ApiKey;
        var headerName = string.IsNullOrWhiteSpace(_apiKeyOptions.Value.HeaderName)
            ? ApiKeyOptions.DefaultHeaderName
            : _apiKeyOptions.Value.HeaderName;

        if (string.IsNullOrWhiteSpace(configuredApiKey))
        {
            return Task.FromResult(AuthenticateResult.Fail("API key authentication is not configured."));
        }

        if (!Request.Headers.TryGetValue(headerName, out var providedValues))
        {
            return Task.FromResult(AuthenticateResult.Fail("API key header is missing."));
        }

        var providedApiKey = providedValues.FirstOrDefault();
        if (string.IsNullOrWhiteSpace(providedApiKey) || !SecureEquals(configuredApiKey, providedApiKey))
        {
            return Task.FromResult(AuthenticateResult.Fail("API key is invalid."));
        }

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "api-key-client"),
            new Claim(ClaimTypes.Name, "Products API Client")
        };
        var identity = new ClaimsIdentity(claims, Scheme.Name);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, Scheme.Name);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }

    private static bool SecureEquals(string expected, string actual)
    {
        var expectedHash = SHA256.HashData(Encoding.UTF8.GetBytes(expected));
        var actualHash = SHA256.HashData(Encoding.UTF8.GetBytes(actual));
        return CryptographicOperations.FixedTimeEquals(expectedHash, actualHash);
    }
}
