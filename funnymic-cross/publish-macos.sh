#!/bin/bash
# Publish FunnyMic.Cross for macOS
# Run from the funnymic-cross directory
# Produces a self-contained single-file executable

set -e

SCRIPT_DIR="$(cd "$(dirname "$0")" && pwd)"
cd "$SCRIPT_DIR"

# Detect architecture
ARCH=$(uname -m)
if [ "$ARCH" = "arm64" ]; then
    RID="osx-arm64"
else
    RID="osx-x64"
fi

echo "Publishing for $RID..."

dotnet publish -c Release -r "$RID" \
    --self-contained true \
    -p:PublishSingleFile=true \
    -p:IncludeNativeLibrariesForSelfExtract=true \
    -o "publish/$RID"

# Create .app bundle
APP_NAME="FunnyMic.app"
APP_DIR="publish/$APP_NAME"
rm -rf "$APP_DIR"
mkdir -p "$APP_DIR/Contents/MacOS"
mkdir -p "$APP_DIR/Contents/Resources"

# Copy the published output into the .app bundle
cp -R "publish/$RID/"* "$APP_DIR/Contents/MacOS/"

# Create Info.plist
cat > "$APP_DIR/Contents/Info.plist" << 'PLIST'
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0">
<dict>
    <key>CFBundleName</key>
    <string>FunnyMic</string>
    <key>CFBundleDisplayName</key>
    <string>FunnyMic</string>
    <key>CFBundleIdentifier</key>
    <string>com.funnymic.cross</string>
    <key>CFBundleVersion</key>
    <string>1.0.0</string>
    <key>CFBundleShortVersionString</key>
    <string>1.0.0</string>
    <key>CFBundleExecutable</key>
    <string>FunnyMic.Cross</string>
    <key>CFBundlePackageType</key>
    <string>APPL</string>
    <key>NSMicrophoneUsageDescription</key>
    <string>FunnyMic needs microphone access to capture and process your voice in real-time.</string>
    <key>LSMinimumSystemVersion</key>
    <string>10.15</string>
    <key>NSHighResolutionCapable</key>
    <true/>
</dict>
</plist>
PLIST

echo ""
echo "Done! App bundle: $APP_DIR"
echo "You can also run the raw executable: publish/$RID/FunnyMic.Cross"
echo ""
echo "Note: PortAudio must be installed on the target Mac."
echo "  Install with: brew install portaudio"
