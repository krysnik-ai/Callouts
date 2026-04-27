[Русский](../ru/ARCHITECTURE.md) | [English](ARCHITECTURE.md)

# Architecture

## Overview

CalloutsT is implemented as a compact EPLAN add-in with clear separation of responsibilities:

- add-in lifecycle and ribbon integration
- command entry points
- interactive user placement
- settings storage and editing
- optional debug instrumentation

This already looks like a product-oriented architecture rather than a one-off script.

## Module breakdown

### 1. AddIn.cs
Responsible for add-in lifecycle hooks and ribbon UI registration.

Main responsibilities:
- create the ribbon tab, group, and commands
- select the icon depending on light or dark theme
- enable load on startup
- pass the original assembly path into the settings subsystem

Why it matters:  
This is the integration boundary between EPLAN and the product.

### 2. Action.cs
Main entry point for the `Callout` command.

Main responsibilities:
- load settings
- resolve current project and page
- validate selection
- resolve the selected `ViewPart`
- determine the parent `ViewPlacement`
- extract scale and geometry
- start the EPLAN interaction with runtime parameters

Why it matters:  
This layer gathers all required context before the interactive stage begins.

### 3. Interaction.cs
Interactive callout placement engine.

Main responsibilities:
- receive parameters from the action
- wait for the user click
- create `ContextPropertyPlacement3D`
- calculate location relative to the object and view scale
- generate leader line graphics with `PolyLine`
- choose text alignment depending on the click side
- add extra shelves for multiline text when required

Why it matters:  
This is the core user-visible behavior of the product.

### 4. ClassForSettings.cs
Defines the `TurboSettings` model.

Main responsibilities:
- store configurable parameters
- provide default values
- expose user-friendly names and descriptions for `PropertyGrid`

Why it matters:  
Settings remain strongly typed and easy to edit without code changes.

### 5. SettingsLoader.cs
Settings loading and path resolution layer.

Main responsibilities:
- determine the effective settings path
- support an override path during the current session
- restore the last path from Windows Registry
- fall back to the add-in DLL folder
- fall back to the Documents folder
- load JSON
- return default values on failure

Why it matters:  
This turns the add-in into a reusable tool with persistent configuration.

### 6. SettingsForm.cs and SettingsForm.Designer.cs
User-facing configuration dialog.

Main responsibilities:
- display current settings in `PropertyGrid`
- let the user choose another JSON file
- create a new file if missing
- validate basic input
- save settings back to JSON
- remember the chosen path for future sessions

Why it matters:  
This is the usability layer that keeps the tool maintainable for engineers, not only developers.

### 7. SettingsAction.cs
Dedicated command for opening the settings dialog.

Main responsibilities:
- open the settings form on top of the EPLAN main window
- handle exceptions gracefully

Why it matters:  
Settings are exposed as a first-class part of the user workflow.

### 8. StopwatchLogger.cs
Optional helper for timing measurements in DEBUG builds.

Main responsibilities:
- measure execution duration
- append results to a debug log

Why it matters:  
Useful during profiling while remaining harmless in release builds.

## Runtime flow

```text
User selects ViewPart
        |
        v
Callout command
        |
        v
Action.cs
  - reads settings
  - resolves page, selection, view, and scale
  - starts XGedStartInteractionAction
        |
        v
Interaction.cs
  - receives parameters
  - waits for click
  - creates property placement
  - creates leader line graphics
        |
        v
Result on the EPLAN page
```

## Configuration flow

```text
User opens settings
        |
        v
SettingsAction.cs
        |
        v
SettingsForm.cs
        |
        v
SettingsLoader.cs
        |
        +--> current session override
        +--> last path from registry
        +--> settings.json near the DLL
        +--> settings.json in Documents
```

## Architectural strengths

### Clear separation of concerns
The project is already divided into understandable layers: UI integration, command orchestration, interactive logic, and settings.

### Good configurability
Property source, font size, and graphical layer are configurable without editing source code.

### Native-feeling EPLAN workflow
The user works through the ribbon and a page click, so the interaction feels natural inside EPLAN.

### Graceful fallback behavior
If settings are unavailable, the add-in falls back to defaults instead of failing hard.

## Limitations that should be documented honestly

- the command expects a valid selected model overview object
- multi-selection is not the primary workflow yet
- build and deployment steps depend on the local EPLAN API environment
- any remaining internal test labels in the UI should be renamed before public release

## Recommended next steps

1. rename public UI strings
2. add screenshots and a short GIF
3. document build prerequisites
4. define compatibility by EPLAN version
5. adopt semantic versioning and a changelog
6. keep Russian and English documentation in sync
