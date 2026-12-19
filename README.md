# Nouri Web

ASP.NET Core MVC (.NET 10) client for Nouri, styled with Tailwind CSS v4. It talks to the Spring Boot API in `../backend`.

## Prerequisites

- .NET 10 SDK
- Node.js 20+ (only used to build the CSS; nothing Node-related runs in production)

## Configuration

| Setting | Where it's set | On a published site (environment variable) |
| --- | --- | --- |
| `NouriApi:BaseUrl`: where the Spring API runs | `appsettings.Development.json` (local backend) or `appsettings.Production.json` (deployed backend) | `NouriApi__BaseUrl`, only to override the file |
| `Firebase:WebApiKey`: used to sign users in | `dotnet user-secrets` (below), for both modes | `Firebase__WebApiKey` |

The app won't start if either is missing. It stops with a message saying which setting to add.

**Setting the Firebase key (once per machine):** copy the **Web API Key** from the Firebase console (Project settings → General). Then, in this folder, run:

```bash
dotnet user-secrets set "Firebase:WebApiKey" "<paste the key>"
dotnet user-secrets list    # shows this project's secrets
```

User-secrets are stored in your user profile, not in the project folder, so the key can't be committed, published or zipped by accident. Each teammate runs this command on their own machine.

## Run it

There are two modes. Each is a launch profile in `Properties/launchSettings.json`:

| Mode | Command | Backend |
| --- | --- | --- |
| dev | `dotnet watch` | The one on your computer (`http://localhost:8080`), which has to be running |
| production | `dotnet run --launch-profile production` | The deployed one. Nothing else to start |

Both open on `http://localhost:5226`, so run one at a time. In an IDE, pick the profile next to the Run button.

**While you work on the code, use dev.** The first run installs the npm packages and generates `wwwroot/css/app.css`. It then starts the app along with a Tailwind watcher. When you edit a view or `Styles/app.css`, the CSS rebuilds and `dotnet watch` updates the browser.

Your IDE's Run button (Rider, VS Code, Visual Studio) works the same way with the dev profile, because the watcher starts with the app in the Development environment. In production mode the CSS is built once, when the app starts.

## Build and publish

```bash
dotnet build                # Debug: readable CSS
dotnet publish -c Release   # minified CSS; package.json and node_modules stay out of the output
dotnet clean                # also deletes the generated CSS
```

## Project structure

Each role has its own **area**: a folder with its own controllers, views and models. Code both roles use stays outside.

| Folder | What's in it |
| --- | --- |
| `Areas/Restaurant/` | Everything only restaurants see, under `/Restaurant/...` |
| `Areas/Admin/` | Everything only admins see, under `/Admin/...` |
| `Controllers/`, `Views/` | Pages for everyone: login, sign-up, home. `Views/Shared` has the layouts |
| `Views/Shared/Dashboard/` | The dashboard's components: sidebar link, account card, notification panel, page header |
| `Models/Api/` | The JSON the Spring API sends and receives |
| `Services/` | Firebase sign-in, the login cookie and the API client |

Every controller in the Restaurant area inherits from `RestaurantControllerBase`, which is what keeps other roles out. Pages that need a finished profile also have `[RequireProfile]`. The Admin area works the same way with `AdminControllerBase`. Admins have no profile, so it has no `[RequireProfile]`. Its three list pages (restaurant categories, food categories, food tags) share `NamedListControllerBase` and `Views/Shared/NamedList.cshtml`.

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
