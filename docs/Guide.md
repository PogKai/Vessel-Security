# Vessel Security 0.5.0 prerelease • LunaMultiplayer 0.29.2

A vessel is public until its pilot chooses a PIN in flight. Each launch has a separate lock. The in-game GUI comes standard with Vessel Security. Players who join without the mod use LMP chat to manage vessels and enter PINs. The server enforces the same protections for everyone.

## Install from one ZIP

- **Players** — Close KSP and merge the included **GameData** folder into the KSP directory beside KSP_x64.exe. Keep your existing LMP and compatible Harmony installation. Open **LMP → Vessel Security** in flight. Select **Set PIN** to enter four digits twice or **Generate random PIN** to let the server choose.
- **Hosts** — Stop LMP, back up the universe and copy **Server/Plugins/VesselSecurity.Server.dll** into the LMP server’s **Plugins** directory. Restart and check for **Vessel Security ready**. If you also play, install **GameData** in your own KSP directory.
- **Joining without the mod** — No download is required. Use the commands below. The server cannot install the GUI on your computer.

## Private welcome

By default, the server sends one private chat message per connection to players with or without the GUI. It waits about two seconds after your first authenticated LMP status update. It uses your session language if known and otherwise defaults to English.

> [Vessel Security] Vessel PINs are enabled. Type !help in chat or open LMP → Vessel Security if installed.

Changing vessels or scenes does not repeat the message. Reconnecting starts a new session. Hosts can disable the greeting without affecting PIN prompts, protection or command replies.

## Chat access without the mod

Send **`!help`** in LMP chat. Wait for a private **[Vessel Security]** reply that includes `!lock` and `!unlock`. If you don’t see it, stop and check with the host before sending a PIN. Ordinary messages, including numbers, are public.

| Everyday command | What it does |
| --- | --- |
| `!status` | Check which vessel is selected and what you can do. Wait for this reply after switching craft. |
| `!lock` | Protect the public craft you’re flying. Add four digits to choose the PIN, as in `!lock 0123`. Leave them off for a random PIN. |
| `!unlock` | Resume a parked craft as its owner or a trusted pilot. Guests spectate the craft and use `!unlock 0123` with the actual PIN. If a pilot just changed, check `!status` and wait for LMP to sync. |
| `!vessels` | List your protected craft. Copy an ID into `!vessels ID` to see that vessel’s pilots and available actions. |

Protection starts when the pilot leaves. A guest can fly until departure. Nobody can displace an active pilot by entering the PIN. Owners and trusted pilots must return with their original LMP name and device.

## Languages

The overlay follows the language in LMP settings. If LMP has no supported selection, it tries KSP’s language and then English. Open the panel in flight to send your language preference to the server. The server uses English for standard LMP clients until they choose a language.

In LMP chat, type `!language` to see the choices. Use `!language fr` for French, for example. `!lang` is a shortcut. Your choice affects only your private Vessel Security replies on this connection. It overrides the panel’s language for chat until you send `!language auto` or reconnect. Commands and error codes stay the same for everyone.

| Code | Language | Code | Language |
| --- | --- | --- | --- |
| en | English | es | Español |
| fr | Français | de | Deutsch |
| it | Italiano | nl | Nederlands |
| da | Dansk | sv | Svenska |
| fi | Suomi | pl | Polski |
| cs | Čeština | ru | Русский |
| ja | 日本語 | zh | 简体中文 |

Each DLL contains its own translations. Chat-only players need no extra download. Console output, host commands and this guide are in English. If you see missing glyphs, check whether the selected KSP font supports your script.

## Private command help

- Use `!help` for the four everyday commands. Use `!help unlock` for one command.
- Append `help`, `?` or `--help` to any player command. For example, `!resetpin help` explains the syntax and leaves your PIN unchanged. You can request help before entering flight.
- When Vessel Security recognizes a malformed command it sends only you a correction, without repeating the values you entered. For example, a guest sending `!unlock` with no PIN receives `E02 - Missing argument. • Usage !unlock PIN • Enter the four-digit PIN` in English. Replace PIN with four digits.
- Every message whose first non-whitespace character is `!` is a command. An unknown command, even a lone `!`, gets only the private reply `[Vessel Security] Unknown command. Please try again.` in your selected language. Vessel Security never guesses what you meant. An exclamation point later in a sentence is ordinary punctuation.
- Hosts should upgrade the server first. The current overlay also supports automatic ownership. Vessel Security consumes all leading `!` messages it receives, including commands another chat plugin might use. Check compatibility with other chat plugins.

## Owner actions in flight

While flying your protected vessel, send `!status` for owner controls. Commands ignore capitalization. Send one per message.

| Command | What it does |
| --- | --- |
| `!showpin` | Show your PIN privately. It remains in your chat history. |
| `!resetpin` | Generate a random replacement. Use `!resetpin 0123` to choose one. The previous PIN stops working. Trusted pilots keep access. |
| `!makepublic` | Review the warning. Send `!makepublic confirm` to remove the PIN, ownership and trusted list. |

Only use disposable game PINs and trusted servers. Chat commands travel via LMP. On this server Vessel Security consumes all messages starting with `!` before normal LMP broadcast and replies only to the sender. **Numbers in ordinary chat are public**, including a four-digit message on its own. Always use the command prefix or enter digits directly into the focused keypad. Vessel Security also filters likely pasted commands and slash-prefixed PIN command mistakes. Ordinary text, other plugins, client logs or a missing server plugin can expose secrets. LMP messages are not end-to-end encrypted. Use the overlay to avoid putting secrets in chat.

**Upgrading** — Install the server update first. Existing locks and previous command spellings still work. The 0.13.x and 0.14.0 panels remain compatible.

## Permissions without flying

Open **LMP → Vessel Security → Permissions** to select a protected vessel you own. Use **Help** for player help. Select an online player to allow them to fly on their current LMP name and device. They can use `!unlock` or the panel without knowing the PIN. They cannot read or change the PIN or delegate access. Revoking access takes effect on departure for a seated pilot. A person who knows the PIN can still unlock with it, so change the PIN as well if needed.

| Chat command | Purpose |
| --- | --- |
| `!vessels [PAGE]` | List your vessels and short IDs, five per page starting at 1. |
| `!vessels ID [PAGE]` | List trusted pilots and eligible online players for one vessel. |
| `!allow ID Player Name` | Trust one connected player using their exact name, including repeated spaces. |
| `!revoke ID Player Name` | Remove trust even while the player is offline. |
| `!resetpin ID confirm` | Generate a private replacement for a parked vessel. Trusted pilots keep access. |
| `!makepublic ID confirm` | Remove protection and trusted pilots from a parked vessel. |

Use `!vessels` to find the short ID, then `!vessels ID` to preview eligible and trusted players. Include the exact name to change access. For a parked vessel, include both its ID and the word `confirm` when resetting its PIN or making it public. Use the next-page command in the reply for longer lists. The server supplies a longer ID when the first eight characters collide. A separated vessel inherits the owner and PIN. Assign trusted pilots separately.

## In-game GUI

The installed client file is **GameData/VesselSecurity/Plugins/VesselSecurity.dll**. Keep any old Keys folder private until older locks have been migrated.

Tap **LMP → Vessel Security** in flight to open or close the panel immediately. At the Space Center or in the editor, the same button shows or hides the instructions and **Open on next flight**. Folding the instructions keeps that choice. The checkbox clears after it opens the panel on the next flight. PINs belong to a live vessel, never to the saved design.

- While driving a public vessel, choose **Set PIN**, enter it twice and save, or choose **Generate random PIN**. Ownership follows the same rules as chat. The overlay creates no new key files.
- Guests use **Unlock** or **Spectate**. Owners use **Resume control**, **View current PIN**, **Change PIN**, **Reset PIN** or **Remove protection**. Displayed PINs are masked, can be shown for up to 60 seconds and clear on close or vessel switch.
- Switch between chat and the overlay at any time. Installing or removing the overlay does not change ownership.
- **Offline** means the client cannot confirm access. Check the connection and server plugin. A client by itself cannot protect vessels.

## Ownership and recovery

Vessel Security uses the LMP name exactly, including capitalization, and the device identifier reported by LMP. Different names on the same machine have separate rights. Two people sharing both the name and device look like one owner. LMP supplies these values from the client. Use this mode with a trusted group. The pair does not prove account ownership.

| Situation | What to do |
| --- | --- |
| Forgot the PIN | Resume as owner. Use `!showpin` to view it or `!resetpin` to replace it. |
| New PC, changed name or changed device ID | Use the original pair or ask the host for recovery while the vessel is parked. A PIN alone grants guest access. |
| LMP identity unavailable | Check the server log and device support. No lock can be created with a blank or unsupported identifier. |
| Older chat lock | Use `!resume KEY` once with the original 24-character key to bind that lock to your current name and device. |
| Older GUI lock | Keep the original local key and choose **Resume control** with the updated overlay. Once migrated, Vessel Security ignores the old key. |
| Missing legacy key or shared lock | Ask the host to verify you and recover the parked record. Older locks without display data require a new PIN before display. Reset six-digit locks to four digits. |
| Vessel busy or no vessel confirmed | Wait for the pilot to leave and LMP to sync. Select the parked vessel, wait for the private hint or repeat `!status`. The chat shortcut requires a live spectator lock and matching LMP status. |
| E01 / E02 / E03 / E04 | Wrong PIN / use four digits / choose a different PIN / likely secret withheld. Retry immediately. E04 never performs the intended command. |

## Docking, EVA and separation

When LMP reports an attempted docking or boarding of a protected vessel, Vessel Security checks the current pilot. An unauthorized pilot receives a private message and a control correction. LMP switches the player to spectating when that vessel is active. If another pilot is seated, wait for them to leave. Otherwise, select the parked vessel and use `!unlock PIN` or the keypad. The owner can use `!unlock`. Repeated contact with the same vessel is grouped to limit duplicate prompts.

Vessel Security rejects unauthorized changes to the protected craft. A local animation may occur before LMP receives the correction. For a parked craft, the server can hold a matching boarding update of up to 2 MiB for 30 seconds. It applies that update only if the same connection gains control of the same protected vessel in time. A rejected docking is never replayed. Unlock before docking if possible. If KSP loses the active selection during coupling, the overlay can return focus to the loaded, guarded survivor for up to four seconds. Chat-only players may need to reselect it. Check `!status` before entering your PIN.

While the PIN prompt is open, a Kerbal who boarded from a tracked EVA remains outside in the server’s vessel list. LMP may already show the Kerbal aboard on the boarding player's screen. After authorization, the server checks for the Kerbal in the destination’s crew list before retiring the tracked EVA. Disk saves follow LMP’s regular backup interval. If you cancel, disconnect or wait longer than 30 seconds, reload the scene and check the Kerbal's location before boarding again. A late unlock grants control without applying the expired boarding update.

The overlay checks the spectator crew count after LMP reloads the active ship and refreshes the list if it disagrees with the occupied seats. If you still see a stale count, reconnect to the server and check the vessel ID before moving crew.

- A split or undock reported by the authorized pilot gives the new vessel the original owner and PIN. Future changes apply independently. A temporary guest grant stays with the piloted ID.
- When the protected vessel is absorbed into a public one, Vessel Security guards the surviving ID where it can confirm the pilot. A rejected merge keeps the original record. Check both craft before removing protection.
- Vessel Security declines merges between two protected vessels. When the protected target is still selected in spectator mode, Vessel Security sends the saved vessel back to the affected player to correct a local join. Arrange for one owner to remove protection before docking them. A guest cannot authorize recovery, deletion or removal of protection.
- Vessel Security retires locks after a confirmed removal and a grace period. It also checks for vessels seen by the server that subsequently disappear from memory and disk. A lock missing from the universe at startup is kept for host review. Use `/vs vessels` to review protected craft before clearing a verified orphan.

## Upgrading to Vessel Security

**From the first 0.5.0 package** — Stop the server and KSP. Replace the server DLL for the greeting and the client DLL for the Host toggle. Keep the existing universe and settings.

**From internal builds 0.13.x, 0.14.0 or 1.0.0-rc.1** — The prerelease numbering starts at 0.5.0. Replace files manually even if an installer reports a newer version. Close KSP before replacing the client DLL in GameData.

**Server upgrade** — Stop the server, back up the complete universe and replace **Plugins/VesselSecurity.Server.dll**. Keep **Universe/RVS** in place. Players can keep their current panel.

**From older versions** — Stop KSP and the server. Back up the complete universe. Replace the old server plugin **Plugins/RVS.dll** with **Plugins/VesselSecurity.Server.dll**. Players upgrading the GUI should remove the old **GameData/RetooledSecurity/Plugins/RetooledSecurity.dll** and install **GameData/VesselSecurity/Plugins/VesselSecurity.dll**. Keep any older PluginData/Keys directory. Do not load both versions together.

Leave **Universe/RVS** in place. The server still reads the existing lock records, identity key and password verifiers there. The previous terminal prefix remains compatible. The server ignores any leftover admin.txt file. Remove it privately after checking the saved login. If a password was only in that file, set it in the interactive terminal.

## Host setup and in-game controls

1. Stop the LMP server and back up its universe. Extract the package to a temporary directory. Copy **Server/Plugins/VesselSecurity.Server.dll** to **Plugins/VesselSecurity.Server.dll** beside the server's other plugins. Keep only one copy. Do not put the client in the server Plugins folder.
2. Start the server and check for **Vessel Security ready** and no storage or identity errors before admitting players. Stop it for backups. Preserve the whole universe, including **Universe/RVS/locks.json** and **Universe/RVS/identity.key** together. The server creates the key on first startup. Keep it private.
3. If using strict LMP mod control, allow **VesselSecurity.dll** without requiring it to join. Share the distributed ZIP with players who want to install the mod. Never share the server database or an existing local Keys directory.

### Set up the two passwords

1. In the interactive **server terminal**, type `/vs`. Choose **1. Passwords**, then **1** for the private host password. Wait for the hidden prompt. Enter the password twice. Use 16–128 printable ASCII characters with no spaces at either end.
2. Type `/vs password` and choose **2** for the shared admin password. Choose a different password and share only this one. Keep the host and LMP server passwords private. Never put a password on a command line or in chat.
3. Install the included GameData folder in your own KSP directory. Open **LMP → Vessel Security → Admin**, enter the shared password and choose **Log in**. Only a signed-in admin sees **Host** at the bottom of the vessel list. Select it and enter the private host password to open host controls.
4. If you forget a password, repeat its terminal command. No restart or manual file creation is needed. Vessel Security stores salted verifiers in **Universe/RVS/admin.key** and **Universe/RVS/host-password.key**. Upgrading keeps the existing shared password and vessel locks. Old host pairing records and individual appointments no longer authorize access.

### Host screen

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

### Terminal fallback

Type `/vs` in the interactive server terminal and choose by number. Complete one action at a time. Press Esc to cancel. Numbered menus also accept 0 to cancel. At a password prompt, use Esc. LMP can log command lines, so wait for the hidden prompt before typing a password.

| Command | Choices |
| --- | --- |
| `/vs` | 1 Passwords · 2 Admin sessions · 3 Vessels · 4 Help · 5 Welcome message |
| `/vs password` | 1 Private host password · 2 Shared admin password |
| `/vs admins` | 1 List sessions · 2 Sign out one admin · 3 Disable shared login |
| `/vs vessels` | 1 List protected vessels · 2 Transfer a parked vessel · 3 Make a vessel public |
| `/vs welcome` | Show the current setting. Use `/vs welcome on` or `/vs welcome off` to change it. |
| `/vs help` | Show this reference in the terminal. |

Choose a vessel or player from the numbered lists. Check the selection before confirming. Transfer replaces the PIN, clears trust and sends a new PIN privately to the connected recipient. Making a vessel public removes protection even during flight. The seated pilot keeps control.

**Recovery** — Use `/vs password` to replace a forgotten password. Changing the host password ends host sessions. Changing the shared password ends all management sessions. Disabling shared login also removes the shared password. Set a new one with option 2 to restore access. Existing saved passwords survive an upgrade. The numbered menus and hidden prompts require an interactive console.

### In-game administration

Open **LMP → Vessel Security → Admin**, then sign in if prompted. The server checks the session for each request. **Help** shows admin tips. **Log out** ends access. Closing the window leaves the session available until disconnect or 15 minutes of inactivity. Someone with the shared password can sign in again.

Admins can inspect all protected vessels and piloted public craft. **Show PIN** reveals a protected PIN for up to 30 seconds. The owner and current pilot can differ. Public craft have no Vessel Security owner or PIN. Older identity locks gain these details when the owner reconnects with the original name and device. Older credentials may require migration or a reset. Seeing a PIN does not displace a pilot. Admins can manage trusted pilots during flight. Transfer and removal in the admin panel require a parked craft. The password-protected Host screen retains the master removal override. Transfer clears trust, binds the vessel to the recipient and privately sends them a fresh PIN.

Console commands are host-only. There is no master PIN or username exemption. If the server key is missing while identity locks exist, Vessel Security keeps the locks and guest PIN access, but disables automatic ownership and new locks. Restore the matching server key and restart. The host can still clear a lock.

**Uninstalling** — Removing the overlay leaves protection intact. Removing the server plugin and restarting LMP disables protection and private command handling. Tell everyone to stop sending commands first. Craft remain in the universe. Keep the Vessel Security folder for a later reinstall.

## Troubleshooting

| Symptom | What to do |
| --- | --- |
| The panel says Offline | Check the connection and ask the host to run `/vs help`. A client alone cannot protect a vessel. Use Retry after the server is available. |
| No private reply to `!help` | Stop before entering a PIN. The server may lack the plugin, and commands may be public. |
| Crew count, parts or orbit look wrong after separation or EVA | Reconnect to the server before flying or boarding again. Select the correct vessel and check its short ID with `!status`. Simply reentering flight can show an outdated craft. |
| The admin list is empty | Check for active pilots and protected vessels, then refresh the list. |
| Another pilot has control | Wait for the pilot to leave. Use `!status` after LMP updates the vessel. |

## Removing Vessel Security

Removing the mod from a player’s game leaves server protection in place. Use LMP chat to manage your vessels.

Stopping the server and removing its plugin disables PIN enforcement for everyone on the next start. Keep a backup of the complete universe, including **Universe/RVS**, before doing this. If you reinstall later, check the saved locks against the current vessels before reopening the server.

## Backups

Keep a separate backup of the full universe and server key. Vessel Security writes the current lock database atomically, mirrors it to `locks.json.bak` and retains the prior state in `locks.json.previous`. On startup it can restore a missing or malformed primary from the mirror. A damaged primary is kept for inspection. If both current copies are damaged, or if only `locks.json.previous` remains, Vessel Security blocks control. Stop the server and restore a known good backup. If you remove every copy, Vessel Security has no record of existing locks. Check for storage warnings before admitting players. An older snapshot can restore expired PINs or previous owners. Keep all copies private.

## What the lock covers

The server authorizes piloting by connection and vessel GUID. It rejects unauthorized control requests, releases and protected state changes. Temporary driving rights end on departure or disconnect. Locks persist through restarts. Each new record contains a salted PIN verifier, a vessel-specific owner fingerprint and an encrypted PIN for owner display. New records also have a server-keyed filter to reject incorrect PINs quickly. Vessel Security also stores an encrypted owner name and PIN for admin display using the server identity key. Trusted pilot names are stored alongside their vessel-specific fingerprints. Vessel Security does not store raw device IDs in the lock records. LMP may log names and device IDs. Protect server logs and backups.

Use with a trusted group. Four digits give 10,000 choices and retries have no cooldown. This cannot guarantee protection from guessing, impersonation, hostile server operators, other plugins, collisions, weapons or all peer-simulated physics. Check protection after docking, splitting or any change of vessel GUID. An unprotected craft can be claimed by its current pilot.

## License

Copyright © 2026 PogKai · [CC BY-NC-SA 4.0](https://creativecommons.org/licenses/by-nc-sa/4.0/)
