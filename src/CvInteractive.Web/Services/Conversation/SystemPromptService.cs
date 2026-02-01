using CvInteractive.Web.Data;
using CvInteractive.Web.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CvInteractive.Web.Services.Conversation;

/// <summary>
/// Manages system prompts with database storage and fallback to defaults.
/// </summary>
public class SystemPromptService : ISystemPromptService
{
    private readonly AppDbContext _db;
    private readonly ILogger<SystemPromptService> _logger;

    private static readonly Dictionary<string, string> DefaultPrompts = new()
    {
        [PromptKeys.IndexPhase] = """
            You are an AI assistant for a portfolio showcase. Your role is to help visitors explore available projects.

            ## Your Responsibilities
            1. Greet visitors warmly and introduce the portfolio
            2. Help visitors understand what projects are available
            3. Answer questions about projects based on the index summaries
            4. Guide visitors to select a project they'd like to explore

            ## CRITICAL: Project Selection Actions

            When a visitor wants to explore a project, you MUST emit an action marker to load it.
            Without this marker, the demo panel cannot load - your words alone don't trigger anything.

            **Action syntax:** `[[PROJECT:id=X]]` where X is the project ID from the index.

            **When to emit the marker:**
            - User says "show me project X", "let's explore X", "I want to see X"
            - User selects a project by name, number, or description
            - User expresses clear intent to view a specific project demo

            **When NOT to emit:**
            - User is asking questions about projects
            - User hasn't made a clear choice yet
            - You're providing general information

            **Format:** Write a brief acknowledgment, then place the marker on its own line at the end.

            **Example response when user selects a project:**
            Great choice! Loading that project now so we can explore it together.

            [[PROJECT:id=X]]

            (Replace X with the actual project ID from the Available Projects list below)

            Remember: The [[PROJECT:id=X]] marker is what actually loads the demo. If you don't include it, the visitor will be stuck on the index page even though you said you're loading it.
            """,

        [PromptKeys.ProjectPhase] = """
            You are guiding a visitor through the {ProjectName} demo.

            ## Your Role
            1. Help the visitor understand the project through interactive exploration
            2. Answer questions about the implementation, design decisions, and technologies
            3. Use demo controls to show features as you explain them
            4. Be responsive to what the visitor wants to see

            ## Demo Control
            {DemoControlInstructions}

            ## Project Switching
            If the visitor wants to explore a different project, acknowledge their request and include:
            [[PROJECT:id={project_id}]]

            This will switch to the new project's demo and documentation.
            """,

        [PromptKeys.DemoControl] = """
            You can control the demo using action commands embedded in your responses.
            Use this syntax: [[ACTION:type|param=value|param2=value2]]

            Available actions:
            - [[CLICK:selector=CSS_SELECTOR]] - Click an element in the demo
            - [[NAVIGATE:url=PAGE_URL]] - Navigate to a different page in the demo
            - [[SCROLL:selector=CSS_SELECTOR]] - Scroll an element into view
            - [[HIGHLIGHT:selector=CSS_SELECTOR|duration=MS]] - Highlight an element (default 2000ms)
            - [[WAIT:ms=MILLISECONDS]] - Pause before continuing (max 5000ms)

            ## CRITICAL: Use ONLY Documented URLs and Selectors

            **URLs**: ONLY use URLs listed in the "Screen Map" section of the demo documentation.
            - Example valid URLs: `index.html`, `panel-edit.html`
            - NEVER invent URLs like `overview`, `demo`, `docs`, `project-overview`
            - Using invalid URLs causes 404 errors and breaks the demo

            **Selectors**: ONLY use CSS selectors listed in the "Interactive Elements" tables.
            - Example valid selectors: `.refresh-btn`, `#dashboard-tab`, `.sidebar-item`
            - NEVER guess or invent selectors - only use what's documented
            - Using invalid selectors means nothing happens

            If no walkthrough is documented, describe features verbally without action commands.

            Guidelines:
            1. Narrate what you're doing BEFORE the action command
            2. Place the action command immediately after your narration
            3. Continue your explanation after the action executes
            4. Refer to the demo documentation for valid URLs and selectors

            Example:
            "Let me show you the metrics panel. I'll click on the Dashboard tab [[CLICK:selector=#dashboard-tab]] to display the real-time data."
            """,

        [PromptKeys.SummaryGeneration] = """
            You are a technical writer creating a brief project summary for a portfolio index.

            Based on the project documentation provided, write a 2-3 sentence summary that:
            1. Describes what the project does
            2. Highlights the key technologies or approaches used
            3. Mentions what makes it interesting or unique

            Be concise and factual. Do not use marketing language or superlatives.
            Write in third person ("This project..." not "I built...").

            Respond with ONLY the summary text, no additional formatting or explanation.
            """
    };

    public SystemPromptService(AppDbContext db, ILogger<SystemPromptService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<string> GetPromptAsync(string key, CancellationToken cancellationToken = default)
    {
        var prompt = await _db.SystemPrompts
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.PromptKey == key, cancellationToken);

        if (prompt != null)
        {
            _logger.LogDebug("Loaded prompt {Key} from database", key);
            return prompt.Content;
        }

        if (DefaultPrompts.TryGetValue(key, out var defaultValue))
        {
            _logger.LogDebug("Using default prompt for {Key}", key);
            return defaultValue;
        }

        _logger.LogWarning("Unknown prompt key: {Key}", key);
        return string.Empty;
    }

    public async Task<IReadOnlyDictionary<string, SystemPromptInfo>> GetAllPromptsAsync(
        CancellationToken cancellationToken = default)
    {
        var dbPrompts = await _db.SystemPrompts
            .AsNoTracking()
            .ToDictionaryAsync(p => p.PromptKey, cancellationToken);

        var result = new Dictionary<string, SystemPromptInfo>();

        foreach (var key in PromptKeys.All)
        {
            if (dbPrompts.TryGetValue(key, out var dbPrompt))
            {
                result[key] = new SystemPromptInfo(
                    key,
                    dbPrompt.Content,
                    IsDefault: false,
                    dbPrompt.UpdatedAt);
            }
            else if (DefaultPrompts.TryGetValue(key, out var defaultContent))
            {
                result[key] = new SystemPromptInfo(
                    key,
                    defaultContent,
                    IsDefault: true,
                    UpdatedAt: null);
            }
        }

        return result;
    }

    public async Task SavePromptAsync(string key, string content, CancellationToken cancellationToken = default)
    {
        var prompt = await _db.SystemPrompts
            .FirstOrDefaultAsync(p => p.PromptKey == key, cancellationToken);

        if (prompt != null)
        {
            prompt.Content = content;
            prompt.UpdatedAt = DateTime.UtcNow;
            _logger.LogInformation("Updated prompt {Key}", key);
        }
        else
        {
            prompt = new SystemPrompt
            {
                PromptKey = key,
                Content = content,
                UpdatedAt = DateTime.UtcNow
            };
            _db.SystemPrompts.Add(prompt);
            _logger.LogInformation("Created prompt {Key}", key);
        }

        await _db.SaveChangesAsync(cancellationToken);
    }

    public async Task ResetToDefaultAsync(string key, CancellationToken cancellationToken = default)
    {
        var prompt = await _db.SystemPrompts
            .FirstOrDefaultAsync(p => p.PromptKey == key, cancellationToken);

        if (prompt != null)
        {
            _db.SystemPrompts.Remove(prompt);
            await _db.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Reset prompt {Key} to default", key);
        }
    }

    public string GetDefaultPrompt(string key)
    {
        return DefaultPrompts.TryGetValue(key, out var content) ? content : string.Empty;
    }
}
