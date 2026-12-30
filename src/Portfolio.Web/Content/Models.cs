namespace Portfolio.Web.Content;

public sealed record Screenshot(string Label, string Src, string Alt, int Width, int Height);

public sealed record Project(
    string Name,
    DateOnly Started,
    string Dates,
    string Summary,
    string Highlight,
    string Logo,
    string Repository,
    IReadOnlyList<string> Stack,
    IReadOnlyList<Screenshot> Screenshots,
    IReadOnlyList<string> Steps)
{
    /// <summary>Selects the colour theme in app.css.</summary>
    public string Theme => Name.ToLowerInvariant();
}

public sealed record Milestone(string Dates, string Title, string Place, string? Detail = null);

public sealed record SkillGroup(string Name, string Items);
