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

## Development environment settings

.NET Framework 4.8.1 development environment C# 7.3

## EPLAN Version

The add-in was developed for EPLAN API 2025 and has been tested and is functional on EPLAN 2026. Functionality on other software versions has not been verified.
