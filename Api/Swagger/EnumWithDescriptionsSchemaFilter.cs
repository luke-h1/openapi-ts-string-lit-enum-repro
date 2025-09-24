using System.ComponentModel;
using System.Reflection;
using System.Xml;
using Api.Extensions;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Api.Swagger;

/// <summary>
/// Schema filter that generates enum schemas with individual value descriptions
/// that can be properly converted to TypeScript with JSDoc comments
/// </summary>  
public class EnumWithDescriptionsSchemaFilter : ISchemaFilter
{
    public void Apply(OpenApiSchema schema, SchemaFilterContext context)
    {
        if (!context.Type.IsEnum)
            return;

        // Get all enum values with their descriptions
        var enumDescriptions = GetEnumDescriptions(context.Type);

        if (enumDescriptions.Count == 0)
        {
            return;
        }

        // Create a more detailed schema that includes descriptions
        schema.Type = "string";
        schema.Enum = enumDescriptions.Select(kvp => new OpenApiString(kvp.Key)).ToList<IOpenApiAny>();
        
        var descriptions = enumDescriptions.Select(kvp => kvp.Value).ToList();
        
        // Use x-enum-varnames and x-enum-descriptions (supported by @hey-api and other generators)
        var enumVarNames = new OpenApiArray();
        enumVarNames.AddRange(enumDescriptions.Select(kvp => new OpenApiString(kvp.Key)));
        schema.Extensions["x-enum-varnames"] = enumVarNames;
        
        var enumDescriptionsArray = new OpenApiArray();
        enumDescriptionsArray.AddRange(descriptions.Select(d => new OpenApiString(d)));
        schema.Extensions["x-enum-descriptions"] = enumDescriptionsArray;

        // Add the description to the main schema with JSDoc-style formatting
        var jsDocDescription = "/**\n" + 
            string.Join("\n", enumDescriptions.Select(kvp => 
                $" * - `{kvp.Key}`: {kvp.Value}")) + 
            "\n */";
        
        if (!string.IsNullOrEmpty(schema.Description))
        {
            schema.Description += "\n\n" + jsDocDescription;
        }
        else
        {
            schema.Description = jsDocDescription;
        }
    }

    private Dictionary<string, string?> GetEnumDescriptions(Type enumType)
    {
        var descriptions = new Dictionary<string, string?>();

        foreach (var field in enumType.GetFields(BindingFlags.Public | BindingFlags.Static))
        {
            // Get the actual enum instance
            var enumInstance = (Enum)field.GetValue(null)!;
            
            // Use the serialized string value instead of field name
            var enumValue = enumInstance.GetEnumValue();
            var description = GetEnumMemberDescription(field, enumType);
            
            if (!string.IsNullOrEmpty(description))
            {
                descriptions[enumValue] = description;
            }
        }
        return descriptions;
    }

    private string? GetEnumMemberDescription(FieldInfo field, Type enumType)
    {
        // First try the Description attribute
        var descriptionAttribute = field.GetCustomAttribute<DescriptionAttribute>();
        if (descriptionAttribute != null && !string.IsNullOrEmpty(descriptionAttribute.Description))
            return descriptionAttribute.Description;

        // Then try XML documentation
        var xmlDescription = GetXmlDocumentation(enumType, field.Name);
        if (!string.IsNullOrEmpty(xmlDescription))
            return xmlDescription;

        return null!;
    }

    private string? GetXmlDocumentation(Type enumType, string enumName)
    {
        try
        {
            var xmlPath = Path.Combine(AppContext.BaseDirectory, $"{enumType.Assembly.GetName().Name}.xml");
            if (!File.Exists(xmlPath))
                return null!;

            var xmlDoc = new XmlDocument();
            xmlDoc.Load(xmlPath);

            var memberPath = $"F:{enumType.FullName}.{enumName}";
            var memberNode = xmlDoc.SelectSingleNode($"//member[@name='{memberPath}']/summary");
            
            return memberNode?.InnerText?.Trim().Replace("\n", " ").Replace("\r", "");
        }
        catch
        {
            return null;
        }
    }
} 