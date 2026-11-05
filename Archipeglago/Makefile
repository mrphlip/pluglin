TARGET_DEBUG=bin/Debug/netstandard2.1/Archipeglago.dll
TARGET_RELEASE=bin/Release/netstandard2.1/Archipeglago.dll

ALLCODE=$(wildcard *.cs)
ASSETS=$(wildcard assets/*.png)

$(TARGET_DEBUG): Archipeglago.csproj $(ALLCODE) $(ASSETS)
	dotnet build --configuration Debug
debug: $(TARGET_DEBUG)

$(TARGET_RELEASE): Archipeglago.csproj $(ALLCODE) $(ASSETS)
	dotnet build --configuration Release
release: $(TARGET_RELEASE)

Archipeglago.zip: $(TARGET_RELEASE) icon.png README.md CHANGELOG.md manifest.json
	rm -f Archipeglago.zip
	zip -j Archipeglago.zip $(TARGET_RELEASE) icon.png README.md CHANGELOG.md manifest.json
zip: Archipeglago.zip

all: debug release zip

install: $(TARGET_DEBUG)
	cp $(TARGET_DEBUG) ../BepInEx/plugins

instrelease: $(TARGET_RELEASE)
	cp $(TARGET_RELEASE) ../BepInEx/plugins

uninstall:
	rm -f ../BepInEx/plugins/Archipeglago.dll

clean:
	rm -rf bin obj Archipeglago.zip

.PHONY: all debug release zip install instrelease uninstall clean
