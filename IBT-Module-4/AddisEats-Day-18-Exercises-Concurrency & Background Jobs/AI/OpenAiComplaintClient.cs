using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace AddisEats_Day_5_RestaurantService.AI;

public sealed class OpenAiComplaintClient : IAiClient
{
    private readonly HttpClient _httpClient;
    private readonly AiOptions _options;
    private readonly ILogger<OpenAiComplaintClient> _logger;

    public OpenAiComplaintClient(
        HttpClient httpClient,
        Microsoft.Extensions.Options.IOptions<AiOptions> options,
        ILogger<OpenAiComplaintClient> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<Result<Classification>> ClassifyComplaintAsync(
        string complaintText,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
            return Result<Classification>.Fail("AI API key is not configured.");

        var payload = new
        {
            model = _options.Model,
            temperature = 0,
            messages = new object[]
            {
                new { role = "system", content = ComplaintClassificationPrompt.System },
                new { role = "user", content = complaintText }
            }
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, _options.Endpoint);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _options.ApiKey);
        request.Content = new StringContent(
            JsonSerializer.Serialize(payload),
            Encoding.UTF8,
            "application/json");

        try
        {
            using var response = await _httpClient.SendAsync(request, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
                return Result<Classification>.Fail(
                    $"AI provider returned {(int)response.StatusCode}.");

            using var document = JsonDocument.Parse(body);
            var content = document.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            if (content is null)
                return Result<Classification>.Fail("AI provider returned no message content.");

            return ComplaintClassificationValidator.Validate(content);
        }
        catch (JsonException ex)
        {
            _logger.LogWarning(ex, "AI provider returned invalid response JSON.");
            return Result<Classification>.Fail("AI provider response was not valid JSON.");
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return Result<Classification>.Fail("AI provider timed out.");
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "AI provider request failed.");
            return Result<Classification>.Fail("AI provider request failed.");
        }
    }
}
