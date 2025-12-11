# Getting Started

## Overview
DeckSim is a Windows WPF app (net9.0-windows) that presents a DJ deck UI, accepts keyboard and gamepad input (including analog jog control), and provides an installer + in-app updater. Initial target is DDJ-FLX6 emulation, but the architecture is controller-agnostic.

## Prerequisites
- .NET 9 SDK on Windows.
- Optional: Xbox/compatible gamepad for analog stick + buttons.
- Optional: `GH_TOKEN` with `repo` scope if publishing releases.

## Build and run
```powershell
dotnet build DeckSim/DeckSim.csproj
```
Run from `DeckSim/bin/Debug/net9.0-windows/DeckSim.exe` (or publish a Release build).

## Repo layout
- `DeckSim/` — WPF app.
  - `Services/` — bindings, jog engine, gamepad watcher, updater, self-replacer.
  - `Views/` — binding dialog UI.
  - `Drivers/` — virtual driver stub.
- `publish-to-github.ps1` — builds single-file installer and uploads it as `decksim_installer.exe` to a GitHub release.
- `wiki/` — documentation (edit alongside code).

## Core behaviors (from project charter)
- Right-click any deck control to assign keyboard or gamepad button binding; supports analog sources.
- Jog wheels can be driven via analog sticks (LB toggles decks 1/3, RB toggles 2/4) or Shift+1/2/3/4 + mouse X.
- Help → “Update from Github” downloads the latest `decksim_installer.exe` asset from releases and self-updates.
- Publish script must produce a single EXE installer named `decksim_installer.exe`.
- Virtual deck driver should surface the deck to Rekordbox like a real controller (currently stubbed; see `virtual-driver-notes.md`).
