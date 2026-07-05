# Paraiso Roleplay Launcher

Modern Windows desktop launcher for the **Paraiso Roleplay** SA:MP server
(`217.216.53.55:7777`), built with **C# / WPF / .NET 8** using the **MVVM** pattern.

![Launcher](docs/screenshot.png)

## Features

- Professional dark-theme UI with custom title bar (minimize / maximize / close, drag, double-click maximize)
- **Live server status** — online/offline indicator, player count, ping with mini graph (native SA:MP UDP query, no third-party services)
- **Recent players** list straight from the server
- **Launch button** — saves your username, auto-detects GTA SA / SA:MP and connects directly into the server
- **News / announcements** feed from the website API (with built-in fallback content until the API is live)
- Quick links: Discord, Store, UCP (coming soon), Forums, GTA Folder, Support
- Settings page: game directory (browse + auto detect), launch preferences, verify files / repair installation
- Update check on startup with status shown in the bottom bar
- Username and preferences persisted in `%AppData%\ParaisoLauncher\settings.json`

## Requirements

- Windows 10/11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (or newer) to build
- Visual Studio 2022+ (optional — the CLI works too)

## Build & Run

```powershell
# from the repository root
dotnet build ParaisoLauncher.sln -c Release
dotnet run --project src
```

The executable is produced at
`src/bin/Release/net8.0-windows/ParaisoLauncher.exe`.

### Publish a self-contained exe

```powershell
dotnet publish src -c Release -r win-x64 --self-contained `
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
```

## Configuration

All static configuration lives in
[`src/appsettings.json`](src/appsettings.json)
(copied next to the exe at build time):

| Section | Purpose |
|---------|---------|
| `Server` | SA:MP server name, host, port and status refresh interval |
| `Links`  | Website / Forums / Discord / Store / Support / Rules / UCP URLs |
| `Api`    | Website API base URL and endpoints (news, version, file manifest) |

## Project structure

```
src/
├── App.xaml(.cs)          # startup, DI container, global resources
├── MainWindow.xaml(.cs)   # shell: custom title bar, sidebar, status bar
├── appsettings.json       # static configuration
├── Assets/                # images & icons (logo, hero art, app icon)
├── Converters/            # XAML value converters
├── Models/                # LauncherConfig, ServerStatus, NewsItem, UserSettings
├── Services/              # business logic (interface + implementation pairs)
│   ├── ServerService      #   SA:MP UDP query: status, players, ping
│   ├── GameService        #   GTA/SA:MP detection + game launch
│   ├── SettingsService    #   user settings persistence
│   ├── NewsService        #   news/announcements from the website API
│   ├── UpdateService      #   launcher update check + file verification
│   └── LinkService        #   open URLs / folders
├── Themes/                # Colors, Controls, Buttons resource dictionaries
├── ViewModels/            # MainViewModel + one view model per page
└── Views/                 # Home, News, Settings, Support pages
```

### Architecture notes

- **MVVM** throughout (CommunityToolkit.Mvvm): views bind to view models, no logic in code-behind except window chrome.
- **Services behind interfaces**, wired via `Microsoft.Extensions.DependencyInjection` in `App.xaml.cs` — swapping or extending (multiple servers, website login, anti-cheat hooks) means adding a service, not rewriting pages.
- The website API is optional at runtime: news falls back to bundled entries and the update check silently passes while the API is offline.

### Replacing placeholder artwork

Drop the real artwork into `src/Assets/Images/`
(`logo.png`, `hero.jpg`, news thumbnails) and reference it from
`MainWindow.xaml` / `HomeView.xaml` — gradient placeholders currently mark
those spots.

## Roadmap hooks

The structure already anticipates: website login (UCP), character selection,
premium display, admin announcements, event countdowns, screenshot gallery and
multiple servers (make `ServerConfig` a list + a server picker view model).
