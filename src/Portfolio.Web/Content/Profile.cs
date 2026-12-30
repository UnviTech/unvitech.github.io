namespace Portfolio.Web.Content;

/// <summary>All the text on the site. Edit this file to update the portfolio.</summary>
public static class Profile
{
    public const string Email = "unaidevcoding@gmail.com";
    public const string GitHub = "https://github.com/UnviTech";
    public const string LinkedIn = "https://www.linkedin.com/in/unaivdev/";

    public static IReadOnlyList<Project> Projects { get; } =
    [
        new("Unova",
            new(2026, 7, 1),
            "July 2026 to now",
            "Library management: catalogue, physical copies, shelf locations, reservations and stock counts. A REST API with a Blazor front end for readers and staff.",
            "Two people can’t reserve the same copy, even at the same instant. A unique index in SQL Server enforces it, not just the application code. A background service releases reservations nobody collects within three days.",
            "img/unova.svg",
            "https://github.com/UnviTech/Unova",
            ["C#", "ASP.NET Core", "Blazor", "EF Core", "SQL Server"],
            [
                new("Home", "img/unova-home.png", "Unova home page with books ready to collect and the latest additions", 847, 528),
                new("Dark catalogue", "img/unova-dark.png", "Unova book catalogue in its dark theme", 847, 528),
                new("Admin panel", "img/unova-admin.png", "Unova admin panel with active reservations and how full each location is", 847, 528),
            ],
            []),

        new("Cuentia",
            new(2026, 9, 1),
            "September 2026 to now",
            "Personal and shared expenses for two people, in one place. Split a cost in half, by percentage or give it all to one person, and Cuentia works out who owes whom.",
            "The Blazor WebAssembly client and the API share the same data classes, so a change that breaks one of them fails at compile time. It runs in Spanish, Catalan and English.",
            "img/cuentia.svg",
            "https://github.com/UnviTech/Cuentia",
            ["C#", "ASP.NET Core", "Blazor", "EF Core", "SQL Server"],
            [
                new("Monthly spending", "img/cuentia-expenses.png", "Cuentia showing a month of spending with one bar per day", 1280, 1000),
                new("Planned expenses", "img/cuentia-planned.png", "Cuentia showing the money left this month after planned payments", 1280, 940),
            ],
            []),

        new("Taller",
            new(2026, 12, 1),
            "December 2026",
            "A Linux desktop panel for everyday .NET work. It runs SQL Server in Docker, starts projects, follows their logs, and handles backups and EF Core migrations from one window.",
            "Restoring a database is the risky part, so Taller never does it without a way back.",
            "img/taller.svg",
            "https://github.com/UnviTech/Taller",
            ["C#", "Avalonia", "EF Core", "SQL Server", "Docker"],
            [],
            [
                "Verify the backup. If it’s damaged, stop.",
                "Save a copy of the current database.",
                "Restore the backup.",
                "If the restore fails, bring the saved copy back.",
            ]),

        new("Recado",
            new(2026, 12, 1),
            "December 2026 to now",
            "A lightweight desktop HTTP client for testing APIs, built with AI assistance. It’s one native Linux program, with no embedded browser.",
            "Requests live in plain .http files, the same ones JetBrains Rider uses, so they sit in Git next to the code. Recado can also save a login token and reuse it in later requests.",
            "img/recado.svg",
            "https://github.com/UnviTech/Recado",
            ["Rust", "egui"],
            [new("Login request", "img/recado-login.png", "Recado sending a login request and showing the JSON response", 847, 529)],
            []),
    ];

    public static IReadOnlyList<Milestone> Milestones { get; } =
    [
        new("June 2026 to now", "Junior .NET Developer, internship", "Aliernet, Barcelona",
            "Business software with VB.NET, SQL Server and T-SQL."),
        new("2025 to now", "Higher diploma in Cross-Platform App Development", "Institut Gabriela Mistral"),
        new("2023 to 2025", "Intermediate diploma in Computing", "Institut Gabriela Mistral"),
    ];

    public static IReadOnlyList<Milestone> Courses { get; } =
    [
        new("May 2026", "Building RESTful Web APIs with ASP.NET Core", "Udemy"),
        new("December 2025", "React: from zero to expert", "Udemy"),
        new("October 2025", "JavaScript from scratch", "MoureDev"),
    ];

    public static IReadOnlyList<SkillGroup> Skills { get; } =
    [
        new("Languages", "C#, T-SQL, VB.NET, JavaScript, TypeScript, PHP, Rust"),
        new("Back end", "ASP.NET Core, EF Core, Identity and JWT, OpenAPI, Laravel"),
        new("Front end and desktop", "Blazor, React, HTML and CSS, Avalonia"),
        new("Data and tools", "SQL Server, MySQL, Docker, Git, Linux, JetBrains Rider"),
    ];
}
