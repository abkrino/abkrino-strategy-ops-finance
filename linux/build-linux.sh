#!/usr/bin/env bash
set -euo pipefail

SLUG="abkrino-strategy-ops-finance"
VER="1.0.0"
rm -rf dist_linux
mkdir -p dist_linux

# 1. Native Linux Offline Desktop Launcher (GTK WebKit2 / App-Mode Chrome-Chromium / Default Desktop Window)
cat > dist_linux/launcher.py <<'PYEOF'
#!/usr/bin/env python3
import os, subprocess, sys, webbrowser

HERE = os.path.dirname(os.path.realpath(__file__))
HTML_Candidates = [
    os.path.join(HERE, "app.html"),
    os.path.join(HERE, "..", "share", "abkrino-strategy-ops-finance", "app.html"),
    "/usr/share/abkrino-strategy-ops-finance/app.html",
]
html_path = next((os.path.abspath(p) for p in HTML_Candidates if os.path.exists(p)), None)
if not html_path:
    sys.stderr.write("Missing app.html\n")
    sys.exit(1)

uri = "file://" + html_path

# Prefer native GTK3 + WebKit2 window when gir1.2-webkit2 is present
try:
    import gi
    gi.require_version("Gtk", "3.0")
    try:
        gi.require_version("WebKit2", "4.1")
    except ValueError:
        gi.require_version("WebKit2", "4.0")
    from gi.repository import Gtk, WebKit2
    win = Gtk.Window(title="abkrino-strategy-ops-finance — ABKRINO Offline-First")
    win.set_default_size(1280, 820)
    win.connect("destroy", Gtk.main_quit)
    wv = WebKit2.WebView()
    wv.load_uri(uri)
    win.add(wv)
    win.show_all()
    Gtk.main()
    sys.exit(0)
except Exception:
    pass

# Fallback 2: Dedicated chromeless Desktop App Window (--app=...)
for br in ("google-chrome", "chromium", "chromium-browser", "microsoft-edge", "brave-browser"):
    if subprocess.call(["which", br], stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL) == 0:
        subprocess.Popen([br, f"--app={uri}", "--window-size=1280,820"])
        sys.exit(0)

webbrowser.open(uri)
PYEOF
chmod +x dist_linux/launcher.py

# 2. Build Debian/Ubuntu .deb package
DEB_ROOT="dist_linux/deb_pkg"
mkdir -p "${DEB_ROOT}/DEBIAN" "${DEB_ROOT}/usr/bin" "${DEB_ROOT}/usr/share/${SLUG}" "${DEB_ROOT}/usr/share/applications" "${DEB_ROOT}/usr/share/pixmaps"
cp dist_linux/launcher.py "${DEB_ROOT}/usr/bin/${SLUG}"
chmod 755 "${DEB_ROOT}/usr/bin/${SLUG}"
cp portable/app.html "${DEB_ROOT}/usr/share/${SLUG}/app.html"
cp assets/icon-512.png "${DEB_ROOT}/usr/share/pixmaps/${SLUG}.png"

cat > "${DEB_ROOT}/usr/share/applications/${SLUG}.desktop" <<EOF
[Desktop Entry]
Name=${SLUG}
Comment=ABKRINO Free Offline-First Windows Desktop Suite (.EXE): 15 Strategy, Operations & Financial Calculators (Break-Even, ROI, Cash-Flow Budget, SWOT, PESTEL, Porter 5, RACI, Risk Matrix).
Exec=/usr/bin/${SLUG}
Icon=${SLUG}
Terminal=false
Type=Application
Categories=Office;Finance;Utility;
EOF

cat > "${DEB_ROOT}/DEBIAN/control" <<EOF
Package: ${SLUG}
Version: ${VER}
Section: utils
Priority: optional
Architecture: all
Depends: python3
Maintainer: Mahmoud Mansour <support@abkrino.app>
Description: ABKRINO Free Offline-First Windows Desktop Suite (.EXE): 15 Strategy, Operations & Financial Calculators (Break-Even, ROI, Cash-Flow Budget, SWOT, PESTEL, Porter 5, RACI, Risk Matrix).
EOF

dpkg-deb --build "${DEB_ROOT}" "dist_linux/${SLUG}-linux.deb"

# 3. Build Portable Single-File Linux .AppImage (x86_64)
APPDIR="dist_linux/AppDir"
mkdir -p "${APPDIR}/usr/bin"
cp dist_linux/launcher.py "${APPDIR}/usr/bin/${SLUG}"
cp portable/app.html "${APPDIR}/usr/bin/app.html"
cp assets/icon-512.png "${APPDIR}/${SLUG}.png"
ln -sf "${SLUG}.png" "${APPDIR}/.DirIcon"

cat > "${APPDIR}/AppRun" <<EOF
#!/bin/sh
SELF=\$(readlink -f "\$0")
HERE=\${SELF%/*}
exec python3 "\${HERE}/usr/bin/${SLUG}" "\$@"
EOF
chmod +x "${APPDIR}/AppRun"

cat > "${APPDIR}/${SLUG}.desktop" <<EOF
[Desktop Entry]
Name=${SLUG}
Exec=${SLUG}
Icon=${SLUG}
Type=Application
Categories=Office;Utility;
EOF

if [ ! -f dist_linux/appimagetool ]; then
  curl -fsSL -o dist_linux/appimagetool https://github.com/AppImage/appimagetool/releases/download/continuous/appimagetool-x86_64.AppImage
  chmod +x dist_linux/appimagetool
fi
ARCH=x86_64 ./dist_linux/appimagetool --appimage-extract-and-run "${APPDIR}" "dist_linux/${SLUG}-linux-x86_64.AppImage"
echo "[OK] Built dist_linux/${SLUG}-linux.deb and dist_linux/${SLUG}-linux-x86_64.AppImage"
