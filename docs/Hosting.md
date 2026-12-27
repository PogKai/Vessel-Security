# Hosting Vessel Security

[Terminal commands](Commands.md#server-terminal) · [Passwords](#set-up-the-two-passwords) · [Recovery](#recover-a-vessel) · [Upgrades](#upgrading-to-vessel-security) · [Backups](#backups)

## Install the server plugin

1. Stop LMP and back up the **whole universe**. Extract `Vessel-Security-1.0.0-rc.1.zip` to a temporary folder and open it. [Upgrading from an older version?](#upgrading-to-vessel-security)
2. Install the plugin on the machine running LMP. Choose one method.
   - **Local server** — Open `Hosts` and drag `Plugins` beside `Server.exe`. Merge folders. If merging is unavailable, copy only `VesselSecurity.Server.dll` into the existing `Plugins` directory.
   - **Remote server** — Upload `Hosts/Plugins/VesselSecurity.Server.dll` to the server’s `Plugins` directory.
3. Check that the server has exactly one `Plugins/VesselSecurity.Server.dll`.
4. Start LMP, check for **Vessel Security ready** and run `/vs help` in the server terminal. Resolve storage or identity warnings before players join.
5. If you use strict mod control, allow the client DLL `VesselSecurity.dll` without requiring it. Players can join with standard LMP chat.
6. Join as a player and send `!help`. Confirm that **[Vessel Security]** replies privately. By default, each connection also gets a welcome message shortly after its first authenticated LMP status update.

The server creates `Universe/RVS`. Keep it private. Send players the release ZIP only.

## Set up the two passwords

1. In the interactive **server terminal**, type `/vs password`. Choose **1** for the private host password. Wait for the hidden prompt. Enter the password twice. Use 16–128 printable ASCII characters with no spaces at either end.
2. Type `/vs password` and choose **2** for the shared admin password. Choose a different password and share only this one. Keep the host and LMP server passwords private. Never put a password on a command line or in chat.
3. Close KSP. From `Players`, merge `GameData` into your KSP directory. Open **LMP → Vessel Security → Admin**, enter the shared password and choose **Log in**. Only a signed-in admin sees **Host** at the bottom of the vessel list. Select it and enter the private host password to open host controls.
4. If you forget a password, repeat its terminal command. No restart or manual file creation is needed. Vessel Security stores salted verifiers in **Universe/RVS/admin.key** and **Universe/RVS/host-password.key**. Upgrading keeps the existing shared password and vessel locks. Old host pairing records and individual appointments no longer authorize access.

## Host screen

| Control | What it does |
| --- | --- |
| **Admin password** | Set a replacement twice. Everyone signs out of both menus, including you. Give the new password only to current admins. |
| **Host password** | Replace the private password and end all host sessions. Admin sessions remain active. |
| **Welcome message** | Shows the current setting. Select it to switch private greetings on or off. The setting survives server restarts. |
| **Other admins** | Refresh to see other signed-in admins. **Revoke** ends a session. Anyone with the shared password can sign back in. |
| **Disable** | Remove the shared password and end all management sessions. Restore access in the server terminal with `/vs password` → **2**. |
| **Vessels** | Inspect the fleet, manage trusted pilots and transfer a parked lock. Only the host can make an occupied vessel public. The current pilot keeps control. |
| **Help → Server console** | Read the command reference. Run commands in the server terminal. |
| **Log out** | End both sessions. Closing Host with the X leaves Admin signed in. |

Host and admin access apply only to Vessel Security. They do not confer LMP moderation rights. Ordinary users and chat-only players can still manage their own craft.

## In-game administration

Open **LMP → Vessel Security → Admin** and sign in with the shared password. **Log out** ends the session. Closing the window keeps it open until disconnect or 15 minutes of inactivity.

| Role | What they can manage |
| --- | --- |
| Admin | See protected vessels and piloted public craft, distinguish owner from current pilot, reveal PINs for up to 30 seconds and manage trusted pilots. Transfer or remove protection while parked. |
| Host | All admin controls, plus passwords, welcome messages, session revocation and the override to make an occupied vessel public. The pilot keeps control. |
| Terminal operator | Use `/vs` locally if the GUI is unavailable. Use `/vs help` for the [command reference](Commands.md#server-terminal). |

Share the admin password only with people you trust to see **every protected PIN**. Revoking a session signs the admin out. Change the shared password to prevent them signing back in.

## Find a vessel

In **Admin**, search by name, `#42`, LMP ID, owner or current pilot. The state filter cycles through **All**, **Locked**, **In use** and **Public**. Public vessels appear only while piloted. Select a result to check the full ID before a transfer. Owners change numbers in their own **Permissions** view.

## Custom command modules

Pods, probes and external seats using `ModuleCommand`, `KerbalSeat` or `ModuleKerbalSeat` work by default. For a modded controller with a different saved module name, add that exact name on its own line in `Universe/RVS/ControlModules.txt` and restart LMP. This optional file accepts up to 64 names. Only list modules that can command a vessel. Crew seats, antennas and control surfaces alone do not qualify.

## Recover a vessel

1. Verify the request with the owner. Have them join from the new device with the exact LMP name they want to keep.
2. Wait until the vessel is parked. Check its ID, especially if multiple craft have the same name.
3. In **Admin**, select the vessel and choose **Transfer ownership** beside the correct online player. In the terminal, `/vs vessels` → **2** offers the same recovery.
4. Confirm the vessel and recipient. Transfer clears trusted pilots, replaces the PIN and privately sends the new PIN to the recipient. Ask them to check `!vessels` and re-add trusted pilots.

**Make public** removes the lock for everyone. Use it only when that is the intended result. There is no master PIN or username exemption.

## Upgrading to Vessel Security

**Check for old DLLs first.** Merging folders leaves older plugins with different names in place. Stop KSP and LMP, back up the universe and move any `GameData/RetooledSecurity/Plugins/RetooledSecurity.dll` and `Plugins/RVS.dll` outside the game and server. Leave `RetooledSecurity/PluginData/Keys` and `Universe/RVS` in place. Install the new files using the same drag-and-drop steps as a fresh install.

**From 0.5.1** — Stop LMP, back up the universe and replace the server DLL. Keep `Universe/RVS` intact. Update the player DLL with KSP closed for fleet search and renumbering in Permissions.

**From 0.5.0** — Stop LMP, back up the universe and replace the server plugin. Existing eligible locks receive free numbers on startup. The server checks saved command modules independently of crew and electric charge. It keeps PIN records for craft that lose their last command part, but releases the number. Keep the entire `Universe/RVS` folder. Players can update the client DLL for the number picker and **Copy name**, or use LMP chat.

**From internal builds 0.13.x or 0.14.0** — The prerelease numbering starts at 0.5.0. Replace files manually even if an installer reports a newer version. Close KSP before replacing the client DLL in GameData.

**Server upgrade** — Stop the server, back up the complete universe and replace **Plugins/VesselSecurity.Server.dll**. Keep **Universe/RVS** in place. Players can keep their current panel.

Leave **Universe/RVS** in place. The server still reads the existing lock records, identity key and password verifiers there. The previous terminal prefix remains compatible. The server ignores any leftover admin.txt file. Remove it privately after checking the saved login. If a password was only in that file, set it in the interactive terminal.

## Backups

Stop the server and back up the complete universe. Keep `Universe/RVS/locks.json` with its matching `identity.key`. This folder also holds the password verifiers and the welcome preference. The server creates `welcome.off` when greetings are disabled.

- **Missing server key** — Existing locks and guest PIN access remain, but automatic ownership and new locks are unavailable. Restore the matching key and restart.
- **Damaged database** — On startup the plugin can restore a missing or malformed primary from `locks.json.bak`. If both current copies fail, control is blocked. Restore a known good backup before admitting players.
- **Older snapshot** — `locks.json.previous` can contain outdated owners and PINs. Removing every database copy loses the lock records.
- **Missing vessel** — Check `/vs vessels` before clearing a lock. A vessel missing at startup is kept for review. The server hides a confirmed removal from Permissions and chat during cleanup. It releases the number after a 15-second grace period once the pilot, LMP record and vessel file are gone. Unexplained disappearances have a two-minute grace period.

## Removing Vessel Security

Removing the client leaves locks in place. Players can still use LMP chat.

Before removing the server plugin, tell players to stop sending PIN commands. Stop LMP, back up the universe and remove the server DLL. Restarting without it disables protection and private command handling for everyone. The craft remain in the universe. Check saved locks before reopening a reinstalled server.

## What the lock covers

The server checks control requests and protected vessel changes. It cannot stop every collision, weapon impact or physics interaction. Use a trusted group. Four-digit PINs allow immediate retries, and LMP supplies the name and device ID.

The database stores a PIN verifier, encrypted PIN and owner name, trusted pilot names and vessel-specific identity fingerprints. Lock records omit raw device IDs. LMP logs may contain player and device information. Protect logs, keys and backups. A second chat plugin that uses `!` commands may conflict with Vessel Security.

[Player guide](Guide.md) · [Commands](Commands.md)
