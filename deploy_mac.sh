#!/bin/zsh
./publish.sh &&
cp ./bin/Release/net10.0/osx-arm64/publish/jrnl ~/.local/bin

echo
echo Copied to ~/.local/bin