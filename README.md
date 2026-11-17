# Nouri Web

ASP.NET Core MVC (.NET 10) client for Nouri, styled with Tailwind CSS v4. It talks to the Spring Boot API in `../backend`.

## Prerequisites

- .NET 10 SDK
- Node.js 20+ (only used to build the CSS; nothing Node-related runs in production)

## Run it

```bash
dotnet watch
```

That's the only command. The first run installs the npm packages and generates `wwwroot/css/app.css`. It then starts the app along with a Tailwind watcher. When you edit a view or `Styles/app.css`, the CSS rebuilds and `dotnet watch` updates the browser.

Your IDE's Run button (Rider, VS Code, Visual Studio) works the same way, because the watcher starts with the app in the Development environment.

## Build and publish

```bash
dotnet build                # Debug: readable CSS
dotnet publish -c Release   # minified CSS; package.json and node_modules stay out of the output
dotnet clean                # also deletes the generated CSS
```

## How the Tailwind integration works

| Piece | Where | What it does |
| --- | --- | --- |
| `NpmInstall` target | `Nouri.Web.csproj` | Runs `npm install` on the first build and when `package.json` or `package-lock.json` changes |
| `TailwindBuild` target | `Nouri.Web.csproj` | Compiles `Styles/app.css` before every build. Skipped when no view or style changed. Minified in Release |
| `TailwindWatcher` | `Infrastructure/TailwindWatcher.cs` | Development only. Runs `tailwindcss --watch` next to the app and stops when the app stops |
| npm scripts | `package.json` | `npm run css:watch` / `npm run css:build` if you ever want to run Tailwind on its own |

## Styling rules

- Colors and corner radii are design tokens in `Styles/app.css`. They're shared with the Android app, so change both together.
- Use the semantic classes (`bg-primary`, `text-muted-foreground`, `border-input`), not raw palette classes like `bg-green-700`. That keeps dark mode and Android in sync.
- Tailwind only sees class names written out in full. `bg-@color` won't work; map values to complete class strings instead.
- Never edit `wwwroot/css/app.css`. It's generated and git-ignored.
