namespace CvInteractive.Web.Data.Entities;

/// <summary>
/// Type of documentation file.
/// </summary>
public enum DocType
{
    /// <summary>
    /// Demo documentation (DEMO.md) - navigation hints and walkthrough steps.
    /// </summary>
    Demo = 0,

    /// <summary>
    /// Technical documentation - architecture, features, implementation details.
    /// </summary>
    Technical = 1
}
