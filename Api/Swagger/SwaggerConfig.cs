using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Api.Swagger;

public class SwaggerConfig : IConfigureOptions<SwaggerGenOptions>
{
    public void Configure(SwaggerGenOptions options)
    {
        options.SchemaFilter<SwaggerEnumSchemaFilter>();
        options.SchemaFilter<EnumWithDescriptionsSchemaFilter>();
        options.OperationFilter<DefaultValuesOperationFilter>();
        options.SchemaFilter<JsonConverterSchemaFilter>();
        options.SchemaFilter<RequiredPropertySchemaFilter>();

        options.EnableAnnotations(true, true);
        options.DescribeAllParametersInCamelCase();
        options.UseAllOfToExtendReferenceSchemas();
        options.SupportNonNullableReferenceTypes();

        // Single API version without versioning
        options.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "Pet API",
            Version = "v1"
        });

        Array.ForEach(
            Directory.GetFiles(AppContext.BaseDirectory, "*.xml", SearchOption.TopDirectoryOnly),
            xmlFile => options.IncludeXmlComments(xmlFile));
    }
}