namespace Takwene.Application.Common;

internal static class EnumParsing
{
    /// <summary>Case-insensitive parse that rejects numeric strings like "7" (Enum.TryParse accepts those).</summary>
    public static bool TryParseName<TEnum>(string? value, out TEnum result) where TEnum : struct, Enum
    {
        result = default;
        if (string.IsNullOrWhiteSpace(value) || int.TryParse(value, out _)) return false;
        return Enum.TryParse(value.Trim(), ignoreCase: true, out result) && Enum.IsDefined(result);
    }

    public static string AllowedValues<TEnum>() where TEnum : struct, Enum =>
        string.Join(", ", Enum.GetNames<TEnum>().Select(n => n.ToLowerInvariant()));
}
