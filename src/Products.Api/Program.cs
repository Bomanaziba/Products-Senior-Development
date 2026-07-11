using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Products.Api.Authentication;
using Products.Application.Products;
using Products.Infrastructure.Products;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IProductRepository>(_ =>
{
    var options = builder.Configuration
        .GetSection(ProductStorageOptions.SectionName)
        .Get<ProductStorageOptions>() ?? new ProductStorageOptions();

    var filePath = Path.IsPathRooted(options.FilePath)
        ? options.FilePath
        : Path.Combine(builder.Environment.ContentRootPath, options.FilePath);

    return new FileProductRepository(filePath);
});
builder.Services.AddSingleton<IProductEventPublisher, NoOpProductEventPublisher>();
builder.Services.AddScoped<IProductService, ProductService>();

builder.Services.Configure<ApiKeyOptions>(builder.Configuration.GetSection(ApiKeyOptions.SectionName));
builder.Services
    .AddAuthentication(ApiKeyAuthenticationDefaults.SchemeName)
    .AddScheme<AuthenticationSchemeOptions, ApiKeyAuthenticationHandler>(
        ApiKeyAuthenticationDefaults.SchemeName,
        _ => { });
builder.Services.AddAuthorization();

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy.AllowAnyHeader().AllowAnyMethod();

        if (allowedOrigins.Length > 0)
        {
            policy.WithOrigins(allowedOrigins);
            return;
        }

        policy.AllowAnyOrigin();
    });
});

var app = builder.Build();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;
        var problem = exception switch
        {
            ProductValidationException validationException => new ValidationProblemDetails(
                validationException.Errors.ToDictionary(
                    error => error.Key,
                    error => error.Value,
                    StringComparer.OrdinalIgnoreCase))
            {
                Title = "Invalid product request.",
                Status = StatusCodes.Status400BadRequest
            },
            DuplicateProductSkuException duplicateSkuException => new ProblemDetails
            {
                Title = "Product SKU already exists.",
                Detail = duplicateSkuException.Message,
                Status = StatusCodes.Status409Conflict
            },
            _ => new ProblemDetails
            {
                Title = "An unexpected error occurred.",
                Status = StatusCodes.Status500InternalServerError
            }
        };

        if (problem.Status == StatusCodes.Status500InternalServerError && exception is not null)
        {
            var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
            logger.LogError(exception, "Unhandled API exception.");
        }

        context.Response.StatusCode = problem.Status ?? StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/problem+json";
        await context.Response.WriteAsJsonAsync(problem);
    });
});

app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new
{
    status = "OK",
    service = "products-api",
    checkedAt = DateTimeOffset.UtcNow
})).AllowAnonymous();

app.MapControllers();

app.Run();

public partial class Program;
