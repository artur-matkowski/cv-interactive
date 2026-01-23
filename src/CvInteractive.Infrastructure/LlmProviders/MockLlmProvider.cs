using System.Runtime.CompilerServices;
using CvInteractive.Core.Tools;

namespace CvInteractive.Infrastructure.LlmProviders;

public class MockLlmProvider : ILlmProvider
{
    public string Name => "Mock";

    public async IAsyncEnumerable<LlmStreamChunk> StreamChatAsync(
        IReadOnlyList<LlmMessage> messages,
        IReadOnlyList<ILlmTool> tools,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var lastMessage = messages.LastOrDefault(m => m.Role == "user")?.Content ?? "";

        var response = GenerateResponse(lastMessage);

        foreach (var word in response.Split(' '))
        {
            yield return new LlmStreamChunk { Text = word + " " };
            await Task.Delay(50, cancellationToken);
        }

        yield return new LlmStreamChunk { IsComplete = true };
    }

    private static string GenerateResponse(string input)
    {
        if (input.Contains("hello", StringComparison.OrdinalIgnoreCase) ||
            input.Contains("hi", StringComparison.OrdinalIgnoreCase))
        {
            return "Hello! Welcome to my portfolio. I'm here to help you explore my projects. Feel free to ask me anything about my work, or I can give you a guided tour of any demo.";
        }

        if (input.Contains("project", StringComparison.OrdinalIgnoreCase))
        {
            return "I have several projects in my portfolio. Each one showcases different skills and technologies. Would you like me to tell you about a specific project, or shall I give you an overview of all of them?";
        }

        if (input.Contains("demo", StringComparison.OrdinalIgnoreCase))
        {
            return "I'd be happy to walk you through the demo! I can navigate to specific sections and highlight important features. What would you like to see first?";
        }

        return "That's an interesting question! I'd be happy to help you explore that topic further. Is there anything specific about my projects or experience you'd like to know more about?";
    }
}
