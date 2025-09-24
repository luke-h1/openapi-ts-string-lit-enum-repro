using System.Diagnostics.CodeAnalysis;
using Api.Extensions;

namespace Api.Utils;

public static class EnumUtil
{
    private static class EnumCache<TEnum> where TEnum : Enum
    {
        public static readonly Lazy<Dictionary<string, TEnum>> Values = new(() =>
            GetEnums<TEnum>().ToDictionary<TEnum, string>(e => e.GetEnumValue()));

        public static readonly Lazy<IReadOnlyList<string>> ValuesList = new(() =>
            GetEnumValuesUncached<TEnum>().ToList());

        public static readonly Lazy<IReadOnlySet<string>> ValuesSet = new(() =>
            GetEnumValuesUncached<TEnum>().ToHashSet());

        public static readonly Lazy<Dictionary<string, TEnum>> Labels = new(() =>
            GetEnums<TEnum>().ToDictionary<TEnum, string>(e => e.GetEnumLabel()));

        public static readonly Lazy<IReadOnlyList<string>> LabelsList = new(() =>
            GetEnumLabelsUncached<TEnum>().ToList());

        public static readonly Lazy<IReadOnlySet<string>> LabelsSet = new(() =>
            GetEnumLabelsUncached<TEnum>().ToHashSet());
    }
    
    public static TEnum GetFromEnumValue<TEnum>(string value) where TEnum : Enum
    {
        if (TryGetFromEnumValue<TEnum>(value, out var enumValue))
        {
            return enumValue;
        }

        throw new ArgumentOutOfRangeException(
            paramName: nameof(value),
            message: $"The value '{value}' is not a valid {typeof(TEnum).Name}");
    }
    
    public static bool TryGetFromEnumValue<TEnum>(
        string value,
        [MaybeNullWhen(false)] out TEnum @enum)
        where TEnum : Enum
    {
        if (EnumCache<TEnum>.Values.Value.TryGetValue(value, out var enumValue))
        {
            @enum = enumValue;
            return true;
        }

        @enum = default;
        return false;
    }
    
    public static TEnum GetFromEnumLabel<TEnum>(string label) where TEnum : Enum
    {
        if (EnumCache<TEnum>.Labels.Value.TryGetValue(label, out var enumValue))
        {
            return enumValue;
        }

        throw new ArgumentOutOfRangeException(
            paramName: nameof(label),
            message: $"The label '{label}' is not a valid {typeof(TEnum).Name}");
    }

    public static List<TEnum> GetEnums<TEnum>() where TEnum : Enum
    {
        return Enum.GetValues(typeof(TEnum)).Cast<TEnum>().ToList();
    }

    private static IEnumerable<string> GetEnumValuesUncached<TEnum>() where TEnum : Enum
        => GetEnums<TEnum>().Select(e => e.GetEnumValue());

    private static IEnumerable<string> GetEnumLabelsUncached<TEnum>() where TEnum : Enum
        => GetEnums<TEnum>().Select(e => e.GetEnumLabel());

}