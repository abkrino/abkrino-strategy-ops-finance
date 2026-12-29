#!/usr/bin/env bash
set -euo pipefail

SLUG="abkrino-strategy-ops-finance"
VER="1.0.0"
APP_DIR="dist_macos/${SLUG}.app"
CONTENTS="${APP_DIR}/Contents"
MACOS_BIN="${CONTENTS}/MacOS"
RES_DIR="${CONTENTS}/Resources"

rm -rf dist_macos
mkdir -p "${MACOS_BIN}" "${RES_DIR}"

# 1. Compile Universal macOS Binary (Apple Silicon arm64 + Intel x86_64)
swiftc -O -target arm64-apple-macos11.0 macos/main.swift -framework Cocoa -framework WebKit -o "dist_macos/${SLUG}_arm64"
swiftc -O -target x86_64-apple-macos11.0 macos/main.swift -framework Cocoa -framework WebKit -o "dist_macos/${SLUG}_x64"
lipo -create -output "${MACOS_BIN}/${SLUG}" "dist_macos/${SLUG}_arm64" "dist_macos/${SLUG}_x64"
rm -f "dist_macos/${SLUG}_arm64" "dist_macos/${SLUG}_x64"
chmod +x "${MACOS_BIN}/${SLUG}"

# 2. Bundle Offline UI & macOS Icon (.icns)
cp portable/app.html "${RES_DIR}/app.html"
if [ -f assets/icon-512.png ]; then
  ICONSET="dist_macos/AppIcon.iconset"
  mkdir -p "${ICONSET}"
  for sz in 16 32 128 256 512; do
    sips -z $sz $sz assets/icon-512.png --out "${ICONSET}/icon_${sz}x${sz}.png" >/dev/null
    sz2=$((sz * 2))
    sips -z $sz2 $sz2 assets/icon-512.png --out "${ICONSET}/icon_${sz}x${sz}@2x.png" >/dev/null
  done
  iconutil -c icns "${ICONSET}" -o "${RES_DIR}/AppIcon.icns"
  rm -rf "${ICONSET}"
fi

cat > "${CONTENTS}/Info.plist" <<EOF
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0">
<dict>
  <key>CFBundleExecutable</key><string>${SLUG}</string>
  <key>CFBundleIdentifier</key><string>app.abkrino.${SLUG}</string>
  <key>CFBundleName</key><string>${SLUG}</string>
  <key>CFBundleDisplayName</key><string>${SLUG}</string>
  <key>CFBundleVersion</key><string>${VER}</string>
  <key>CFBundleShortVersionString</key><string>${VER}</string>
  <key>CFBundlePackageType</key><string>APPL</string>
  <key>CFBundleIconFile</key><string>AppIcon</string>
  <key>NSHighResolutionCapable</key><true/>
  <key>LSMinimumSystemVersion</key><string>11.0</string>
</dict>
</plist>
EOF

# Ad-hoc sign Universal App Bundle & Package into clean .DMG
codesign --force --deep --sign - "${APP_DIR}"
STAGE="dist_macos/dmg_stage"
mkdir -p "${STAGE}"
cp -R "${APP_DIR}" "${STAGE}/"
ln -s /Applications "${STAGE}/Applications"
hdiutil create -volname "${SLUG}" -srcfolder "${STAGE}" -ov -format UDZO "dist_macos/${SLUG}-macos-universal.dmg"
echo "[OK] Built dist_macos/${SLUG}-macos-universal.dmg"
