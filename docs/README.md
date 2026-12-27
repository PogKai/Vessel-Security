# Vessel Security 0.5.0 • Start here

Kerbal Space Program · LunaMultiplayer 0.29.2 · Prerelease

Extract Vessel-Security-0.5.0.zip to a temporary folder first. Open the extracted folder. Choose the steps below for your role. A host who also plays follows both sets of steps.

## Upgrading from RetooledSecurity?

With KSP and LMP closed, move only the old DLLs out of their plugin folders before installing. Keep the old PluginData/Keys folder and the server’s Universe/RVS folder.

- Player copy to remove if present — GameData/RetooledSecurity/Plugins/RetooledSecurity.dll
- Server copy to remove if present — Plugins/RVS.dll

## Players

1. Close KSP. Keep your existing LMP and compatible Harmony installation.
2. Open Players. Drag GameData into the KSP folder that contains KSP_x64.exe.
3. Merge with the existing GameData folder. Your file should be here:

   GameData/VesselSecurity/Plugins/VesselSecurity.dll

4. Launch KSP and join the server. Open LMP → Vessel Security in flight. Choose Set PIN and enter four digits twice. Your vessel locks when you leave.

## Hosts

1. Stop LMP and back up the entire universe, including Universe/RVS if present.
2. Open Hosts. Drag Plugins into the LMP server folder.
3. Merge with the existing Plugins folder. Your file should be here:

   Plugins/VesselSecurity.Server.dll

4. Restart LMP and check for “Vessel Security ready”.
5. Type /vs password in the server terminal. Choose 1 for your private host password. Repeat the command and choose 2 for the shared admin password. Enter passwords only at the hidden prompts.

## Keep your other mods

Drag only GameData or Plugins. Leave the Players and Hosts folders behind. If asked to replace the whole folder, cancel and copy only the contents into the matching folder. Replace only an older Vessel Security file. Avoid GameData/GameData or Plugins/Plugins.

## Joining without the mod

You can skip installation and use LMP chat. Send !help and wait for a private [Vessel Security] reply before sending a PIN. Never send the four digits alone. Ordinary chat is public.

## Share a vessel

Open LMP → Vessel Security → Permissions. Choose the craft by name and ID. Click Allow beside a friend’s exact online name. A check mark confirms access. Your friend can now resume the parked craft without the PIN.

In chat, use !vessels to find the vessel ID. Use !vessels ID to check available names, then !allow ID Player Name. You never need a player ID.

## Find the right guide

- [Commands.md](Commands.md) — Chat and server commands with examples.
- [Guide.md](Guide.md) — Flying, PINs, trusted pilots, languages, docking and troubleshooting.
- [Hosting.md](Hosting.md) — Admin and host access, recovery, upgrades and backups.

Open any .md file in a text editor to read it offline.

© 2026 PogKai · CC BY-NC-SA 4.0
