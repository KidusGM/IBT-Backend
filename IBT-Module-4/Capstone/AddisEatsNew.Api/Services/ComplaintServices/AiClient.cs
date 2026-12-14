using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using AddisEatsNew.Api.Common;
using AddisEatsNew.Api.Configuration;
using AddisEatsNew.Api.Models.Complaints;
using Microsoft.Extensions.Options;

namespace AddisEatsNew.Api.Services.ComplaintServices;

public sealed class AiClient : IAiClient
{
    private static readonly HashSet<string> Allowed = new(StringComparer.OrdinalIgnoreCase)
        { "FoodQuality", "Delivery", "Payment", "Staff", "Other" };
    private const string SystemPrompt =
        "Classify the complaint into exactly one category: FoodQuality, Delivery, Payment, Staff, or Other. " +
        "If it does not clearly fit, choose Other. Return only JSON with category and confidence.";
    private readonly HttpClient _http;
    private readonly AiOptions _options;
    private readonly ILogger<AiClient> _logger;
    private readonly Dictionary<string, Classification> _cache = new(StringComparer.Ordinal);
    private readonly SemaphoreSlim _cacheLock = new(1,1);

    public AiClient(HttpClient http, IOptions<AiOptions> options, ILogger<AiClient> logger)
    {
        _http=http; _options=options.Value; _logger=logger;
    }

    public async Task<Result<Classification>> ClassifyComplaintAsync(string complaintText, CancellationToken cancellationToken)
    {
        if (!_options.Enabled) return Result<Classification>.Fail("AI_DISABLED","AI classification is disabled.",503);
        if (string.IsNullOrWhiteSpace(complaintText) || complaintText.Length > 4000)
            return Result<Classification>.Fail("COMPLAINT_INVALID","Complaint text is invalid.",400);

        var redacted=StripPersonalData(complaintText);
        var hash=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(redacted)));
        await _cacheLock.WaitAsync(cancellationToken);
        try { if (_cache.TryGetValue(hash,out var cached)) return Result<Classification>.Ok(cached); }
        finally { _cacheLock.Release(); }

        if (string.IsNullOrWhiteSpace(_options.ApiKey))
            return Result<Classification>.Fail("AI_NOT_CONFIGURED","Classification is unavailable.",503);

        try
        {
            var payload = new
            {
                model = _options.Model,
                temperature = 0,
                max_tokens = Math.Clamp(_options.MaxTokens, 32, 300),
                messages = new object[]
                {
                    new { role="system", content=SystemPrompt },
                    new { role="user", content=redacted }
                }
            };
            using var request=new HttpRequestMessage(HttpMethod.Post,_options.Endpoint);
            request.Headers.Authorization=new AuthenticationHeaderValue("Bearer",_options.ApiKey);
            request.Content=new StringContent(JsonSerializer.Serialize(payload),Encoding.UTF8,"application/json");
            using var response=await _http.SendAsync(request,HttpCompletionOption.ResponseHeadersRead,cancellationToken);
            if(!response.IsSuccessStatusCode)
                return Result<Classification>.Fail("AI_PROVIDER_ERROR","Classification is unavailable.",502);
            await using var stream=await response.Content.ReadAsStreamAsync(cancellationToken);
            using var document=await JsonDocument.ParseAsync(stream,cancellationToken:cancellationToken);
            var usage=document.RootElement.TryGetProperty("usage",out var usageNode) ? usageNode : default;
            var promptTokens=usage.ValueKind==JsonValueKind.Object && usage.TryGetProperty("prompt_tokens",out var pt) ? pt.GetInt32() : 0;
            var completionTokens=usage.ValueKind==JsonValueKind.Object && usage.TryGetProperty("completion_tokens",out var ct) ? ct.GetInt32() : 0;
            _logger.LogInformation("Complaint classification token usage: prompt={PromptTokens}, completion={CompletionTokens}",promptTokens,completionTokens);

            var content=document.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();
            var parsed=ValidateOutput(content);
            if(parsed is null) return Result<Classification>.Fail("AI_OUTPUT_INVALID","Classification output was invalid.",502);

            await _cacheLock.WaitAsync(cancellationToken);
            try { _cache[hash]=parsed; }
            finally { _cacheLock.Release(); }
            return Result<Classification>.Ok(parsed);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return Result<Classification>.Fail("AI_TIMEOUT","Classification timed out.",504);
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Complaint classification failed with {ExceptionType}",ex.GetType().Name);
            return Result<Classification>.Fail("AI_PROVIDER_ERROR","Classification is unavailable.",502);
        }
    }

    private static Classification? ValidateOutput(string? raw)
    {
        // Validation 1: content must exist and parse as a JSON object.
        if (string.IsNullOrWhiteSpace(raw) || raw.Length > 1000) return null;
        try
        {
            using var doc=JsonDocument.Parse(raw);
            if(doc.RootElement.ValueKind!=JsonValueKind.Object) return new Classification("Other",0);
            // Validation 2: category must be a string in the explicit allow-list.
            if(!doc.RootElement.TryGetProperty("category",out var categoryNode) || categoryNode.ValueKind!=JsonValueKind.String)
                return new Classification("Other",0);
            var category=categoryNode.GetString() ?? "";
            if(!Allowed.Contains(category)) category="Other";
            // Validation 3: confidence must be numeric and finite.
            var confidence=doc.RootElement.TryGetProperty("confidence",out var confidenceNode) &&
                confidenceNode.ValueKind==JsonValueKind.Number && confidenceNode.TryGetDouble(out var value) && double.IsFinite(value) ? value : 0;
            // Validation 4: normalize range and canonical category casing; unusable data becomes Other.
            if(confidence<0 || confidence>1) return new Classification("Other",0);
            var canonical=Allowed.FirstOrDefault(x=>x.Equals(category,StringComparison.OrdinalIgnoreCase)) ?? "Other";
            return new Classification(canonical,confidence);
        }
        catch { return new Classification("Other",0); }
    }

    private static string StripPersonalData(string input)
    {
        var value=Regex.Replace(input,@"[A-Z0-9._%+-]+@[A-Z0-9.-]+\.[A-Z]{2,}", "[REDACTED_EMAIL]",RegexOptions.IgnoreCase);
        value=Regex.Replace(value,@"(?<!\d)(?:\+251|0)(?:9|7)\d{8}(?!\d)", "[REDACTED_PHONE]");
        value=Regex.Replace(value,@"\b\d{3,}\b","[REDACTED_NUMBER]");
        return value.Length>3000 ? value[..3000] : value;
    }
}
