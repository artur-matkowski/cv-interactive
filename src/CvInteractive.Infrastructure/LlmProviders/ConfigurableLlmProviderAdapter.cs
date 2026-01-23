using System.Runtime.CompilerServices;
using CvInteractive.Core.Interfaces;
using CvInteractive.Core.Services;
using CvInteractive.Core.Tools;

namespace CvInteractive.Infrastructure.LlmProviders;

public class ConfigurableLlmProviderAdapter : ILlmProviderAdapter
{
    private readonly IAdminConfigRepository _configRepository;

    public ConfigurableLlmProviderAdapter(IAdminConfigRepository configRepository)
    {
        _configRepository = configRepository;
    }

    public async IAsyncEnumerable<LlmChunk> StreamAsync(
        List<(string Role, string Content)> messages,
        List<ILlmTool> tools,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var provider = await GetProviderAsync();

        var llmMessages = messages.Select(m => new LlmMessage(m.Role, m.Content)).ToList();

        await foreach (var chunk in provider.StreamChatAsync(llmMessages, tools, cancellationToken))
        {
            yield return new LlmChunk
            {
                Text = chunk.Text,
                ToolCall = chunk.ToolCall != null
                    ? new LlmToolCallInfo(chunk.ToolCall.ToolName, chunk.ToolCall.Arguments)
                    : null,
                IsComplete = chunk.IsComplete
            };
        }
    }

    private async Task<ILlmProvider> GetProviderAsync()
    {
        var providerType = await _configRepository.GetValueAsync("LlmProvider") ?? "Mock";
        var apiKey = await _configRepository.GetValueAsync("LlmApiKey") ?? "";
        var model = await _configRepository.GetValueAsync("LlmModel") ?? "gpt-4o";
        var baseUrl = await _configRepository.GetValueAsync("LlmApiBaseUrl");

        if (providerType == "Mock" || string.IsNullOrEmpty(apiKey))
        {
            return new MockLlmProvider();
        }

        var effectiveBaseUrl = providerType == "Custom" && !string.IsNullOrEmpty(baseUrl)
            ? baseUrl
            : null;

        return new OpenCodeZenProvider(apiKey, model, effectiveBaseUrl);
    }
}
