# Playing Vessel Security

[Getting started](README.md) · [Commands and examples](Commands.md) · [Hosting](Hosting.md) · [Troubleshooting](#troubleshooting)

## Before you join

For the in-game menu, follow the [install steps](README.md#install) on your gaming PC. If the host runs Vessel Security, you can also [join with LMP chat alone](#chat-access-without-the-mod).

## Protect your first vessel

1. Take control of a public vessel. Each launch starts public, even if you used the same design before.
2. In flight, open **LMP → Vessel Security → Set PIN**. Enter four digits twice, or choose **Generate random PIN**. Keep the PIN somewhere private.
3. Leave the vessel. It locks when you leave. Anyone can spectate, but nobody can replace an active pilot.
4. Return with the same LMP name and device, select your vessel and choose **Resume control**.

In the editor or at the Space Center, choose **Open on next flight** to bring up the keypad after launch. The PIN belongs to the individual vessel.

## Vessel numbers

Public vessels have no number. When setting a PIN in flight, leave **Vessel number** on **Auto** or click it, enter a free number from **1–999** and confirm. To return to Auto before saving, clear the number and select **Auto**. In LMP chat, send `!lock 0472 42` with your own PIN and desired number. If the number is taken, the craft stays public until you retry successfully.

- A number like **#42** is unique across the server. It stays with the vessel through PIN changes, ownership transfers, reconnects and restarts. Numbering is independent of the order of the list.
- LMP still tracks each vessel by its permanent ID. The short number grants no access. Check the ID when names match.
- Recovery or destruction frees the number once the server confirms removal. Making a craft public frees its number immediately. Other vessels keep theirs. A new launch starts public, even with the same craft file.
- If all 999 numbers are taken, automatic PIN protection still works. Use the vessel ID and exact player name until the server assigns a free number.
- Debris and vessels without a command pod, probe core or command seat get no number. Losing electricity, crew or signal alone leaves the number intact. If a protected craft loses its last command part, its PIN stays in place and the number is released. Use the LMP ID to manage it. The server recognizes `ModuleCommand`, `KerbalSeat` and `ModuleKerbalSeat` in LMP’s saved part data. Hosts can [register other command modules](Hosting.md#custom-command-modules).
- Pilot numbers are personal chat shortcuts. Refresh `!pilots 42` before granting or revoking access and check the name.

### Change a number or find a vessel

Open **LMP → Vessel Security → Permissions**. Enter a name, part of the permanent ID or an exact number such as `#42`, then select **Search**. Click **All** to cycle through flight states. **×** clears both filters. If a stock name is translated in KSP but stored as a localization key on the server, search by number or ID.

Select your craft, type a free number into **Vessel number** and press **Change**. The PIN, owner, trusted pilots and current driver stay the same. In LMP chat, send `!vessels` followed by `!number 42 57` to move vessel 42 to number 57.

## Chat access without the mod

By default, you receive one private welcome per connection. The host can disable it. Send `!help` in LMP chat and **wait for a private [Vessel Security] reply** before sending a PIN. If you see no reply, ask the host. Ordinary chat, including a four-digit message on its own, is public.

Use `!status` to check your current vessel. While flying a public craft, `!lock` generates a random PIN. Select a parked vessel and send `!unlock` as its owner or a trusted pilot. A guest with the PIN uses `!unlock 0472`, substituting the actual PIN.

[All chat commands with examples](Commands.md#lmp-chat)

## Permissions without flying

**Give a friend access to one vessel without giving them the PIN.** You can do this while the rover is parked on the Mun and you’re at the Space Center.

1. Ask your friend to join the server using the name and device they’ll fly with.
2. Open **LMP → Vessel Security → Permissions**. Pick the vessel by name and the ID beside it. The detail screen shows its full ID, owner and current pilot.
3. Under **Pilot access**, find your friend’s exact LMP name. Choose **Allow**. Use **Copy name** for the full name, even when the row is shortened. A **✓** beside the name confirms access. Use **Refresh** or the arrows to see more pilots.
4. Your friend selects the parked craft and chooses **Resume control** or sends `!unlock`. They can fly it. They cannot read the PIN, change it or invite other pilots through this permission.
5. To remove access, select **Revoke** and confirm. This also works when your friend is offline. A seated pilot keeps control until departure.

**Using chat instead?** Send `!vessels` and find your vessel number. If it’s 1, send `!pilots 1`. If your friend is 2 under **Allow**, send `!allow 1 2`. Check `!pilots 1` again for the name under **Trusted pilots**. [Full example including revocation](Commands.md#manage-trusted-pilots)

### Finding the right pilot

| Situation | What to do |
| --- | --- |
| You need a player ID | Use the pilot number from the latest list. The server matches the player’s name and device automatically. |
| Two craft have the same name | Compare the IDs with `!status` while you have the right one selected. Find that ID in `!vessels` and use the number beside it. |
| A name is missing | Check that the player is online. Refresh, check the next page and look for an existing ✓. The server skips ambiguous online names and players without usable identity data. |
| Two names look alike | Verify capitalization and spaces with the pilot before granting access. If uncertain, wait until they can join with a distinct name. |
| A trusted pilot changed name or device | Revoke the old entry, then allow the pilot again while they’re connected on the new device. |
| A former pilot knows the PIN | Revoke their access **and** change the PIN. Changing a PIN alone keeps the trusted list. |

## Ownership and recovery

The server recognizes owners by the exact LMP name and device ID. Anyone using both looks like the same owner. A guest PIN grants control until departure. It does not transfer ownership.

| Goal | In game | LMP chat |
| --- | --- | --- |
| Recall a forgotten PIN | Resume control and choose **View current PIN** | `!showpin` while flying |
| Choose another PIN | **Change PIN** | `!resetpin 0915` while flying |
| Generate a replacement | **Reset PIN** | `!resetpin` while flying or `!resetpin ID confirm` when parked |
| Remove the lock and trusted list | **Remove protection** in flight or **Make public** in Permissions | `!makepublic confirm` in flight or `!makepublic ID confirm` when parked |
| Recover ownership after a name or PC change | Ask the host to transfer the parked craft while you’re online | [Host recovery steps](Hosting.md#recover-a-vessel) |

PINs shown in the panel hide after 60 seconds or when you close it or switch vessels. Private chat replies may remain in history. A server admin can view protected PINs. Use a unique game PIN on a server you trust.

## Docking, EVA and separation

- **Before docking**, unlock the target. If both vessels have locks, arrange for one owner to remove protection first. LMP rejects the protected merge. Retry docking after you have access.
- **If you board without access**, you may briefly see the Kerbal aboard before LMP corrects the scene. Follow the private prompt. Wait for any active pilot to leave, then select the parked craft and unlock it.
- **If boarding stalls**, the server can hold a matching boarding update of up to 2 MiB for 30 seconds. After a timeout, cancellation or disconnect, reload and locate the Kerbal before trying again. Unlocking later won’t replay a rejected docking.
- **After a split**, the new vessel inherits the owner and PIN. Manage the two locks separately. Add trusted pilots to the new vessel as needed.

**If the crew, part count or orbit looks wrong**, reconnect to the server and verify the ID with `!status` before flying or boarding again. Simply returning to flight can reload the wrong state.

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

## Troubleshooting

| Symptom | What to do |
| --- | --- |
| Offline or no private reply | Stop before sending a PIN. Ask the host to check the server plugin and run `/vs help`. |
| Another pilot has control | Wait for departure, then check `!status`. |
| No vessel confirmed | Select the craft, wait for LMP to sync and retry `!status`. |
| E01 or E02 | Check the PIN or missing field. Use exactly four digits. Send `!help unlock` for syntax. |
| E03 or E04 | E03 asks for a different PIN. E04 means the server withheld a possible secret and took no action. |
| Old lock or missing owner key | Keep your old Keys folder. Use **Resume control** for a legacy GUI lock or `!resume KEY` with the original chat key. If unavailable, contact the host. |

[Command reference](Commands.md) · [Server guide](Hosting.md)
