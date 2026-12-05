#!/bin/sh
# Builds the Linux version of Chest Counter (Fortnite on Linux through Proton) into dist-linux/chestcounter.
# Needs the .NET 10 SDK (CachyOS / Arch: sudo pacman -S dotnet-sdk; Fedora: sudo dnf install dotnet-sdk-10.0;
# Ubuntu: sudo apt install dotnet-sdk-10.0).
set -e
cd "$(dirname "$0")"

if ! command -v dotnet >/dev/null 2>&1; then
  echo "The .NET 10 SDK is not installed (CachyOS / Arch: sudo pacman -S dotnet-sdk)."
  exit 1
fi

echo "Building (1 to 2 minutes the first time)..."
dotnet publish src/ChestCounter/ChestCounter.csproj -c Release -r linux-x64 --self-contained true \
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true \
  -p:EnableCompressionInSingleFile=true -p:DebugType=none -o dist-linux

echo
echo "Done! Run: $(pwd)/dist-linux/chestcounter"
