TARGET_DEBUG=bin/Debug/netstandard2.1/Archipeglago.dll
TARGET_RELEASE=bin/Release/netstandard2.1/Archipeglago.dll
DEPS=.nuget/archipelago.multiclient.net/6.7.1/lib/netstandard2.0/Archipelago.MultiClient.Net.dll

ALLCODE=$(wildcard *.cs)
ASSETS=$(wildcard assets/*.png)

export NUGET_PACKAGES=$(CURDIR)/.nuget

$(TARGET_DEBUG): Archipeglago.csproj $(ALLCODE) $(ASSETS)
	dotnet build --configuration Debug
debug: $(TARGET_DEBUG)

$(TARGET_RELEASE): Archipeglago.csproj $(ALLCODE) $(ASSETS)
	dotnet build --configuration Release
release: $(TARGET_RELEASE)

Archipeglago.zip: $(TARGET_RELEASE) icon.png README.md CHANGELOG.md manifest.json
	rm -f Archipeglago.zip
	zip -j Archipeglago.zip $(TARGET_RELEASE) $(DEPS) icon.png README.md CHANGELOG.md manifest.json
zip: Archipeglago.zip

peglin.apworld: peglin/*
	rm -f peglin.apworld
	zip -r peglin.apworld peglin/*
apworld: peglin.apworld

all: debug release zip apworld

install: $(TARGET_DEBUG) peglin.apworld
	cp $(TARGET_DEBUG) $(DEPS) ../BepInEx/plugins
	cp peglin.apworld ../Archipelago/custom_worlds

instrelease: $(TARGET_RELEASE) peglin.apworld
	cp $(TARGET_RELEASE) $(DEPS) ../BepInEx/plugins
	cp peglin.apworld ../Archipelago/custom_worlds

uninstall:
	rm -f ../BepInEx/plugins/Archipeglago.dll ../Archipelago/custom_worlds/peglin.apworld

clean:
	rm -rf .nuget bin obj Archipeglago.zip peglin.apworld

.PHONY: all debug release zip apworld install instrelease uninstall clean
