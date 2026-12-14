#!/bin/zsh

version=$(git describe --tags --abbrev=0) || {
  echo "No Git tag found" >&2
  exit 1
}

dotnet publish -c Release -r osx-arm64 \
  -p:InformationalVersion="$version" &&
cp ./bin/Release/net10.0/osx-arm64/publish/jrnl ~/.local/bin

echo
echo Copied to ~/.local/bin