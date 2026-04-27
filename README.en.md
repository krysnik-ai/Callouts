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
- overview page annotation
- clean manual placement of linked labels for selected devices

## Repository structure

```text
CalloutsT
├─ README.md
├─ README.en.md
├─ LICENSE.template
├─ assets/
│  └─ callouts-logo.svg
└─ docs/
   ├─ ru/
   │  ├─ ARCHITECTURE.md
   │  ├─ USER_GUIDE.md
   │  ├─ PUBLISHING_CHECKLIST.md
   │  ├─ GITHUB_ABOUT.md
   │  └─ RELEASE_NOTES_v1.0.0.md
   └─ en/
      ├─ ARCHITECTURE.md
      ├─ USER_GUIDE.md
      ├─ PUBLISHING_CHECKLIST.md
      ├─ GITHUB_ABOUT.md
      └─ RELEASE_NOTES_v1.0.0.md
```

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

- **PropertyName**: EPLAN property name, for example `Turbo.Function.NumPos1`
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
- [Publishing Checklist](docs/en/PUBLISHING_CHECKLIST.md)
- [GitHub About](docs/en/GITHUB_ABOUT.md)
- [Release Notes v1.0.0](docs/en/RELEASE_NOTES_v1.0.0.md)

## Russian version

For the primary Russian documentation, see [README.md](README.md) and the [docs/ru](docs/ru/) folder.

## Recommended release polish

- rename any remaining internal ribbon labels if test wording is still present
- add real EPLAN screenshots
- document build prerequisites and supported EPLAN API versions
- replace the license template with the final license
- publish changelog and release tags

## Status

The project is already at the stage of a working tool with publication-ready documentation for GitHub.
