# Vessel Security 0.5.0

Kerbal Space Program · LunaMultiplayer 0.29.2 · Prerelease

Protect a vessel with a four-digit PIN or let a trusted pilot fly it without the PIN. The server enforces access for everyone.

[Players](#players) · [Hosts](#hosts) · [Sharing](#trusted-pilots) · [Troubleshooting](#troubleshooting) · [Commands and examples](Commands.md)

## Install

Extract the ZIP first. Follow the steps for your role. If you host and play, do both.

**Joining through chat?** You can skip installation. See [Playing through chat](#playing-through-chat).

**Merge folders and keep existing files.** If you only see an option to replace the entire folder, cancel and copy the contents into the matching folder instead.

**Upgrading from RetooledSecurity?** Close KSP and stop the server. Move the old DLLs out of their plugin folders before installing. Keep `PluginData/Keys` and `Universe/RVS` in place.

- Old client file — `GameData/RetooledSecurity/Plugins/RetooledSecurity.dll`
- Old server file — `Plugins/RVS.dll`

## Players

1. Close KSP. Keep your existing LMP and compatible Harmony installation.
2. Open `Players` and drop `GameData` beside `KSP_x64.exe`.
3. Check the installed path — `GameData/VesselSecurity/Plugins/VesselSecurity.dll`.
4. Join the server. While flying a public craft, open **LMP → Vessel Security**.

Choose **Set PIN** and enter four digits twice, or choose **Generate random PIN**. The vessel locks when you leave. Each launch starts public, even if you reuse a design. In the editor, **Open on next flight** brings up the controls after launch.

### Returning to a vessel

- **Owner or trusted pilot** — Select the parked craft and choose **Resume control** using the same LMP name and device.
- **Guest** — Spectate the vessel and choose **Unlock**. Enter the PIN for access until you leave. An active pilot must leave first.
- **Forgot the PIN?** Resume as owner and select **View current PIN**, **Change PIN** or **Reset PIN**. You can also reset a parked craft’s PIN through **Permissions**.
- **Make it public** — Choose **Remove protection** in flight or **Make public** in Permissions. This clears the PIN, ownership and trusted list.

### Playing through chat

Send `!help` and **wait for a private [Vessel Security] reply** before sending a PIN. If no reply arrives, ask the host. Digits sent alone are public. Private replies may stay in chat history. Use a game-only PIN.

Use `!status` to check the selected craft. See [Commands.md](Commands.md#lmp-chat) for exact syntax, examples and language options.

## Trusted pilots

1. Ask your friend to join. Open **LMP → Vessel Security → Permissions** at the Space Center or in flight.
2. Select your vessel. If two have the same name, compare their IDs with `!status` while the correct vessel is selected.
3. Under **Pilot access**, choose **Allow** beside the exact online name. A check mark confirms access. Your friend can resume the parked craft without seeing or changing the PIN.

**The ID belongs to the vessel.** You don’t need a player ID. The server matches the pilot’s LMP name and device. [Chat walkthrough](Commands.md#manage-trusted-pilots)

- **Missing name** — Refresh the list, check the next page and look for an existing check mark. If two players have identical names, wait until the intended player can be identified.
- **New name or device** — Revoke the old entry and grant access again while the player is online.
- **Remove access** — Choose **Revoke** even if the player is offline. A seated pilot keeps control until departure. If they know the PIN, change it too. Resetting a PIN keeps the trusted list.

## Hosts

1. Stop LMP and back up the entire universe, including `Universe/RVS` if present.
2. Open `Hosts` and drop `Plugins` beside `Server.exe`.
3. Check the installed path — `Plugins/VesselSecurity.Server.dll`.
4. Start LMP and look for **Vessel Security ready**. Resolve storage or identity warnings before players join.
5. If you use strict mod control, allow `VesselSecurity.dll` without requiring it for chat-only players.

### Admin and host access

Run `/vs password` twice in the **server terminal**. Choose **1** to set the private host password, then **2** to set a different shared admin password. Use 16–128 printable ASCII characters with no leading or trailing spaces. Enter each password twice at the hidden prompts. Repeat the relevant step to reset a forgotten password.

Open **LMP → Vessel Security → Admin** and sign in with the shared password. **Host** appears inside Admin and requires the private password.

- **Admins** can see protected PINs, manage pilots and recover parked vessels. Share the admin password only with people you trust.
- **Hosts** can change passwords, end sessions, switch the private welcome on or off and remove protection from an occupied craft. The active pilot keeps control.
- **Signing out** — Use **Log out**. Closing the window leaves the session active until disconnect or 15 minutes of inactivity. Rotate the shared password to prevent a former admin signing back in.

The default welcome directs each joining player to `!help` once per connection. Disabling it leaves protection and private command replies active. [Terminal commands](Commands.md#server-terminal)

### Recovery and backups

**Owner changed name or device?** Verify the owner, have them join and wait until the craft is parked. Check its ID, then choose **Transfer ownership** beside the correct pilot in Admin, or use `/vs vessels` → **2**. The recipient gets a new PIN privately. They must add trusted pilots again.

**Backups** — Stop the server and save the whole universe. Keep `Universe/RVS/locks.json` and `identity.key` together and private. If the database or key is damaged, restore a matching backup. An older backup can restore previous PINs and owners.

**Uninstalling** — Removing the client leaves server locks in place. Before removing the server plugin, tell players to stop sending PIN commands. Stop the server and back up the universe first. Restarting without the plugin disables protection and private command handling for everyone.

## Troubleshooting

| Problem | What to do |
| --- | --- |
| Menu missing or offline | Check for nested `GameData/GameData` or `Plugins/Plugins` folders. Verify the installed paths above. Ask the host to run `/vs help`. |
| Wrong PIN or missing field | Check all four digits. Use `!help unlock` for syntax. You can retry immediately. |
| Vessel busy or unknown | Wait for the pilot to leave and for LMP to sync. Select the craft again and check `!status`. |
| Docking or boarding blocked | Unlock before docking. If both craft are protected, one owner must remove protection first. After EVA, follow the private prompt and check the Kerbal’s location before retrying. |
| Crew, orbit or parts look wrong | Reconnect before flying or boarding again. Verify the vessel ID after a split. New separated craft inherit the PIN and owner. Grant trust separately. |

Use a trusted server. A PIN controls piloting. It cannot prevent collisions or weapon damage.

© 2026 PogKai · CC BY-NC-SA 4.0 · See LICENSE.md in the ZIP.
