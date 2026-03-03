@echo off
REM Publish FunnyMic.Cross for all platforms (cross-compile from Windows)
REM Run from the funnymic-cross directory

echo Publishing for Windows x64...
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish\win-x64

echo.
echo Publishing for macOS ARM64 (Apple Silicon)...
dotnet publish -c Release -r osx-arm64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish\osx-arm64

echo.
echo Publishing for macOS x64 (Intel)...
dotnet publish -c Release -r osx-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish\osx-x64

echo.
echo Publishing for Linux x64...
dotnet publish -c Release -r linux-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish\linux-x64

echo.
echo Done! Check the publish\ directory for output.
echo.
echo Note for macOS: Run publish-macos.sh on a Mac to create the .app bundle.
echo Note for macOS/Linux: PortAudio must be installed (brew install portaudio / apt install libportaudio2)
