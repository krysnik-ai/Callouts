[Русский](../ru/PUBLISHING_CHECKLIST.md) | [English](PUBLISHING_CHECKLIST.md)

# Publishing Checklist

## Repository setup

- [ ] choose the final public repository name
- [ ] fill in the short description
- [ ] add topics
- [ ] approve the final license
- [ ] create the first public release tag
- [ ] pin the README and screenshots

## Code polish

- [ ] rename the ribbon tab if the internal label `Тестирование` is still present
- [ ] rename the ribbon group if the internal label `Для тестирования` is still present
- [ ] review all hardcoded UI strings
- [ ] review namespace and naming consistency
- [ ] verify release build settings
- [ ] remove dead commented code if no longer needed
- [ ] confirm that error messages are clear for end users

## Documentation

- [x] Russian README prepared
- [x] English README prepared
- [x] architecture document prepared
- [x] user guide prepared
- [x] bilingual documentation package prepared
- [ ] add real EPLAN screenshots
- [ ] add a short GIF demo
- [ ] document the EPLAN compatibility matrix
- [ ] document build prerequisites
- [ ] add a changelog

## Product packaging

- [ ] define supported EPLAN versions
- [ ] explicitly state target framework and external dependencies
- [ ] describe the release package structure
- [ ] provide compiled-version installation instructions
- [ ] include a sample settings.json in release assets

## Release positioning

Suggested positioning:

- compact productivity add-in for EPLAN
- manual linked property callouts for overview objects
- configurable through JSON and a built-in settings form

## Suggested release title

`v1.0.0 - Initial public release`

## Suggested release summary

First public release of CalloutsT, an EPLAN add-in that creates linked property callouts with interactive placement and built-in settings.
