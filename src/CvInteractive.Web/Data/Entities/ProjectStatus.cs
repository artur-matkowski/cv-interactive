namespace CvInteractive.Web.Data.Entities;

/// <summary>
/// Status of a project in the portfolio system.
/// </summary>
public enum ProjectStatus
{
    /// <summary>
    /// Project is being set up and is not publicly visible.
    /// </summary>
    Draft = 0,

    /// <summary>
    /// Project is live and accessible to visitors.
    /// </summary>
    Live = 1,

    /// <summary>
    /// Project has been archived and is no longer accessible.
    /// </summary>
    Archived = 2
}
