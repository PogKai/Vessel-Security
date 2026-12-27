# Vessel Security 1.0.0-rc.1

Kerbal Space Program · LunaMultiplayer 0.29.2 · Release candidate pending internet testing

Protect a vessel with a four-digit PIN or let a trusted pilot fly it without the PIN. The server enforces access for everyone.

[Players](#players) · [Hosts](#hosts) · [Sharing](#trusted-pilots) · [Troubleshooting](#troubleshooting) · [Commands and examples](Commands.md)

## Install

**Joining with chat only?** Skip the download. Send `!help` in LMP chat and wait for a private **[Vessel Security]** reply before sending a PIN. Digits sent alone are public.

1. Extract **Vessel-Security-1.0.0-rc.1.zip** into a temporary folder.
2. Close KSP before installing the player files. For a server install, stop LMP and back up the entire universe first.
3. **Upgrading from RetooledSecurity?** Before copying files, move the old `GameData/RetooledSecurity/Plugins/RetooledSecurity.dll` or `Plugins/RVS.dll` out of its plugin folder. Keep `PluginData/Keys` and `Universe/RVS` in place.
4. Choose the row for your role. If you host and play, follow the player row on your gaming PC and one host row on the server.

| Role | Open | Copy | Destination |
| --- | --- | --- | --- |
| Player | `Players` | Drag `GameData` | KSP folder containing `KSP_x64.exe` |
| Local host | `Hosts` | Drag `Plugins` | LMP folder containing `Server.exe` |
| Remote host | `Hosts/Plugins` | Upload `VesselSecurity.Server.dll` | `Plugins` on the LMP server |

**Updating from 0.5.1 or an older internal build?** Replace the DLLs for your role even if an internal build shows the same version. Keep `Universe/RVS` on the server.

**Merge folders.** Leave `Players` and `Hosts` behind. If prompted to replace an entire folder, cancel and copy its contents into the matching folder instead. Keep other mods and plugins intact.

### Check the installation

- **Player** — Look for `GameData/VesselSecurity/Plugins/VesselSecurity.dll` under KSP. Keep LMP and compatible Harmony installed. Join a server running Vessel Security and open **LMP → Vessel Security** in flight.
- **Host** — Look for `Plugins/VesselSecurity.Server.dll` under the server folder. Start LMP and check for **Vessel Security ready**. Run `/vs help` in the server terminal.
- **Missing menu or startup message?** Check for an extra folder such as `GameData/GameData` or `Plugins/Plugins`.

[Host passwords and recovery](#hosts) · [Chat commands](Commands.md#lmp-chat)

## Players

While flying a public craft, open **LMP → Vessel Security**. Choose **Set PIN** and enter four digits twice, or choose **Generate random PIN**. The vessel locks when you leave. Each launch starts public, even if you reuse a design. In the editor, **Open on next flight** brings up the controls after launch.

**Change a number** — Open Permissions, search by name, ID or `#42` and select the craft. Change its number without resetting the PIN or trusted pilots. In chat, send `!vessels`, then `!number 42 57` to change #42 to #57.

### Returning to a vessel

- **Owner or trusted pilot** — Select the parked craft and choose **Resume control** using the same LMP name and device.
- **Guest** — Spectate the vessel and choose **Unlock**. Enter the PIN for access until you leave. An active pilot must leave first.
- **Forgot the PIN?** Resume as owner and select **View current PIN**, **Change PIN** or **Reset PIN**. You can also reset a parked craft’s PIN through **Permissions**.
- **Make it public** — Choose **Remove protection** in flight or **Make public** in Permissions. This clears the PIN, ownership and trusted list.

**Vessel number** — Leave it on **Auto** or click it before setting the PIN to choose a free number from 1 to 999. Everyone on the server shares that range. Public craft, debris and craft without a command part have no number. Temporary power loss does not affect numbering. If all numbers are taken, Auto still protects the craft using its LMP ID. A number is freed when the server confirms recovery or destruction, or when the owner makes the craft public.

### Playing through chat

Send `!help` and **wait for a private [Vessel Security] reply** before sending a PIN. If no reply arrives, ask the host. Digits sent alone are public. Private replies may stay in chat history. Use a game-only PIN.

Use `!status` to check the selected craft. `!lock 0472 42` sets a PIN and requests number 42. Substitute your own PIN and number. See [Commands.md](Commands.md#lmp-chat) for exact syntax, examples and language options.

## Trusted pilots

1. Ask your friend to join. Open **LMP → Vessel Security → Permissions** at the Space Center or in flight.
2. Select your vessel. If two have the same name, compare their IDs with `!status` while the correct vessel is selected.
3. Under **Pilot access**, choose **Allow** beside the exact online name. A check mark confirms access. Your friend can resume the parked craft without seeing or changing the PIN.

**In LMP chat**, send `!vessels`, then `!pilots 1` for vessel 1. If your friend is pilot 2 under **Allow**, send `!allow 1 2`. Use the numbers in your own replies. The owner’s **Copy name** button copies the full LMP name.

**The ID belongs to the vessel.** You don’t need a player ID. The server matches the pilot’s LMP name and device. [Chat walkthrough](Commands.md#manage-trusted-pilots)

- **Missing name** — Refresh the list, check the next page and look for an existing check mark. If two players have identical names, wait until the intended player can be identified.
- **New name or device** — Revoke the old entry and grant access again while the player is online.
- **Remove access** — Choose **Revoke** even if the player is offline. A seated pilot keeps control until departure. If they know the PIN, change it too. Resetting a PIN keeps the trusted list.

## Hosts

If you use strict LMP mod control, allow `VesselSecurity.dll` without requiring it. This lets players join with chat alone. Resolve storage or identity warnings before opening the server to players.

### Admin and host access

For in-game management, set two different passwords in the **server terminal**. Type passwords only at the hidden prompts. Use 16–128 printable ASCII characters with no leading or trailing spaces.

1. Run `/vs password`, choose **1** and enter the private host password twice.
2. Run `/vs password` again, choose **2** and enter the shared admin password twice.

Repeat the relevant step to reset a forgotten password.

Open **LMP → Vessel Security → Admin** and sign in with the shared password. **Host** appears inside Admin and requires the private password.

- **Admins** can see protected PINs, manage pilots and recover parked vessels. Share the admin password only with people you trust.
- **Hosts** can change passwords, end sessions, switch the private welcome on or off and remove protection from an occupied craft. The active pilot keeps control.
- **Signing out** — Use **Log out**. Closing the window leaves the session active until disconnect or 15 minutes of inactivity. Rotate the shared password to prevent a former admin signing back in.

The default welcome directs each joining player to `!help` once per connection. Disabling it leaves protection and private command replies active. [Terminal commands](Commands.md#server-terminal)

### Custom command parts

Pods, probes and external command seats work with their usual KSP modules. For a custom controller, put its saved command module name on a separate line in `Universe/RVS/ControlModules.txt` and restart LMP. Leave this file out for stock parts.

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
