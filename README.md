# CraftFilter

CraftFilter adds a search field above Valheim's recipe list. Type part of a recipe name in the crafting or upgrade tab to narrow the list. At supported crafting stations, use the preset menu to filter by equipment type, damage type, food effect, or biome.

## Screenshots

**Combine search and presets.** Searching for `bo` with the Black Forest preset narrows the list to two recipes.

![Black Forest preset and a search for bo showing Bone Tower Shield and Finewood Bow](https://raw.githubusercontent.com/romaindurand/CraftFilter/main/docs/screenshots/recipe-search.png)

**Choose a preset.** The menu groups presets by categories such as damage type and biome.

![Preset menu showing Weapons, Damage types, Armor, Other types, and Biomes](https://raw.githubusercontent.com/romaindurand/CraftFilter/main/docs/screenshots/preset-menu.png)

**Browse brewing recipes.** The search field and preset menu are available at the Mead Ketill.

![Mead Ketill with the filter controls above its mead recipes](https://raw.githubusercontent.com/romaindurand/CraftFilter/main/docs/screenshots/mead-ketill.png)

## Installation

Install CraftFilter in your Valheim mod manager and launch the modded game. To install manually, install BepInExPack Valheim first and place `CraftFilter.dll` in `BepInEx/plugins/CraftFilter/`. CraftFilter runs on the client.

## Changelog

### 1.1.3 (2026-11-29)

- Matched the mouse wheel scrolling speed of the preset menus to the recipe list.

### 1.1.2 (2026-11-29)

- Added presets for equipment type, damage type, food effect, and biome at supported stations. You can combine a preset with a name search.

### 1.0.1 (2026-11-29)

- Added recipe name search to the Craft and Upgrade tabs, including handcrafting.

## Building a package

With the .NET 10 SDK and Python 3 installed, set `VALHEIM_DIR` to the game folder and `BEPINEX_DIR` to the BepInEx folder. Run `make package` to build, run the tests, and create a checked ZIP under `dist/`.

Run `make publish` with `tcli` installed and your Thunderstore service account token set as `TCLI_AUTH_TOKEN`. The command builds, verifies, and uploads the ZIP using the destinations in `thunderstore.toml`. [Thunderstore CLI authentication](https://github.com/thunderstore-io/thunderstore-cli/wiki#authentication)
