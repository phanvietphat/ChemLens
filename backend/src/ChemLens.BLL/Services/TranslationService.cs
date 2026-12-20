using System.Collections.Concurrent;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace ChemLens.BLL.Services;

public sealed class TranslationService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<TranslationService> _logger;
    private readonly ConcurrentDictionary<string, string> _cache = new(StringComparer.Ordinal);

    public TranslationService(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<TranslationService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<string> VietnameseToEnglishAsync(string text, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(text))
            return text;

        var cacheKey = text.Trim();
        if (_cache.TryGetValue(cacheKey, out var cached))
            return RestoreProtectedText(cached, text);

        var providerUrl = _configuration["Translation:ProviderUrl"];
        var apiKey = _configuration["Translation:ApiKey"];
        var model = _configuration["Translation:Model"];
        if (string.IsNullOrWhiteSpace(providerUrl))
            return text;

        var (protectedText, placeholders) = ProtectText(text);
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, providerUrl);
            if (!string.IsNullOrWhiteSpace(apiKey))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            request.Content = JsonContent.Create(new
            {
                model,
                input = protectedText,
                source = "vi",
                target = "en",
                text = protectedText
            });
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(TimeSpan.FromSeconds(
                int.TryParse(_configuration["Translation:TimeoutSeconds"], out var seconds) ? seconds : 20));
            using var response = await _httpClient.SendAsync(request, timeout.Token);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Translation provider returned {StatusCode}", response.StatusCode);
                return text;
            }

            var payload = await response.Content.ReadAsStringAsync(timeout.Token);
            var translated = ExtractTranslation(payload);
            if (string.IsNullOrWhiteSpace(translated))
                return text;

            foreach (var placeholder in placeholders)
                translated = translated.Replace(placeholder.Key, placeholder.Value, StringComparison.Ordinal);
            _cache[cacheKey] = translated;
            return translated;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning("Translation provider timed out.");
            return text;
        }
        catch (Exception exception)
        {
            _logger.LogWarning(exception, "Translation provider is unavailable.");
            return text;
        }
    }

    private static (string Text, IReadOnlyDictionary<string, string> Placeholders) ProtectText(string text)
    {
        var placeholders = new Dictionary<string, string>(StringComparer.Ordinal);
        var index = 0;
        string Replace(string pattern, string value)
        {
            return Regex.Replace(value, pattern, match =>
            {
                var key = $"§{index++}§";
                placeholders[key] = match.Value;
                return key;
            }, RegexOptions.IgnoreCase);
        }

        var protectedText = text;
        protectedText = Replace(@"<[^>]+>", protectedText);
        protectedText = Replace(@"_+|\b(?:[A-Z][a-z]?\d*)+(?:\s*[+->=]\s*(?:[A-Z][a-z]?\d*)+)*\b", protectedText);
        protectedText = Replace(@"(?<![A-Za-z])(?:Cl|Br|H|C|O|N|Na|Mg|Al|Fe|K|S|P)\d*(?:=[A-Za-z0-9]+|\d*[A-Za-z]*)*", protectedText);
        return (protectedText, placeholders);
    }

    private static string RestoreProtectedText(string translated, string original)
    {
        var (_, placeholders) = ProtectText(original);
        foreach (var placeholder in placeholders)
            translated = translated.Replace(placeholder.Key, placeholder.Value, StringComparison.Ordinal);
        return translated;
    }

    private static string ExtractTranslation(string payload)
    {
        using var document = JsonDocument.Parse(payload);
        var root = document.RootElement;
        if (root.TryGetProperty("translatedText", out var translatedText))
            return translatedText.GetString() ?? "";
        if (root.TryGetProperty("translation", out var translation))
            return translation.GetString() ?? "";
        if (root.TryGetProperty("output", out var output))
            return output.GetString() ?? "";
        if (root.TryGetProperty("choices", out var choices) &&
            choices.ValueKind == JsonValueKind.Array &&
            choices.GetArrayLength() > 0)
        {
            var message = choices[0].GetProperty("message");
            if (message.TryGetProperty("content", out var content))
                return content.GetString() ?? "";
        }
        return "";
    }
}
