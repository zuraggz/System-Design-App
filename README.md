# System Sim

**Cisco Packet Tracer, but for system design.** System Sim is a desktop app (Windows, macOS, Linux) for sketching a system's architecture on a canvas: clients, load balancers, servers, caches, databases and the arrows between them. You'll also be able to open each component to design its internals, then send a request through the system and watch it step from hop to hop.

> **Work in progress.** It's a learning project. Today you can draw high-level diagrams and export them as images. Drill-down views and simulation mode are on the [roadmap](#roadmap).

![An example diagram: Client, DNS, Load Balancer, two Servers, Cache and SQL Database](docs/example-diagram.png)

*An example diagram, saved with File > Export as PNG.*

## What works today

- **Component catalog:** 15 components in four groups, each with its own icon.
- **Drag and drop:** drag a component from the sidebar onto the canvas, then drag it to move it.
- **Arrows:** hover a box and drag the dot on its right edge to another box. An arrow means "sends requests to".
- **Select and delete:** click a box or an arrow, then press Delete.
- **Pan and zoom:** drag empty space (or use the middle mouse button) to pan. Scroll the mouse wheel to zoom (25% to 250%).
- **Light and dark theme:** File > Settings: Light, Dark or Match system. Your choice is remembered.
- **Export as PNG:** File > Export as PNG saves the whole diagram, cropped to its content, at 2x resolution.

### Components

| Group | Components |
|---|---|
| Clients | Client |
| Edge | DNS, CDN, Load Balancer, API Gateway |
| Services | Server, Auth Service, Rate Limiter, Notification Service, External API |
| Data | Cache, SQL Database, NoSQL Database, Object Storage, Search Index |

## Getting started

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/zuraggz/System-Design-App.git
cd System-Design-App
dotnet run --project src/SystemSim.App
```

To run the tests:

```bash
dotnet test
```

## Keyboard shortcuts

| Action | Shortcut |
|---|---|
| Delete the selected box or arrow | Delete |
| Zoom in | Ctrl + = |
| Zoom out | Ctrl + - |
| Reset zoom to 100% | Ctrl + 0 |
| Settings | Ctrl + , |

## Built with

- C# and .NET 10
- [Avalonia UI](https://avaloniaui.net/) 12 with the Fluent theme
- MVVM with [CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet)
- A hand-built canvas (no node-editor library)
- xUnit v3 for tests

## Project layout

```
src/
  SystemSim.Core/          plain C# model and logic, no UI code (the component catalog today;
                           simulation and the project file format later)
  SystemSim.App/           the Avalonia desktop app: windows, view models, the canvas,
                           icons and themes
tests/
  SystemSim.Core.Tests/    xUnit tests for SystemSim.Core
docs/                      images for this README
```

## Roadmap

- [x] High-level canvas: drag in, move, connect, select, delete, pan, zoom
- [x] Flat vector icons, light and dark theme, export as PNG
- [ ] Rename components; properties panel (cache hit rate, rate limit)
- [ ] Save and open projects (`.sysim` files), recent files, autosave
- [ ] Drill-down views: class diagrams, API endpoints, database schema
- [ ] Simulation mode: send one request and step through it hop by hop, with an event list such as "Load Balancer picked Server 2 (round robin)" or "Cache miss"
