#!/bin/zsh
dotnet publish -c Release -r osx-arm64 &&
cp ./bin/Release/net10.0/osx-arm64/publish/jrnl ~/.local/bin

echo
echo Copied to ~/.local/bin