namespace CvInteractive.Web.Services;

/// <summary>
/// Static catalog of supported LLM providers with their configurations.
/// </summary>
public static class LlmProviderCatalog
{
    public static readonly IReadOnlyList<LlmProvider> Providers = new List<LlmProvider>
    {
        new("groq", "Groq", "https://api.groq.com/openai/v1", true, new[]
        {
            "llama-3.3-70b-versatile",
            "llama-3.1-8b-instant",
            "llama-3.2-90b-vision-preview",
            "mixtral-8x7b-32768",
            "gemma2-9b-it"
        }),
        new("cerebras", "Cerebras", "https://api.cerebras.ai/v1", true, new[]
        {
            "llama3.1-70b",
            "llama3.1-8b",
            "llama-3.3-70b"
        }),
        new("sambanova", "SambaNova", "https://api.sambanova.ai/v1", true, new[]
        {
            "DeepSeek-R1",
            "Meta-Llama-3.3-70B-Instruct",
            "Meta-Llama-3.1-405B-Instruct",
            "Meta-Llama-3.1-70B-Instruct",
            "Meta-Llama-3.1-8B-Instruct"
        }),
        new("openrouter", "OpenRouter", "https://openrouter.ai/api/v1", true, new[]
        {
            "deepseek/deepseek-r1:free",
            "google/gemini-2.0-flash-exp:free",
            "meta-llama/llama-3.3-70b-instruct:free",
            "qwen/qwen-2.5-72b-instruct:free",
            "mistralai/mistral-7b-instruct:free"
        }),
        new("ollama", "Ollama (Local)", "http://localhost:11434/v1", false, new[]
        {
            "llama3.2",
            "llama3.1",
            "mistral",
            "codellama",
            "phi3"
        }),
        new("custom", "Custom", "", true, Array.Empty<string>())
    };

    public static LlmProvider? GetProvider(string id)
    {
        return Providers.FirstOrDefault(p => p.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
    }

    public static LlmProvider GetProviderOrDefault(string? id)
    {
        return GetProvider(id ?? "groq") ?? Providers[0];
    }
}

/// <summary>
/// Represents an LLM provider configuration.
/// </summary>
public record LlmProvider(
    string Id,
    string DisplayName,
    string Endpoint,
    bool RequiresApiKey,
    IReadOnlyList<string> Models)
{
    public string DefaultModel => Models.FirstOrDefault() ?? string.Empty;
}
