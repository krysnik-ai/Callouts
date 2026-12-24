[Русский](../ru/ARCHITECTURE.md) | [English](ARCHITECTURE.md)

# Architecture

## Module breakdown

### 1. AddIn.cs
Responsible for EPLAN registration.

Main responsibilities:
- add the buttons on load and remove them on unload (`RibbonButtons.cs`: the Callouts group on the standard Extensions tab, other tabs and groups are not touched)
- select the icon depending on light or dark theme
- enable load on startup
- pass the original assembly path into the settings subsystem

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

### 3. Interaction.cs
Interactive callout placement engine.

Main responsibilities:
- receive parameters from the action
- wait for the user click
- calculate location relative to the object and view scale
- generate leader line graphics with `PolyLine`
- choose text alignment depending on the click side
- add extra shelves for multiline text when required

### 4. ClassForSettings.cs
Defines the `TurboSettings` model.

Main responsibilities:
- store configurable parameters
- provide default values
- expose user-friendly names and descriptions for `PropertyGrid`

### 5. SettingsLoader.cs
Settings loading and path resolution layer.

Main responsibilities:
- determine the effective settings path
- support an override path during the current session
- restore the custom path from Windows Registry
- use `%LocalAppData%\eplan.callouts\settings.json` by default and create it
- copy the settings of an older version from the DLL folder once
- load JSON
- return default values on failure

### 6. SettingsForm.cs and SettingsForm.Designer.cs
User-facing configuration dialog.

Main responsibilities:
- display current settings in `PropertyGrid`
- let the user choose another JSON file
- create a new file if missing
- validate basic input
- save settings back to JSON
- remember the chosen path for future sessions
- show the list of project layers (`LayerEditor.cs`, `ProjectLayers.cs`)

### 7. SettingsAction.cs
Dedicated command for opening the settings dialog.

Main responsibilities:
- open the settings form on top of the EPLAN main window
- handle exceptions gracefully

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

## Configuration flow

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
        +--> custom path from registry
        +--> %LocalAppData%\eplan.callouts\settings.json
```