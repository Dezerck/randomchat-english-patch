# Random Chat · English MTL patch

An unofficial, free English text patch for the original story mode and the dating-sim mode of [Random Chat on Steam](https://store.steampowered.com/app/2244200/). Requires your own copy of the Korean Windows release.

**[Download the v0.2.1 beta ZIP](https://github.com/Dezerck/randomchat-english-patch/releases/download/v0.2.1-beta/RandomChat-English-v0.2.1-beta.zip)** · [Release notes and checksum](https://github.com/Dezerck/randomchat-english-patch/releases/tag/v0.2.1-beta)

## What's new in v0.2.1

The hero's name now shows as Choi Jun-woo in the original story mode instead of Korean. Dating-sim mode still uses the name you enter.

Since v0.2.0, the original story mode is in English: every scene, event, phone chat, social post and scene summary, plus the background chatter around school and town. The missing scene summaries for the Seong-a and Yuri dating-sim routes are in English too.

**Updating from an earlier version?** Close the game and run the installer you used before ([v0.2.0](https://github.com/Dezerck/randomchat-english-patch/releases/tag/v0.2.0-beta), [v0.1.4](https://github.com/Dezerck/randomchat-english-patch/releases/tag/v0.1.4-beta), [v0.1.3](https://github.com/Dezerck/randomchat-english-patch/releases/tag/v0.1.3-beta), [v0.1.2](https://github.com/Dezerck/randomchat-english-patch/releases/tag/v0.1.2-beta), [v0.1.1](https://github.com/Dezerck/randomchat-english-patch/releases/tag/v0.1.1-beta) or [v0.1.0](https://github.com/Dezerck/randomchat-english-patch/releases/tag/v0.1.0-beta)) with **U** to restore the original files first. Then install v0.2.1 with **I**. Keep the two installer folders separate.

## What's translated

The patch covers the original story mode and the Ha-min, Seong-a, Yuri and Rira dating-sim routes, including choices, related phone messages, gift replies, part-time jobs, movies, social posts, town dialogue and many interface labels. Voice acting is unchanged. Some graphics and labels still contain Korean text.

This is an AI translation with AI-assisted review. Installation and restoration were tested on copies of the four game files. Full playthrough testing is pending.

## Install

You'll need a clean Steam installation matching **build 20314981**, 64-bit Windows 10 or 11, .NET Framework 4.8 and about 500 MB free on the game drive.

1. Close Random Chat. In Steam, right-click the game and choose **Manage → Browse local files**.
2. Extract `RandomChat-English-v0.2.1-beta.zip`. Move the folder containing `Patch.exe` next to `RandomChat.exe`. Keep all nine `.delta` files with the installer.
3. Run `Patch.exe`, check the displayed game path, type **I** and press Enter.
4. Wait for “English installed and verified.” Launch the game through Steam and pick either mode.

Download the named patch ZIP from Releases. GitHub’s automatic source archives contain only the repository files.

## Restore

Close the game, run the same installer, type **U** and press Enter. Keep `RandomChat_Data/RandomChat-English-backup-20314981` until the original files are restored. See [README.txt](README.txt) for compatibility and recovery instructions.

## How it works

The unsigned installer runs offline. It checks SHA-256 hashes, backs up the originals and applies binary differences to four files. It stops on an incompatible build or unexpected modification. The changes include English UI strings and dialogue word wrapping. No full game files or voice tracks are included. You can inspect [Patch.cs](Patch.cs) or compile it yourself.

Please [report translation and display issues](https://github.com/Dezerck/randomchat-english-patch/issues) with the route, preceding choice, build and a screenshot of the whole text box. Mark spoilers and hide personal information.

This independent fan project is unaffiliated with the game's creators.
