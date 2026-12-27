# Retooled Vessel Security 0.12.2 • LunaMultiplayer 0.29.2

A vessel is public until its pilot chooses a PIN in flight. Each launch has a separate lock. The host installs one server plugin. Players can use standard LMP chat or install the optional panel. Neither route requires a server console.

## Quick start for players

1. Open LMP chat and send `!pinhelp`. **Wait for a private [RVS] reply listing `!lock` and `!unlock` before sending any secrets.** Older servers may broadcast unrecognized commands. If there is no answer, stop and check with the host. Treat ordinary chat as public.
2. While driving a public vessel, send `!lock` for a random PIN or `!lock 0123` to choose one. RVS remembers your exact LMP name and device together. Share only the four-digit PIN privately with guests.
3. Leave the vessel. The server holds it until an authorized pilot returns. To borrow it, spectate the vessel and wait for its private prompt. Type `!unlock 0123` with the actual four digits, including any leading zero. The guest can fly until they leave.
4. Return with the same LMP name and device. Select your parked vessel and send `!resume` or click **Resume control**. No player key is needed for new locks. Use `!status` to check your role.

## Languages

The overlay follows the language in LMP settings. If LMP has no supported selection, it tries KSP’s language and then English. Open the panel in flight to send your language preference to the server. The server uses English for standard LMP clients until they choose a language.

In LMP chat, type `!language` to see the choices. Use `!language fr` for French, for example. `!lang` is a shortcut. Your choice affects only your private RVS replies on this connection. It overrides the panel’s language for chat until you send `!language auto` or reconnect. Commands and error codes stay the same for everyone.

| Code | Language | Code | Language |
| --- | --- | --- | --- |
| en | English | es | Español |
| fr | Français | de | Deutsch |
| it | Italiano | nl | Nederlands |
| da | Dansk | sv | Svenska |
| fi | Suomi | pl | Polski |
| cs | Čeština | ru | Русский |
| ja | 日本語 | zh | 简体中文 |

Each DLL contains its own translations. This package includes server and overlay 0.12.2. Chat-only players need no extra download. Console output, host commands and this guide are in English. If you see missing glyphs, check whether the selected KSP font supports your script.

## Private command help

- Send `!help` or `!pinhelp` for the command list. Use `!pinhelp unlock` or `!pinhelp !unlock` for a specific command.
- Append `help`, `?` or `--help` to any player command. For example, `!resetpin help` explains the syntax and leaves your PIN unchanged. You can request help before entering flight.
- When RVS recognizes a malformed command it sends only you a correction, without repeating the values you entered. For example, sending `!unlock` with no PIN returns `E02 - Missing argument. • Usage !unlock PIN • Enter the four-digit PIN` in English. Replace PIN with four digits.
- Every message whose first non-whitespace character is `!` is a command. An unknown command, even a lone `!`, gets only the private reply `[RVS] Unknown command. Please try again.` in your selected language. RVS never guesses what you meant. An exclamation point later in a sentence is ordinary punctuation.
- Hosts should upgrade the server first. The current overlay also supports automatic ownership. RVS consumes all leading `!` messages it receives, including commands another chat plugin might use. Check compatibility with other chat plugins.

## LMP chat reference

Commands are case-insensitive. Replace PIN with the four digits. Brackets indicate optional arguments. Send one command per message. Never send a PIN or key by itself.

| Command | When to use it |
| --- | --- |
| `!language` or `!language es` | Show language codes or choose Spanish for your session. |
| `!pinhelp` | Get the command summary privately. |
| `!status` | Identify the current vessel, protection and available actions. After switching vessels wait for this reply before using a PIN. |
| `!lock` or `!lock 0123` | While driving a public vessel, generate a PIN or set your own. The lock engages on exit. |
| `!unlock 0123` | Take control of the parked vessel you are spectating. No vessel ID needed. A seated pilot keeps priority. |
| `!drive 1234abcd 0123` | Compatibility form. The ID must uniquely match the protected vessel in view. Use its full GUID without hyphens if needed. |
| `!resume` | Resume as owner with the same LMP name and device. Another pilot keeps control until they leave. |
| `!showpin` | While driving as verified owner, request the current PIN privately. This stays in your LMP chat history. |
| `!changepin 0123` | Choose a new four-digit PIN while driving as owner. The previous PIN expires. |
| `!resetpin` | Generate a new random PIN while driving as owner. Your ownership stays the same. |
| `!makepublic` then `!makepublic confirm` | Review the warning and confirm while driving as owner. This deletes protection and ends ownership. Anyone can fly after you leave. |

Only use disposable game PINs and trusted servers. Chat commands travel via LMP. On this server RVS consumes all messages starting with `!` before normal LMP broadcast and replies only to the sender. **Numbers in ordinary chat are public**, including a four-digit message on its own. Always use the command prefix or enter digits directly into the focused keypad. RVS also filters likely pasted commands and slash-prefixed PIN command mistakes. Ordinary text, other plugins, client logs or a missing server plugin can expose secrets. LMP messages are not end-to-end encrypted. Use the overlay to avoid putting secrets in chat.

**Upgrading from 0.7 or 0.8** — Replace the server DLL and keep saved credentials. Older overlays can still connect. Replace the client DLL too if you want the translated panel. Old chat commands `!rvs`, `!security`, `!park`, `!pin`, `!owner`, `!resetpin PIN` and `!unpark confirm` remain available. The console still accepts `/rvs clear GUID`.

## Permissions without flying

Open **LMP → Vessel Security → Permissions** to select a protected vessel you own. Use **?** for player help. Select an online player to allow them to fly on their current LMP name and device. They can use `!resume` or the panel without knowing the PIN. They cannot read or change the PIN or delegate access. Revoking access takes effect on departure for a seated pilot. A person who knows the PIN can still unlock with it, so change the PIN as well if needed.

| Chat command | Purpose |
| --- | --- |
| `!vessels [PAGE]` | List your vessels and short IDs, five per page starting at 1. |
| `!pilots ID [PAGE]` | List trusted pilots and eligible online players for one vessel. |
| `!allow ID Player Name` | Trust one connected player using their exact name, including spaces. |
| `!revoke ID Player Name` | Remove trust even while the player is offline. |
| `!resetpin ID confirm` | Generate a private replacement for a parked vessel. Trusted pilots keep access. |
| `!makepublic ID confirm` | Remove protection and trusted pilots from a parked vessel. |

Start with `!pilots`, `!allow` or `!revoke` for a private list of your craft. Add just the ID for a preview of eligible and trusted players. Include the exact name to change access. Use the next-page command in the reply for longer lists. The server supplies a longer ID when the first eight characters collide. A separated vessel inherits the owner and PIN. Assign trusted pilots separately.

## Optional overlay

With KSP closed, copy **Optional-Client/GameData** from the full package or **GameData** from the client-only zip into the KSP directory beside KSP_x64.exe. Merge GameData. Keep any old Keys folder private until older locks have been migrated. LMP and its compatible Harmony dependency must already work. No modpack rebuild is required.

Tap **LMP → Vessel Security** in flight to open or close the panel immediately. At the Space Center or in the editor, the same button shows or hides the instructions and **Open on next flight**. Folding the instructions keeps that choice. The checkbox clears after it opens the panel on the next flight. PINs belong to a live vessel, never to the saved design.

- While driving a public vessel, choose **Set PIN**, enter it twice and save, or choose **Generate random PIN**. Ownership follows the same rules as chat. The overlay creates no new key files.
- Guests use **Unlock** or **Spectate**. Owners use **Resume control**, **View current PIN**, **Change PIN**, **Reset PIN** or **Remove protection**. Displayed PINs are masked, can be shown for up to 60 seconds and clear on close or vessel switch.
- Switch between chat and the overlay at any time. Installing or removing the overlay does not change ownership.
- **Offline** means the client cannot confirm access. Check the connection and server plugin. A client by itself cannot protect vessels.

## Ownership and recovery

RVS uses the LMP name exactly, including capitalization, and the device identifier reported by LMP. Different names on the same machine have separate rights. Two people sharing both the name and device look like one owner. LMP supplies these values from the client. Use this mode with a trusted group. The pair does not prove account ownership.

| Situation | What to do |
| --- | --- |
| Forgot the PIN | Resume as owner. Use `!showpin` to view it or `!resetpin` to replace it. |
| New PC, changed name or changed device ID | Use the original pair or ask the host for recovery while the vessel is parked. A PIN alone grants guest access. |
| LMP identity unavailable | Check the server log and device support. No lock can be created with a blank or unsupported identifier. |
| Older chat lock | Use `!resume KEY` once with the original 24-character key to bind that lock to your current name and device. |
| Older GUI lock | Keep the original local key and choose **Resume control** with the updated overlay. Once migrated, RVS ignores the old key. |
| Missing legacy key or shared lock | Ask the host to verify you and recover the parked record. Older locks without display data require a new PIN before display. Reset six-digit locks to four digits. |
| Vessel busy or no vessel confirmed | Wait for the pilot to leave and LMP to sync. Select the parked vessel, wait for the private hint or repeat `!status`. The chat shortcut requires a live spectator lock and matching LMP status. |
| E01 / E02 / E03 / E04 | Wrong PIN / use four digits / choose a different PIN / likely secret withheld. Retry immediately. E04 never performs the intended command. |

## Docking, EVA and separation

When LMP reports an attempted docking or boarding of a protected vessel, RVS checks the current pilot. An unauthorized pilot receives a private message and a control correction. LMP switches the player to spectating when that vessel is active. If another pilot is seated, wait for them to leave. Otherwise, select the parked vessel and use `!unlock PIN` or the keypad. The owner can use `!resume`. Repeated contact with the same vessel is grouped to limit duplicate prompts.

RVS rejects unauthorized changes to the protected craft. A local animation may occur before LMP receives the correction. For a parked craft, the server can hold a matching boarding update of up to 2 MiB for 30 seconds. It applies that update only if the same connection gains control of the same protected vessel in time. A rejected docking is never replayed. Unlock before docking if possible. If KSP loses the active selection during coupling, the overlay can return focus to the loaded, guarded survivor for up to four seconds. Chat-only players may need to reselect it. Check `!status` before entering your PIN.

While the PIN prompt is open, a Kerbal who boarded from a tracked EVA remains outside in the server’s vessel list. LMP may already show the Kerbal aboard on the boarding player's screen. After authorization, the server checks for the Kerbal in the destination’s crew list before retiring the tracked EVA. Disk saves follow LMP’s regular backup interval. If you cancel, disconnect or wait longer than 30 seconds, reload the scene and check the Kerbal's location before boarding again. A late unlock grants control without applying the expired boarding update.

The overlay checks the spectator crew count after LMP reloads the active ship and refreshes the list if it disagrees with the occupied seats. If you still see a stale count, return to the Space Center and reload before moving crew.

- A split or undock reported by the authorized pilot gives the new vessel the original owner and PIN. Future changes apply independently. A temporary guest grant stays with the piloted ID.
- When the protected vessel is absorbed into a public one, RVS guards the surviving ID where it can confirm the pilot. A rejected merge keeps the original record. Check both craft before removing protection.
- RVS declines merges between two protected vessels. When the protected target is still selected in spectator mode, RVS sends the saved vessel back to the affected player to correct a local join. Arrange for one owner to remove protection before docking them. A guest cannot authorize recovery, deletion or removal of protection.
- RVS retires locks after a confirmed removal and a grace period. It also checks for vessels seen by the server that subsequently disappear from memory and disk. A lock missing from the universe at startup is kept for host review. Use `/rvs list` and the full GUID to clear a verified orphan.

## Host setup and in-game controls

1. Stop the LMP server and back up its universe. Extract the package to a temporary directory. Copy **Server/Plugins/RVS.dll** to **Plugins/RVS.dll** beside the server's other plugins. Keep only one copy. Do not put the client in the server Plugins folder.
2. Start the server and check for **RVS ready** and no storage or identity errors before admitting players. Stop it for backups. Preserve the whole universe, including **Universe/RVS/locks.json** and **Universe/RVS/identity.key** together. The server creates the key on first startup. Keep it private.
3. Allow RetooledSecurity.dll as optional if using strict LMP mod control. Players can stay on standard LMP. Share the client-only zip with anyone who wants the overlay. Never share the server database or an existing local Keys directory.

### Pair the host once

1. Install the optional panel on the host computer. Use matching 0.12.2 server and client files for the Host screen.
2. On startup, an unpaired server prints **RVS private single-use host code** in the terminal. Keep this code and any terminal recordings private. The person redeeming it gets full RVS host access.
3. Connect to that server. Open **LMP → Vessel Security → Host** and enter the code. The server remembers your exact LMP name and device in **Universe/RVS/host.key** alongside **identity.key**. You can close and reopen Host at any time. The paired identity remains authorized across restarts.
4. For a new name or device, run `/rvs pair` in the server terminal. Enter the replacement code from the new identity. The previous identity keeps its host rights until the replacement code is redeemed. Only one identity can hold this role. Pairing codes are single-use and expire on server restart or replacement.

### Host screen

| Control | Effect |
| --- | --- |
| **Grant admin** | Give the selected connected player vessel management and access to protected PINs. |
| **Admin + help** | Grant the same rights plus a read-only terminal command reference. This does not pair another host. |
| **Revoke** | End the selected admin session. Rotate the shared password too if the player knows it. |
| **Admin password** | Enter a new 16–128 character printable ASCII password twice. Avoid leading or trailing spaces. Saving signs out delegated admins. The host stays paired. |
| **Disable** | End delegated sessions and remove shared login. You can still grant individual sessions. |
| **Import** | Appears only when an existing admin.txt is waiting to be imported. |
| **Vessels** | Inspect owners, pilots, protection and PINs. Assign trusted pilots or transfer a parked lock. The host can also make an occupied vessel public without taking control from its pilot. |
| **Help** | Read role guidance and open the terminal reference. |

Use **Refresh** to update the roster. Active admins appear first. RVS host rights are independent of LMP server moderation. Never use the LMP server password as the shared vessel password.

### Terminal fallback

If the GUI is unavailable, run `/rvs menu` and select a numbered action. Omit the player name on grant, host or revoke, or omit the target on recover or makepublic, to start a picker. Check the selection before confirming. Escape cancels. Direct commands with complete arguments apply immediately. Use full GUIDs for direct overrides. Redirected consoles use the direct commands.

| Host console command | Purpose |
| --- | --- |
| `/rvs pair` | Issue a replacement single-use host pairing code. |
| `/rvs menu` | Open the numbered terminal menu. |
| `/rvs help` | Show host command syntax in the server console. |
| `/rvs admin grant Player Name` | Give a connected player a vessel admin session. No shared password required. |
| `/rvs admin host Player Name` | Grant the same session plus a read-only **Server console** button in Admin → Help. This does not run commands. |
| `/rvs admin list` | List signed-in admins. |
| `/rvs admin revoke Player Name` | End one active session. Change the shared password too if that player knows it. |
| `/rvs admin password` | Set or change the password at a hidden prompt. Saving ends all existing admin sessions. |
| `/rvs admin reload` | Optional file import for non-interactive hosts. |
| `/rvs admin disable` | End all sessions and remove the saved password verifier. Remove any pending admin.txt before restarting. The host can still appoint individual admins. |
| `/rvs list` | List full vessel GUIDs, credential type, older locks and current controller. Match the short ID first, then verify the full GUID. |
| `/rvs recover GUID PlayerName` | Transfer a parked lock to one connected player. Verify their identity independently, then use the full vessel GUID and exact player name. This replaces the PIN, sends it privately to the recipient, and binds ownership to their current name and device. |
| `/rvs makepublic GUID` | Master override. Completely remove the lock by full GUID. A waiting spectator can immediately take control of the now-public craft. An active pilot keeps normal LMP control. Use recovery when you need to retain protection. |

### Choosing admins

Use **grant** for occasional help. Check the exact connected name first. Reserve **host** for people who already have terminal access. Type `/rvs help` or `/rvs admin help` directly in the server terminal for syntax and setup. The terminal reference is in English. RVS roles apply only to vessel management. They do not give LMP server permissions.

### Set or change the shared password from the terminal

Shared login starts disabled. Existing passwords continue to work after an upgrade.

1. In the interactive server terminal, run **`/rvs admin password`** by itself. LMP logs command lines and can broadcast ordinary terminal text. Never put a password on the command line or in chat.
2. Wait for **New admin password**. Enter 16–128 printable ASCII characters without leading or trailing spaces and press Enter. There is no typing echo. Backspace corrects a mistake.
3. Wait for **Confirm admin password** and enter it again. Esc at either prompt cancels. A mismatch or invalid entry keeps the current password and sessions intact.
4. Wait for **RVS admin password saved**. The change applies immediately and signs out all vessel admins. Share the password privately. RVS stores the verifier in **Universe/RVS/admin.key**. No restart or manual file creation is required.

For a server with redirected input or output, use the optional file import. Place one password in **Universe/RVS/admin.txt** and run `/rvs admin reload` or start the server. Verify that the file was consumed. Move any pending import aside before using the interactive prompt.

Open **LMP → Vessel Security → Admin** with the optional panel, then sign in if prompted. The server checks the session for each request. **Help** shows admin tips. **Log out** ends access. Closing the window leaves the session available until disconnect or 15 minutes of inactivity. An appointment ends with that session. Someone with the shared password can sign in again.

Admins can inspect all protected vessels and piloted public craft. **Show PIN** reveals a protected PIN for up to 30 seconds. The owner and current pilot can differ. Public craft have no RVS owner or PIN. Older identity locks gain these details when the owner reconnects with the original name and device. Older credentials may require migration or a reset. Seeing a PIN does not displace a pilot. Admins can manage trusted pilots during flight. Transfer and removal in the delegated admin panel require a parked craft. The paired Host screen retains the master removal override. Transfer clears trust, binds the vessel to the recipient and privately sends them a fresh PIN.

Console commands are host-only. There is no master PIN or username exemption. If the server key is missing while identity locks exist, RVS keeps the locks and guest PIN access, but disables automatic ownership and new locks. Restore the matching server key and restart. The host can still clear a lock.

**Uninstalling** — Removing the overlay leaves protection intact. Removing the server plugin and restarting LMP disables protection and private command handling. Tell everyone to stop sending commands first. Craft remain in the universe. Keep the RVS folder for a later reinstall.

## Backups

Keep a separate backup of the full universe and server key. RVS writes the current lock database atomically, mirrors it to `locks.json.bak` and retains the prior state in `locks.json.previous`. On startup it can restore a missing or malformed primary from the mirror. A damaged primary is kept for inspection. If both current copies are damaged, or if only `locks.json.previous` remains, RVS blocks control. Stop the server and restore a known good backup. If you remove every copy, RVS has no record of existing locks. Check for storage warnings before admitting players. An older snapshot can restore expired PINs or previous owners. Keep all copies private.

## What the lock covers

The server authorizes piloting by connection and vessel GUID. It rejects unauthorized control requests, releases and protected state changes. Temporary driving rights end on departure or disconnect. Locks persist through restarts. Each new record contains a salted PIN verifier, a vessel-specific owner fingerprint and an encrypted PIN for owner display. New records also have a server-keyed filter to reject incorrect PINs quickly. RVS also stores an encrypted owner name and PIN for admin display using the server identity key. Trusted pilot names are stored alongside their vessel-specific fingerprints. RVS does not store raw device IDs in the lock records. LMP may log names and device IDs. Protect server logs and backups.

Use with a trusted group. Four digits give 10,000 choices and retries have no cooldown. This cannot guarantee protection from guessing, impersonation, hostile server operators, other plugins, collisions, weapons or all peer-simulated physics. Check protection after docking, splitting or any change of vessel GUID. An unprotected craft can be claimed by its current pilot.
