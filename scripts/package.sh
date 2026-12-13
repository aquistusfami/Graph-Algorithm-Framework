#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."

version=1.1.0
app=GraphAlgorithmFramework
exe=$app.UI
mkdir -p dist
work=$(mktemp -d "$PWD/dist/.package.XXXXXXXX")
trap 'rm -rf "$work"' EXIT

for rid in win-x64 linux-x64 osx-arm64 osx-x64; do
    name="$app-$version-$rid"
    root="$work/$name"
    out="$root"
    options=(-p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true)
    if [[ $rid == osx-* ]]; then
        out="$root/$app.app/Contents/MacOS"
        options=()
        mkdir -p "$out"
        cat > "$out/../Info.plist" <<PLIST
<?xml version="1.0" encoding="UTF-8"?>
<plist version="1.0">
<dict>
    <key>CFBundleName</key><string>$app</string>
    <key>CFBundleExecutable</key><string>$exe</string>
    <key>CFBundleIdentifier</key><string>io.github.aquistusfami.GraphAlgorithmFramework</string>
    <key>CFBundlePackageType</key><string>APPL</string>
    <key>CFBundleVersion</key><string>$version</string>
    <key>CFBundleShortVersionString</key><string>$version</string>
    <key>NSHighResolutionCapable</key><true/>
</dict>
</plist>
PLIST
    fi

    dotnet publish src/UI -c Release -r "$rid" --self-contained true -o "$out" \
        -p:Version="$version" -p:DebugType=None "${options[@]}"
    rm -f "$out"/*.pdb
    cp README.md "$root/"
    mkdir "$root/docs"
    cp docs/dijkstra.{png,json} "$root/docs/"
    cmp src/UI/config.json "$out/config.json"
    if [[ $rid == win-* ]]; then
        test -s "$out/$exe.exe"
    else
        test -x "$out/$exe"
    fi

    if [[ $rid == linux-* ]]; then
        archive="$name.tar.gz"
        tar -czf "$work/$archive" -C "$work" "$name"
    else
        archive="$name.zip"
        bsdtar -a -cf "$work/$archive" -C "$work" "$name"
    fi
    (cd "$work" && sha256sum "$archive") >> "$work/SHA256SUMS"
done

(cd "$work" && sha256sum -c SHA256SUMS)
mv "$work"/*.zip "$work"/*.tar.gz "$work/SHA256SUMS" dist/
