# `jrnl`

![License](https://img.shields.io/badge/license-GPLv2-blue.svg?style=plastic) [![Build and Release](https://github.com/benrhughes/jrnl/actions/workflows/build.yml/badge.svg)](https://github.com/benrhughes/jrnl/actions/workflows/build.yml)

`jrnl` is a cross-platform command-line app for managing daily Markdown journal entries.

## Folder structure and file naming
jrnl assumes and enforces a standard file layout: yyyy/MM/yyyy-MM-dd.md. For example:

<img width="222" height="448" alt="image" src="https://github.com/user-attachments/assets/22b8d227-9a18-4e6b-843e-17d095168e26" />

New files are created with this format, and all commands (other than `fix-file-names`) deal only with files that match it. 

`fix-file-names` will attempt to find yyyyMMdd*.md files and move them to a new directory with the standard structure and naming.

## Commands

| Command | Description |
| :--- | :--- |
| `fix-file-names` | Copies files to a new directory, structuring and naming them based on the date parsed from their filename. |
| `fix-headers` | Ensures all files that match the `yyyy-MM-dd.md` pattern start with a date header. |
| `for` | Create or open a journal entry for a specific date (use `jrnl for --date 2026-10-18`). |
| `on-this-day` | Show all the journal entries for the current date from previous years, or optionally specify a date. |
| `otd` | Alias for `on-this-day`. |
| `today` | Create or open a journal entry for today. |
| `yesterday` | Create or open a journal entry for yesterday. |


## Installation

### Set your desired editor

Regardless of platform, `jrnl` requires the EDITOR environment variable to be set to the path of the text editor you would like to use. For example, to use `vim` you would:
```sh
export EDITOR=/usr/bin/vim
```


### MacOS

1. Open the [latest release](https://github.com/benrhughes/jrnl/releases/latest) and download the zip for your Mac:
   - Apple Silicon: `jrnl-v<version>-osx-arm64.zip`
   - Intel: `jrnl-v<version>-osx-x64.zip`
2. Unzip the download, then install the executable:

   ```sh
   mkdir -p ~/.local/bin
   mv ~/Downloads/jrnl ~/.local/bin/jrnl
   chmod +x ~/.local/bin/jrnl
   ```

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

### Linux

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

### Windows

1. Open the [latest release](https://github.com/benrhughes/jrnl/releases/latest) and download `jrnl-v<version>-win-x64.zip`.
2. Extract the zip.
3. Move `jrnl.exe` to a folder on your PATH, such as `%LOCALAPPDATA%\Programs\jrnl`.
4. Open a new terminal and verify:

   ```powershell
   jrnl --help
   ```

## AI disclosure
All code in this repository is human-written, although LLMs were consulted when researching tooling options etc. 
