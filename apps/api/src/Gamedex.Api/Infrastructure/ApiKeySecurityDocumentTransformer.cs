using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Gamedex.Api.Infrastructure;

public class ApiKeySecurityDocumentTransformer : IOpenApiDocumentTransformer
{
    public Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context, CancellationToken cancellationToken)
    {
        const string scheme = ApiKeyAuthenticationDefaults.AuthenticationScheme;

        document.Components ??= new();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
        document.Components.SecuritySchemes[scheme] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.ApiKey,
            In = ParameterLocation.Header,
            Name = ApiKeyAuthenticationDefaults.HeaderName
        };
        return Task.CompletedTask;
    }
}
