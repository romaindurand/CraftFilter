# CraftFilter

CraftFilter adds a search field above Valheim's recipe list. Type part of a recipe name in the crafting or upgrade tab to narrow the list. At supported crafting stations, use the preset menu to filter by equipment type, damage type, food effect, or biome.

## Installation

Install CraftFilter in your Valheim mod manager and launch the modded game. To install manually, install BepInExPack Valheim first and place `CraftFilter.dll` in `BepInEx/plugins/CraftFilter/`. CraftFilter runs on the client.

## Building a package

With the .NET 10 SDK and Python 3 installed, set `VALHEIM_DIR` to the game folder and `BEPINEX_DIR` to the BepInEx folder. Run `make package` to build, run the tests, and create a checked ZIP under `dist/`.
