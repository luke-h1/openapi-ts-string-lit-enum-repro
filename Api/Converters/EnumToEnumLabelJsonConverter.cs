using System.Text.Json;
using System.Text.Json.Serialization;
using Api.Extensions;
using Api.Utils;

namespace Api.Converters;

public class EnumToEnumLabelJsonConverter<TEnum> : JsonConverter<TEnum> where TEnum : Enum
{
    public override TEnum Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var label = reader.GetString();

        if (label is null)
        {
            throw new NullReferenceException("Enum label cannot be null");
        }

        return EnumUtil.GetFromEnumLabel<TEnum>(label);
    }

    public override void Write(Utf8JsonWriter writer, TEnum? value, JsonSerializerOptions options)
    {
        if (value != null)
        {
            writer.WriteStringValue(value.GetEnumLabel());
        }
    }
}