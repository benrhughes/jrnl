![License](https://img.shields.io/badge/license-GPLv2-blue.svg?style=plastic) [![Build and Release](https://github.com/benrhughes/jrnl/actions/workflows/build.yml/badge.svg)](https://github.com/benrhughes/jrnl/actions/workflows/build.yml)

`jrnl` is a cross-platform command-line app for managing daily Markdown journal entries.

## Install on macOS

1. Open the [latest release](https://github.com/benrhughes/jrnl/releases/latest) and download the zip for your Mac:
   - Apple Silicon: `jrnl-v<version>-osx-arm64.zip`
   - Intel: `jrnl-v<version>-osx-x64.zip`
2. Unzip the download, then install the executable:

   ```sh
   mkdir -p ~/.local/bin
   mv ~/Downloads/jrnl ~/.local/bin/jrnl
   chmod +x ~/.local/bin/jrnl
   ```

   If the zip was extracted somewhere other than `~/Downloads`, replace the source path in the `mv` command.

3. Add `~/.local/bin` to your PATH, if it's not already:

   ```sh
   echo 'export PATH="$HOME/.local/bin:$PATH"' >> ~/.zshrc
   source ~/.zshrc
   ```

4. If macOS blocks the executable because it was downloaded from the internet, remove its quarantine attribute:

   ```sh
   xattr -d com.apple.quarantine ~/.local/bin/jrnl
   ```

5. Verify the installation:

   ```sh
   jrnl --help
   ```

## Install on Linux

1. Open the [latest release](https://github.com/benrhughes/jrnl/releases/latest) and download the zip for your architecture:
   - x64: `jrnl-v<version>-linux-x64.zip`
   - ARM64: `jrnl-v<version>-linux-arm64.zip`
2. Extract the zip, then run these commands from the extracted directory:

   ```sh
   mkdir -p ~/.local/bin
   mv jrnl ~/.local/bin/jrnl
   chmod +x ~/.local/bin/jrnl
   ```

3. Add `~/.local/bin` to your PATH if needed, then verify:

   ```sh
   export PATH="$HOME/.local/bin:$PATH"
   jrnl --help
   ```

## Install on Windows

1. Open the [latest release](https://github.com/benrhughes/jrnl/releases/latest) and download `jrnl-v<version>-win-x64.zip`.
2. Extract the zip.
3. Move `jrnl.exe` to a folder on your PATH, such as `%LOCALAPPDATA%\Programs\jrnl`.
4. Open a new terminal and verify:

   ```powershell
   jrnl --help
   ```
