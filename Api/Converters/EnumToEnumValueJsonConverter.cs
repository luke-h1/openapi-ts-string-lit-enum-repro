using System.Text.Json;
using System.Text.Json.Serialization;
using Api.Extensions;
using Api.Utils;

namespace Api.Converters;

public class EnumToEnumValueJsonConverter<TEnum> : JsonConverter<TEnum> where TEnum : Enum
{
    public override TEnum Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetString();

        if (value is null)
        {
            throw new NullReferenceException("Enum value cannot be null");
        }

        return EnumUtil.GetFromEnumLabel<TEnum>(value);
    }

    public override void Write(Utf8JsonWriter writer, TEnum? value, JsonSerializerOptions options)
    {
        if (value != null)
        {
            writer.WriteStringValue(value.GetEnumValue());
        }
    }
}