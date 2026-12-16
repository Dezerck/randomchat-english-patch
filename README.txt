RANDOM CHAT  /  ENGLISH MTL  /  v0.1.4 beta
Unofficial fan translation for the Korean Windows Steam release
Steam app 2244200  |  Build 20314981  |  64-bit Windows 10/11

This free text patch requires your own compatible copy of Random Chat.
https://store.steampowered.com/app/2244200/

COVERAGE
Ha-min, Seong-a, Yuri and Rira in dating-sim mode. Includes choices,
related phone and social messages, shared events, town dialogue and
many interface labels. The original story mode is still in Korean.
Korean voice acting is unchanged. There is no English dub. Some art
and labels remain Korean. The translation uses AI and has had an AI
review. Wording and layout issues may remain. Full playthrough testing
of all routes is still pending.

UPDATING FROM AN EARLIER VERSION
Close the game. Use the installer you used before with U to restore the
originals first. Install this version with I from its own folder.

INSTALL
1. Close Random Chat. Allow about 500 MB free on the game drive.
2. In Steam, open Random Chat, then Manage > Browse local files.
3. Extract this ZIP. Put the folder containing Patch.exe next to
   RandomChat.exe. Keep all nine .delta files with Patch.exe.

   RandomChat
     RandomChat.exe
     RandomChat_Data
     RandomChat-English-v0.1.4-beta
       Patch.exe
       Patch.cs
       README.txt
       0.delta, 1.delta, 2.0.delta through 2.5.delta, 3.delta

4. Run Patch.exe from the extracted folder. Check the displayed path.
   Type I and press Enter. Wait for "English installed and verified."
5. Start the game through Steam and choose the dating-sim mode.

RESTORE
Close the game. Run the same Patch.exe, type U and press Enter.
Verified original files are retained under RandomChat_Data in
RandomChat-English-backup-20314981. Keep this backup for restoration.
You can remove the extracted installer folder after restoring.
Saves are outside the four patched files.

COMPATIBILITY AND RECOVERY
The patch checks the exact input files before applying changes. Steam
updates, other mods or an earlier English patch may cause a mismatch.
Restore any other mod first. Never rename or substitute another build's
files to force the check. If an interruption leaves a mixed installation,
back up any other mods and use Steam's Verify integrity of game files.
This may install a newer version that needs an updated patch.

HOW IT WORKS
The installer applies binary differences to resources.assets, level0,
sharedassets0.assets and Managed/Assembly-CSharp-firstpass.dll. The
assembly changes support English UI text and word wrapping. The installer
verifies SHA-256 hashes and keeps originals. It makes no network requests.
No full game files are included. This unsigned utility requires write
access to the game folder and Windows .NET Framework 4.8. If unsure,
review Patch.cs or build it from the included source. Do not disable
security software. From a .NET Framework Developer Command Prompt, run

csc /nologo /optimize+ /platform:x64 /out:Patch.exe Patch.cs

REPORT A PROBLEM
Include the game build, route, preceding choice and a screenshot showing
the entire text box. Hide personal information and mark story spoilers.
Random Chat belongs to its respective rights holders. This is an
independent fan project and is not endorsed by the game's creators.
