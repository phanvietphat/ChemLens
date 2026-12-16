using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace ChemLens.Shared;

public static partial class SlugGenerator
{
    private static readonly Regex SeparatorPattern = new(
        @"[^a-z0-9]+",
        RegexOptions.Compiled,
        TimeSpan.FromSeconds(1));

    public static string Generate(string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);

        var normalized = text.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(normalized.Length);

        foreach (var character in normalized)
        {
            if (character is 'đ' or 'Đ')
            {
                builder.Append(character is 'Đ' ? 'D' : 'd');
                continue;
            }
            var category = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(character);
            if (category != System.Globalization.UnicodeCategory.NonSpacingMark)
                builder.Append(character);
        }

        var ascii = builder.ToString()
            .Normalize(NormalizationForm.FormC)
            .ToLowerInvariant();

        return SeparatorPattern.Replace(ascii, "-").Trim('-');
    }
}

public static class JsonHelper
{
    private static readonly JsonSerializerOptions DefaultOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    public static string Serialize<T>(T value) =>
        JsonSerializer.Serialize(value, DefaultOptions);

    public static T? Deserialize<T>(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return default;

        return JsonSerializer.Deserialize<T>(json, DefaultOptions);
    }

    public static bool TryDeserialize<T>(string? json, out T? value)
    {
        try
        {
            value = Deserialize<T>(json);
            return value is not null;
        }
        catch (JsonException)
        {
            value = default;
            return false;
        }
    }
}
