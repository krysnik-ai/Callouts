[Русский](../ru/USER_GUIDE.md) | [English](USER_GUIDE.md)

# User Guide

## Purpose

CalloutsT lets you place a linked property callout on a selected model overview object in EPLAN.

User explicitly chooses where the callout text should appear.

## Before you start

Make sure that:

- the add-in is loaded in EPLAN
- the **Выноска** button is available in the **Callouts** group of the **Extensions** tab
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
Used only for user-defined properties that cannot be specified by number.

Example:  
`Turbo.Function.NumPos1`

### PropertyId
Used for standard EPLAN properties. If the "PropertyName" field is filled in, "PropertyId" is ignored.

Example:  
`20008`

### FontSize
Text height in millimeters.

Example:  
`2.5`

### Layer
Name of the project layer used for the graphical callout lines. Type it or pick it: click the layer row, then the arrow button. A list of the layers of the open project appears, with descriptions and a search box.

Example:  
`EPLAN100`

## Settings file path behavior

The add-in resolves the settings file in the following order:

1. file explicitly chosen during the current session
2. custom path chosen in an earlier session (stored in the registry)
3. default file `%LocalAppData%\eplan.callouts\settings.json`

The default file is created automatically. On the first start after an older version, settings stored next to the DLL are copied into it. A file chosen in another place stays in use.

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
Open settings and pick the layer from the list. The layer must exist in the project.

### Callout text is too small or too large
Adjust `FontSize` in settings.

### Wrong property value is displayed
Check whether `PropertyName` or `PropertyId` points to the intended EPLAN property.

### Settings are not loaded
Verify the JSON file path and confirm that the file contains valid JSON.

## Practical recommendations

- use a dedicated graphical layer for callout lines
- if several engineers use the add-in, include the shared JSON in your internal deployment package