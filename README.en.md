# CalloutsT

[Русский](README.md) | English

**CalloutsT** is an EPLAN add-in for placing linked property callouts on model overview elements with manual callout positioning.

The workflow is straightforward: the engineer selects an object in the model overview, launches the command, clicks the desired page location, and the add-in creates both the property text and the graphical leader line linked to the selected object.

![CalloutsT logo](assets/callouts-logo.svg)

## What the add-in does

- adds a command to the EPLAN ribbon
- starts an interactive callout placement mode after launch
- takes the current view scale into account
- supports property selection by property name or numeric ID
- automatically generates the graphical leader line
- stores user settings in a JSON file
- provides a built-in settings form inside EPLAN

## Typical use cases

- position number callouts
- user-defined property callouts
- clean manual placement of linked labels for selected devices

## How it works

1. The user selects a model overview element.
2. The `Callout` command validates context and loads settings.
3. The add-in resolves the parent `ViewPlacement` and scale.
4. An EPLAN interaction is started.
5. The user clicks the desired callout position.
6. The add-in creates the property text and the leader line graphics.

## Main commands

### Callout
Creates a property callout for the selected object.

### OpenSettings
Opens the settings dialog where the property, font size, layer, and JSON file path can be configured.

## Settings

Supported parameters:

- **PropertyName**: EPLAN property name (used only for user-defined properties), for example `Turbo.Function.NumPos1`
- **PropertyId**: numeric EPLAN property ID, for example `20008`
- **FontSize**: text height in mm
- **Layer**: graphical layer used for callout lines

Example:

```json
{
  "PropertyName": "",
  "PropertyId": 20008,
  "FontSize": 2.5,
  "Layer": "EPLAN100"
}
```

## Documentation

- [Architecture](docs/en/ARCHITECTURE.md)
- [User Guide](docs/en/USER_GUIDE.md)

## Russian version

For the primary Russian documentation, see [README.md](README.md) and the [docs/ru](docs/ru/) folder.

## Build

Visual Studio and NuGet are not needed: `build.bat` compiles the add-in with the C# compiler that ships with Windows (.NET Framework 4.8).

1. Download the repository (**Code > Download ZIP**) and extract it to a permanent folder.
2. Run `build.bat`. It finds EPLAN in `C:\Program Files` by itself: 2026 first, then 2025.
3. On success it prints `OK:` and the path of `Eplan.EplAddIn.CalloutsT.dll`. On failure see `build.log`.

Another EPLAN folder can be passed explicitly:

```bat
build.bat "C:\Program Files\2026\EPLAN\Platform\2026.0.3\Bin"
```

The API Runtime license needs a signed DLL. Pass the public `.snk` key as the second parameter, then sign the DLL in the EPLAN signing service.

## Installation

1. In EPLAN open **File > Extras > Interfaces > API > Manage**.
2. If the add-in was loaded from another folder before, unload it and restart EPLAN.
3. Press Load and choose `Eplan.EplAddIn.CalloutsT.dll`.

The buttons appear in their own **Callouts** group on the standard **Extensions** tab.

The settings file is `%LocalAppData%\eplan.callouts\settings.json` by default and is created automatically. On the first start `Settings.json` next to the DLL serves as a template. Do not delete or move the folder after loading: EPLAN takes the DLL from there every time.

## Development environment settings

.NET Framework 4.8.1, C# 5 (the latest version the Windows compiler understands). No external libraries. `CalloutsT.csproj` opens in Visual Studio; the EPLAN path is its `EplanBin` property.

## EPLAN Version

The add-in was developed for EPLAN API 2025 and has been tested and is functional on EPLAN 2026. Functionality on other software versions has not been verified.
