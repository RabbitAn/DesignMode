# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build & Run

```bash
dotnet build DesignMode.sln                    # Build entire solution
dotnet run --project DesignMode                 # Run the main entry point
dotnet build <ProjectName>                      # Build a single project (e.g. AbstractFactory, StrategyMode)
```

No test projects exist. No linter is configured.

## Solution Structure

This is a .NET 10 C# design patterns learning project. The solution (`DesignMode.sln`) contains five console app projects — one entry point and four pattern libraries:

- **DesignMode** — Main executable, references all other projects. Entry point in `Program.cs` demonstrates each pattern.
- **AbstractFactory** — Abstract Factory pattern. `IDeviceFactory` creates `DeviceBase` subclasses (e.g. `TestDevice`). Includes a `Device` POCO and `DeviceType` enum for domain modeling.
- **StrategyMode** — Strategy pattern. `IDevice` interface with `ConnectAsync`/`ExecutionAsync`/`DisconnectAsync`. Concrete strategies like `AirtightDevice` and `TightenDevice` are passed to `Main.ConnDevice()`.
- **ObserverDesign** — Classic Observer pattern. `INewPublish` (subject) manages `IObserve` subscribers (`EolTest`, `PhotographicEquipment`). Notification fires when `Message` property is set.
- **ObserverAction** — Observer pattern using C# `Action<T>` delegates. `INoticafitionChannel<T>` implementations (`MsiComputer`, `DellComputer`) are wired via `Action<Computer>` multicast delegate through `ComputerMonitor`.

All projects target `net10.0` with implicit usings and nullable enabled. Each pattern project is self-contained in its own namespace matching the project name. The `ObserverAction` project has `RootNamespace` set to `Observer` in its csproj.
