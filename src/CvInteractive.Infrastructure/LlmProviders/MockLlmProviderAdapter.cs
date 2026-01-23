using System.Runtime.CompilerServices;
using CvInteractive.Core.Services;
using CvInteractive.Core.Tools;

namespace CvInteractive.Infrastructure.LlmProviders;

public class MockLlmProviderAdapter : ILlmProviderAdapter
{
    public async IAsyncEnumerable<LlmChunk> StreamAsync(
        List<(string Role, string Content)> messages,
        List<ILlmTool> tools,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var lastUserMessage = messages.LastOrDefault(m => m.Role == "user").Content ?? "";
        var response = GenerateResponse(lastUserMessage);

        var fullText = string.Empty;
        foreach (var word in response.Split(' '))
        {
            var chunk = word + " ";
            fullText += chunk;
            yield return new LlmChunk { Text = chunk };
            await Task.Delay(30, cancellationToken);
        }

        yield return new LlmChunk { Text = fullText.Trim(), IsComplete = true };
    }

    private static string GenerateResponse(string input)
    {
        var lower = input.ToLower();

        if (lower.Contains("greeting") || lower.Contains("welcome") || lower.Contains("introduce"))
        {
            return "Hello! Welcome to my interactive portfolio. I'm your AI assistant, here to help you explore my projects and demos. Feel free to ask me about any project, or I can give you a guided tour!";
        }

        if (lower.Contains("hello") || lower.Contains("hi"))
        {
            return "Hello there! How can I help you today? Would you like to explore some of my projects, or is there something specific you'd like to know about?";
        }

        if (lower.Contains("project"))
        {
            return "I have several exciting projects in my portfolio, each showcasing different technologies and problem-solving approaches. Would you like me to give you an overview, or would you prefer to dive into a specific one?";
        }

        if (lower.Contains("demo"))
        {
            return "I'd be happy to walk you through a demo! I can navigate to specific sections and highlight important features as we go. What would you like to see first?";
        }

        if (lower.Contains("skill") || lower.Contains("experience") || lower.Contains("technology"))
        {
            return "My experience spans full-stack development with technologies like .NET, React, and cloud services. I enjoy solving complex problems and building intuitive user experiences. Would you like to see some examples in my projects?";
        }

        return "That's a great question! I'd be happy to elaborate on that topic. Is there a specific project or aspect of my work you'd like to explore further?";
    }
}
