namespace AddisEatsNew.Api.Configuration;
public sealed class AiOptions
{
    public bool Enabled { get; set; }
    public string Endpoint { get; set; } = "https://api.openai.com/v1/chat/completions";
    public string Model { get; set; } = "gpt-4o-mini";
    public string ApiKey { get; set; } = "";
    public int TimeoutSeconds { get; set; } = 8;
    public int MaxTokens { get; set; } = 120;
}
