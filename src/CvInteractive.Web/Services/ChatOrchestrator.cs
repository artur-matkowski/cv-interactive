using System.Runtime.CompilerServices;
using System.Text;

namespace CvInteractive.Web.Services;

/// <summary>
/// Orchestrates chat interactions with demo control capabilities.
/// </summary>
public class ChatOrchestrator : IChatOrchestrator
{
    private readonly IChatService _chatService;
    private readonly IProjectContextService _contextService;
    private readonly IActionParser _actionParser;
    private readonly ILogger<ChatOrchestrator> _logger;

    // Indicator display duration in milliseconds
    private const int IndicatorDelayMs = 1000;

    public ChatOrchestrator(
        IChatService chatService,
        IProjectContextService contextService,
        IActionParser actionParser,
        ILogger<ChatOrchestrator> logger)
    {
        _chatService = chatService;
        _contextService = contextService;
        _actionParser = actionParser;
        _logger = logger;
    }

    public async IAsyncEnumerable<OrchestratedChunk> ProcessStreamAsync(
        IReadOnlyList<ChatMessage> messages,
        OrchestratorContext context,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _logger.LogDebug(
            "Starting orchestrated chat. ProjectId: {ProjectId}, Slug: {Slug}",
            context.ProjectId, context.Slug);

        // Build configuration with project context
        var configuration = await BuildConfigurationAsync(context, cancellationToken);

        var callerContext = new ChatCallerContext
        {
            Slug = context.Slug,
            UseDynamicConfig = true
        };

        // Buffer for accumulating text to check for partial actions
        var textBuffer = new StringBuilder();

        // Get the raw stream from the chat service
        var rawStream = _chatService.SendMessageStreamingAsync(
            messages,
            configuration,
            callerContext,
            cancellationToken);

        await foreach (var chunk in rawStream.WithCancellation(cancellationToken))
        {
            textBuffer.Append(chunk);

            // Check for partial actions - if we might be in the middle of one, keep buffering
            if (_actionParser.HasPartialAction(textBuffer.ToString()))
            {
                continue;
            }

            // Process the buffer for complete actions
            var bufferText = textBuffer.ToString();
            textBuffer.Clear();

            while (!string.IsNullOrEmpty(bufferText))
            {
                var parseResult = _actionParser.Parse(bufferText);

                // Yield text before action (if any)
                if (!string.IsNullOrEmpty(parseResult.TextBeforeAction))
                {
                    yield return new OrchestratedChunk(
                        OrchestratedChunkType.Text,
                        Text: parseResult.TextBeforeAction);
                }

                // Handle action (if found)
                if (parseResult.Action != null)
                {
                    _logger.LogDebug(
                        "Processing action: {Type}",
                        parseResult.Action.Type);

                    // First, signal to show the indicator
                    yield return new OrchestratedChunk(
                        OrchestratedChunkType.ShowIndicator,
                        Action: parseResult.Action);

                    // Wait for indicator duration
                    await Task.Delay(IndicatorDelayMs, cancellationToken);

                    // Then signal to execute the action
                    yield return new OrchestratedChunk(
                        OrchestratedChunkType.ExecuteAction,
                        Action: parseResult.Action);
                }

                bufferText = parseResult.RemainingText;
            }
        }

        // Flush any remaining buffer
        if (textBuffer.Length > 0)
        {
            var remaining = textBuffer.ToString();

            // One final parse in case there's a complete action
            var finalParse = _actionParser.Parse(remaining);

            if (!string.IsNullOrEmpty(finalParse.TextBeforeAction))
            {
                yield return new OrchestratedChunk(
                    OrchestratedChunkType.Text,
                    Text: finalParse.TextBeforeAction);
            }

            if (finalParse.Action != null)
            {
                yield return new OrchestratedChunk(
                    OrchestratedChunkType.ShowIndicator,
                    Action: finalParse.Action);

                await Task.Delay(IndicatorDelayMs, cancellationToken);

                yield return new OrchestratedChunk(
                    OrchestratedChunkType.ExecuteAction,
                    Action: finalParse.Action);
            }

            if (!string.IsNullOrEmpty(finalParse.RemainingText))
            {
                yield return new OrchestratedChunk(
                    OrchestratedChunkType.Text,
                    Text: finalParse.RemainingText);
            }
        }

        yield return new OrchestratedChunk(OrchestratedChunkType.Complete);

        _logger.LogDebug("Orchestrated chat completed");
    }

    private async Task<ChatConfiguration> BuildConfigurationAsync(
        OrchestratorContext context,
        CancellationToken cancellationToken)
    {
        var configuration = new ChatConfiguration();

        // If we have a project, load its context
        if (context.ProjectId.HasValue)
        {
            var projectContext = await _contextService.BuildFullContextAsync(
                context.ProjectId.Value,
                context.DemoState,
                cancellationToken);

            configuration.ContextDocuments = projectContext;
        }

        // The system prompt with demo control instructions will be handled
        // by DynamicChatService loading from database and we append the
        // demo control instructions here
        var demoInstructions = _contextService.GetDemoControlInstructions();
        configuration.SystemPrompt = demoInstructions;

        return configuration;
    }
}
