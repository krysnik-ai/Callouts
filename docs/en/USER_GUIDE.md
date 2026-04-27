[Русский](../ru/USER_GUIDE.md) | [English](USER_GUIDE.md)

# User Guide

## Purpose

CalloutsT lets you place a linked property callout on a selected model overview object in EPLAN.

Instead of relying only on automatic placement, the user explicitly chooses where the callout text should appear.

## Before you start

Make sure that:

- the add-in is loaded in EPLAN
- the **Выноска** ribbon button is available
- a valid model overview object is selected
- the target graphical layer exists in the project
- the required property name or property ID is configured in settings

## Basic workflow

### 1. Select an object
Select one model overview element that should receive a callout.

### 2. Start the command
Click the **Выноска** ribbon button.

### 3. Place the callout
Click on the page where you want the callout text to appear.

### 4. Review the result
The add-in creates:

- a property text placement
- a graphical leader line from the object to the text
- additional shelves for multiline text when needed

## Settings dialog

Open **Настройки** from the ribbon.

Available parameters:

### PropertyName
Use this when you want to reference an EPLAN property by name.

Example:  
`Turbo.Function.NumPos1`

### PropertyId
Use this when you want to reference an EPLAN property by numeric identifier.

Example:  
`20008`

### FontSize
Text height in millimeters.

Example:  
`2.5`

### Layer
Name of the project layer used for the graphical callout lines.

Example:  
`EPLAN100`

## Settings file path behavior

The add-in resolves the settings file in the following order:

1. file explicitly chosen during the current session
2. last saved path from registry
3. `settings.json` next to the add-in DLL
4. `settings.json` in the user's Documents folder

This is convenient for both portable deployment and workstation-specific configuration.

## Example JSON

```json
{
  "PropertyName": "",
  "PropertyId": 20008,
  "FontSize": 2.5,
  "Layer": "EPLAN100"
}
```

## Troubleshooting

### Nothing happens after the command starts
Check that a valid model overview object is selected.

### Error: no object selected
Select the required element and run the command again.

### Error: target layer not found
Open settings and verify the layer name. The layer must exist in the project.

### Callout text is too small or too large
Adjust `FontSize` in settings.

### Wrong property value is displayed
Check whether `PropertyName` or `PropertyId` points to the intended EPLAN property.

### Settings are not loaded
Verify the JSON file path and confirm that the file contains valid JSON.

## Practical recommendations

- use a dedicated graphical layer for callout lines
- standardize font size at the project-template level
- document which property is used for callouts in your company template
- if several engineers use the add-in, include the shared JSON in your internal deployment package

## Current version focus

The current version is focused on manual callout placement for selected overview objects. It is intended for controlled engineering annotation, not for bulk automatic generation.
