using System.Runtime.CompilerServices;
using System.Text;
using CvInteractive.Web.Services.Conversation;

namespace CvInteractive.Web.Services;

/// <summary>
/// Orchestrates chat interactions with demo control and phase management.
/// </summary>
public class ChatOrchestrator : IChatOrchestrator
{
    private readonly IChatService _chatService;
    private readonly IProjectContextService _contextService;
    private readonly IConversationStateService _conversationState;
    private readonly IPhasedContextBuilder _phasedContextBuilder;
    private readonly IPhaseDetectorService _phaseDetector;
    private readonly ISummaryService _summaryService;
    private readonly IActionParser _actionParser;
    private readonly ILogger<ChatOrchestrator> _logger;

    // Indicator display duration in milliseconds
    private const int IndicatorDelayMs = 1000;

    public ChatOrchestrator(
        IChatService chatService,
        IProjectContextService contextService,
        IConversationStateService conversationState,
        IPhasedContextBuilder phasedContextBuilder,
        IPhaseDetectorService phaseDetector,
        ISummaryService summaryService,
        IActionParser actionParser,
        ILogger<ChatOrchestrator> logger)
    {
        _chatService = chatService;
        _contextService = contextService;
        _conversationState = conversationState;
        _phasedContextBuilder = phasedContextBuilder;
        _phaseDetector = phaseDetector;
        _summaryService = summaryService;
        _actionParser = actionParser;
        _logger = logger;
    }

    public async IAsyncEnumerable<OrchestratedChunk> ProcessStreamAsync(
        string sessionId,
        string userMessage,
        OrchestratorContext context,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _logger.LogDebug(
            "Starting session-based chat. Session: {SessionId}, Slug: {Slug}",
            sessionId, context.Slug);

        // Get or create conversation state
        var state = _conversationState.GetOrCreate(sessionId);

        _logger.LogInformation(
            "ProcessStreamAsync: Session={SessionId}, CurrentPhase={Phase}, ProjectId={ProjectId}",
            sessionId, state.CurrentPhase, state.SelectedProjectId);

        // Add user message
        _conversationState.AddUserMessage(sessionId, userMessage);

        // Build phase-appropriate context with error handling
        PhasedContext? phasedContext = null;
        Exception? contextError = null;
        try
        {
            phasedContext = await _phasedContextBuilder.BuildContextAsync(
                state, context.DemoState, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to build context for session {SessionId}", sessionId);
            contextError = ex;
        }

        // Handle context build failure gracefully
        if (contextError != null || phasedContext == null)
        {
            yield return new OrchestratedChunk(OrchestratedChunkType.Text,
                Text: "I apologize, but I encountered an error preparing my response. Please try again.");
            yield return new OrchestratedChunk(OrchestratedChunkType.Complete);
            yield break;
        }

        var configuration = new ChatConfiguration
        {
            SystemPrompt = phasedContext.SystemPrompt,
            ContextDocuments = phasedContext.ContextDocuments
        };

        var callerContext = new ChatCallerContext
        {
            Slug = context.Slug,
            UseDynamicConfig = true
        };

        // Get messages for LLM
        var messages = state.GetChatMessages();

        // Track full response for state update and detected project
        var fullResponse = new StringBuilder();
        int? detectedProjectId = null;

        // Stream and process response
        await foreach (var chunk in ProcessResponseStreamAsync(
            messages, configuration, callerContext, cancellationToken))
        {
            if (chunk.Type == OrchestratedChunkType.Text && chunk.Text != null)
            {
                fullResponse.Append(chunk.Text);
            }
            else if (chunk.Type == OrchestratedChunkType.ProjectSelected && chunk.ProjectId.HasValue)
            {
                // Track project selection for phase transition handling
                detectedProjectId = chunk.ProjectId.Value;
            }
            yield return chunk;
        }

        // Store assistant response
        var responseText = fullResponse.ToString();
        _conversationState.AddAssistantMessage(sessionId, responseText);

        // Handle phase transition if project was selected
        if (detectedProjectId.HasValue)
        {
            _logger.LogInformation(
                "Phase transition triggered: Session={SessionId}, NewPhase={Phase}, ProjectId={ProjectId}",
                sessionId, ConversationPhase.ProjectSelected, detectedProjectId.Value);

            var transition = new PhaseTransition(ConversationPhase.ProjectSelected, detectedProjectId.Value);
            await HandlePhaseTransitionAsync(sessionId, state, transition, cancellationToken);
        }

        yield return new OrchestratedChunk(OrchestratedChunkType.Complete);

        _logger.LogDebug("Session-based chat completed for {SessionId}", sessionId);
    }

    public async IAsyncEnumerable<OrchestratedChunk> ProcessStreamAsync(
        IReadOnlyList<ChatMessage> messages,
        OrchestratorContext context,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _logger.LogDebug(
            "Starting legacy chat. ProjectId: {ProjectId}, Slug: {Slug}",
            context.ProjectId, context.Slug);

        // Build configuration with project context (legacy flow)
        var configuration = await BuildLegacyConfigurationAsync(context, cancellationToken);

        var callerContext = new ChatCallerContext
        {
            Slug = context.Slug,
            UseDynamicConfig = true
        };

        await foreach (var chunk in ProcessResponseStreamAsync(
            messages, configuration, callerContext, cancellationToken))
        {
            yield return chunk;
        }

        yield return new OrchestratedChunk(OrchestratedChunkType.Complete);

        _logger.LogDebug("Legacy chat completed");
    }

    private async IAsyncEnumerable<OrchestratedChunk> ProcessResponseStreamAsync(
        IReadOnlyList<ChatMessage> messages,
        ChatConfiguration configuration,
        ChatCallerContext callerContext,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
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

            // Emit raw chunk for debugging (before any processing)
            yield return new OrchestratedChunk(OrchestratedChunkType.RawText, Text: chunk);

            // Check for partial actions or project markers - if we might be in the middle of one, keep buffering
            if (_actionParser.HasPartialAction(textBuffer.ToString()) ||
                _phaseDetector.HasPartialMarker(textBuffer.ToString()))
            {
                continue;
            }

            // Process the buffer for complete actions
            var bufferText = textBuffer.ToString();
            textBuffer.Clear();

            await foreach (var processedChunk in ProcessBufferedTextAsync(bufferText, cancellationToken))
            {
                yield return processedChunk;
            }
        }

        // Flush any remaining buffer
        if (textBuffer.Length > 0)
        {
            var remaining = textBuffer.ToString();
            await foreach (var finalChunk in ProcessBufferedTextAsync(remaining, cancellationToken))
            {
                yield return finalChunk;
            }
        }
    }

    private async IAsyncEnumerable<OrchestratedChunk> ProcessBufferedTextAsync(
        string bufferText,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        while (!string.IsNullOrEmpty(bufferText))
        {
            // Detect project marker BEFORE stripping (so we can emit ProjectSelected)
            var transition = _phaseDetector.DetectTransition(bufferText);
            if (transition?.TargetProjectId != null)
            {
                _logger.LogDebug("Detected project marker in stream: {ProjectId}", transition.TargetProjectId);
                yield return new OrchestratedChunk(
                    OrchestratedChunkType.ProjectSelected,
                    ProjectId: transition.TargetProjectId);
            }

            // Strip the marker from displayed text
            var cleanedText = _phaseDetector.StripMarker(bufferText);
            bufferText = cleanedText;

            if (string.IsNullOrEmpty(bufferText))
            {
                break;
            }

            var parseResult = _actionParser.Parse(bufferText);

            // Yield text before action (if any)
            if (!string.IsNullOrEmpty(parseResult.TextBeforeAction))
            {
                yield return new OrchestratedChunk(
                    OrchestratedChunkType.Text,
                    Text: parseResult.TextBeforeAction);
            }

            // Handle demo action (if found and not a project selection)
            if (parseResult.Action != null && parseResult.Action.Type != DemoActionType.SelectProject)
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

    private async Task HandlePhaseTransitionAsync(
        string sessionId,
        ConversationState state,
        PhaseTransition transition,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Phase transition for session {SessionId}: {OldPhase} -> {NewPhase}, ProjectId: {ProjectId}",
            sessionId, state.CurrentPhase, transition.NewPhase, transition.TargetProjectId);

        // If switching from an existing project, create checkpoint and summarize
        if (state.CurrentPhase != ConversationPhase.Index && state.SelectedProjectId.HasValue)
        {
            var checkpointIndex = state.LastCheckpoint?.MessageIndex ?? 0;
            var currentIndex = state.Messages.Count;

            if (currentIndex > checkpointIndex)
            {
                // Summarize the conversation segment
                var summary = await _summaryService.SummarizeAsync(
                    state.Messages, checkpointIndex, currentIndex, cancellationToken);

                // Create checkpoint and potentially rewind
                _conversationState.CreateCheckpoint(sessionId);
            }
        }

        // Transition to new phase
        _conversationState.TransitionPhase(sessionId, transition.NewPhase, transition.TargetProjectId);

        // Create checkpoint at the new state
        _conversationState.CreateCheckpoint(sessionId);
    }

    private async Task<ChatConfiguration> BuildLegacyConfigurationAsync(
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

        // Add demo control instructions
        var demoInstructions = _contextService.GetDemoControlInstructions();
        configuration.SystemPrompt = demoInstructions;

        return configuration;
    }
}
