MOD_NAME := CraftFilter
PROJECT := $(MOD_NAME).csproj
CONFIGURATION ?= Release
TARGET_FRAMEWORK ?= net48
DLL := bin/$(CONFIGURATION)/$(TARGET_FRAMEWORK)/$(MOD_NAME).dll
DESTINATION_DIR := $(BEPINEX_DIR)/plugins/$(MOD_NAME)

.DEFAULT_GOAL := deploy
.PHONY: build deploy test package publish check-env

build: check-env
	dotnet build $(PROJECT) -c $(CONFIGURATION)

deploy: build
	mkdir -p "$(DESTINATION_DIR)"
	cp "$(DLL)" "$(DESTINATION_DIR)/$(MOD_NAME).dll"

test:
	dotnet run --project tests/CraftFilter.Tests.csproj -c $(CONFIGURATION)

package: build test
	python3 thunderstore/package.py "$(DLL)" Plugin.cs

publish: package
	@version=$$(python3 -c 'import json; print(json.load(open("thunderstore/manifest.json"))["version_number"])') && \
		tcli publish --config-path thunderstore.toml --file "dist/$(MOD_NAME)-$$version.zip"

check-env:
	@test -n "$(VALHEIM_DIR)" || (echo "VALHEIM_DIR is not set."; exit 2)
	@test -n "$(BEPINEX_DIR)" || (echo "BEPINEX_DIR is not set."; exit 2)
	@test -f "$(VALHEIM_DIR)/valheim_Data/Managed/assembly_valheim.dll" || (echo "Valheim assemblies not found under VALHEIM_DIR."; exit 2)
	@test -f "$(BEPINEX_DIR)/core/BepInEx.dll" || (echo "BepInEx.dll not found under BEPINEX_DIR."; exit 2)
