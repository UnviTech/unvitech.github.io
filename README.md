# unvitech.github.io

My portfolio: a Blazor WebAssembly PWA on .NET 10, hosted on GitHub Pages.

## Run it

```bash
dotnet watch --project src/Portfolio.Web
```

## Change the content

- Projects, experience, courses and skills: `src/Portfolio.Web/Content/Profile.cs`
- Introduction and contact text: `src/Portfolio.Web/App.razor`
- Page title and link preview: `src/Portfolio.Web/wwwroot/index.html`

## Publish it

Each push to `main` publishes the site through `.github/workflows/deploy.yml`. In the repository
settings, **Pages > Source** must be set to **GitHub Actions**.

`tools/Portfolio.Prerender` runs after `dotnet publish`. It renders the page to HTML, so visitors
and search engines get the content before WebAssembly loads.

To build the same output locally:

```bash
dotnet publish src/Portfolio.Web -c Release -o publish
dotnet run --project tools/Portfolio.Prerender -c Release -- publish/wwwroot
```
