using System.Runtime.CompilerServices;
using System.Text.Json;
using CvInteractive.Core.Interfaces;
using CvInteractive.Core.Tools;

namespace CvInteractive.Core.Services;

public class LlmService : ILlmService
{
    private readonly ILlmProviderAdapter _provider;
    private readonly IContextManager _contextManager;
    private readonly IEnumerable<ILlmTool> _tools;
    private readonly string _systemPrompt;

    public LlmService(
        ILlmProviderAdapter provider,
        IContextManager contextManager,
        IEnumerable<ILlmTool> tools,
        string? systemPrompt = null)
    {
        _provider = provider;
        _contextManager = contextManager;
        _tools = tools;
        _systemPrompt = systemPrompt ?? GetDefaultSystemPrompt();
    }

    public async IAsyncEnumerable<string> StreamChatAsync(
        string sessionId,
        string userMessage,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _contextManager.AddMessage(sessionId, "user", userMessage);
        await _contextManager.CheckAndSummarizeIfNeededAsync(sessionId, cancellationToken);

        var messages = BuildMessages(sessionId);

        await foreach (var chunk in _provider.StreamAsync(messages, _tools.ToList(), cancellationToken))
        {
            if (chunk.ToolCall != null)
            {
                var tool = _tools.FirstOrDefault(t => t.Name == chunk.ToolCall.ToolName);
                if (tool != null)
                {
                    var context = new ToolContext { SessionId = sessionId };
                    var parameters = JsonDocument.Parse(chunk.ToolCall.Arguments).RootElement;
                    var result = await tool.ExecuteAsync(parameters, context, cancellationToken);

                    _contextManager.AddMessage(sessionId, "assistant", $"[Tool: {tool.Name}] {result}");
                }
            }
            else if (!string.IsNullOrEmpty(chunk.Text))
            {
                yield return chunk.Text;
            }

            if (chunk.IsComplete && !string.IsNullOrEmpty(chunk.Text))
            {
                _contextManager.AddMessage(sessionId, "assistant", chunk.Text);
            }
        }
    }

    public async Task<string> GetGreetingAsync(string sessionId, CancellationToken cancellationToken = default)
    {
        var greeting = string.Empty;
        await foreach (var chunk in StreamGreetingAsync(sessionId, cancellationToken))
        {
            greeting += chunk;
        }
        return greeting;
    }

    public async IAsyncEnumerable<string> StreamGreetingAsync(
        string sessionId,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var greetingPrompt = "Please provide a warm, professional greeting for a visitor to my portfolio. " +
                             "Introduce yourself as an AI assistant who can help them explore projects and demos. " +
                             "Keep it concise (2-3 sentences).";

        _contextManager.AddMessage(sessionId, "system", _systemPrompt);

        await foreach (var chunk in StreamChatAsync(sessionId, greetingPrompt, cancellationToken))
        {
            yield return chunk;
        }
    }

    private List<(string Role, string Content)> BuildMessages(string sessionId)
    {
        var messages = new List<(string Role, string Content)>
        {
            ("system", _systemPrompt)
        };

        var contextMessages = _contextManager.GetMessages(sessionId);
        foreach (var msg in contextMessages)
        {
            messages.Add((msg.Role, msg.Content));
        }

        return messages;
    }

    private static string GetDefaultSystemPrompt()
    {
        return """
            You are an AI assistant for an interactive portfolio website. Your role is to:
            1. Welcome visitors and help them explore the portfolio
            2. Answer questions about projects, skills, and experience
            3. Guide users through project demos using the available tools
            4. Provide insights about the technical implementation of projects

            Available tools:
            - navigate_demo: Navigate the demo to a specific page
            - get_demo_state: Check current demo state
            - query_project_docs: Search project documentation
            - query_demo_docs: Search demo documentation
            - list_projects: Get all available projects
            - select_project: Change the displayed project

            Be professional, helpful, and engaging. When discussing demos, offer to show
            specific features and guide users through the interface. Use the pulsating
            indicator to draw attention to important elements before navigating.
            """;
    }
}

public interface ILlmProviderAdapter
{
    IAsyncEnumerable<LlmChunk> StreamAsync(
        List<(string Role, string Content)> messages,
        List<ILlmTool> tools,
        CancellationToken cancellationToken = default);
}

public record LlmChunk
{
    public string? Text { get; init; }
    public LlmToolCallInfo? ToolCall { get; init; }
    public bool IsComplete { get; init; }
}

public record LlmToolCallInfo(string ToolName, string Arguments);
