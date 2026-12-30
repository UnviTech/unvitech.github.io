namespace Portfolio.Web.Content;

public enum ProjectOrder { Started, StartedDescending, Name }

/// <summary>The query a visitor builds in the Projects section.</summary>
public sealed record ProjectQuery(string? Technology = null, ProjectOrder Order = ProjectOrder.Started)
{
    public IReadOnlyList<Project> Run(IEnumerable<Project> projects)
    {
        var rows = Technology is null
            ? projects
            : projects.Where(project => project.Stack.Contains(Technology));

        return
        [
            .. Order switch
            {
                ProjectOrder.StartedDescending => rows.OrderByDescending(project => project.Started),
                ProjectOrder.Name => rows.OrderBy(project => project.Name, StringComparer.Ordinal),
                _ => rows.OrderBy(project => project.Started),
            },
        ];
    }
}
