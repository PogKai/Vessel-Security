# Vessel Security commands

[Installation](README.md#install) · [Flying](#fly-or-protect-the-selected-vessel) · [Trusted pilots](#manage-trusted-pilots) · [Owner controls](#owner-controls) · [Server terminal](#server-terminal)

**Players** use `!` in LMP chat. **Server operators** type [`/vs` commands](#server-terminal) in the server terminal. Admins and hosts sign in through the in-game menus. Never send a management password in chat.

## Before you send a PIN

Send `!help`. Wait for a private **[Vessel Security]** reply listing `!lock` and `!unlock`. If it never arrives, stop and ask the host. **Digits sent alone are public.** Use a PIN unique to the game. Private replies can remain in chat history.

Type one command per message. Replace capitalized fields with your own values. Square brackets mark optional fields. Omit the brackets. Examples below use a fictional rover and pilot.

| Field | Meaning | Example |
| --- | --- | --- |
| `PIN` | Exactly four digits, including leading zeros | `0472` |
| `ID` | Vessel ID from `!vessels`. Use the entire ID shown | `F64170E9` |
| `NUMBER` | Free server-wide number from 1 to 999, without a # or leading zeros | `42` |
| `SHIP` | Vessel number from your `!vessels` list | `1` |
| `PILOT` | Player number on the latest `!pilots SHIP` page | `2` |
| `PLAYER` | Exact LMP name, including capitals and spaces. No quotes | `Sam Kerman` |
| `PAGE` | Page number, starting at 1 | `2` |
| `confirm` | Type this word literally to approve the action | `confirm` |

## LMP chat

### Help and language

```text
!help [COMMAND]
!language [CODE]
```

- `!help unlock` shows who can unlock a vessel. `!resetpin help` shows instructions without changing the PIN. You can also append `?` or `--help`.
- `!language` lists languages. `!language fr` selects French for your private replies. `!language auto` restores automatic selection.
- The server treats any message starting with `!` as a command. Typos get a private correction. Normal sentences can contain exclamation marks.

Available language codes are `en`, `es`, `fr`, `de`, `it`, `nl`, `da`, `sv`, `fi`, `pl`, `cs`, `ru`, `ja` and `zh`.

### Fly or protect the selected vessel

```text
!status
!lock [PIN [NUMBER]]
!unlock [PIN]
```

| Example | Who can use it | Result |
| --- | --- | --- |
| `!status` | Anyone | Check which vessel LMP selected before you act. |
| `!lock` | Pilot of a public vessel | Generate a PIN and return it privately. |
| `!lock 0472` | Pilot of a public vessel | Choose the PIN and let the server assign a number. |
| `!lock 0472 42` | Pilot of a public vessel | Choose PIN `0472` and vessel number `42`. A conflict leaves the craft public. |
| `!unlock` | Owner or trusted pilot | Resume the selected parked craft using the same LMP name and device. |
| `!unlock 0472` | Guest with the PIN | Take control until departure. Select the craft as a spectator first. |

No command displaces a seated pilot. If the vessel just changed hands, wait for LMP to sync and run `!status` again.

### Manage trusted pilots

```text
!vessels [PAGE]
!number SHIP NEW
!pilots SHIP [PAGE]
!allow SHIP PILOT
!revoke SHIP PILOT
```

Vessel numbers are saved across restarts. Pilot numbers are personal and last for your connection. Omit the # shown before a vessel number. Only the owner can manage pilots through chat. Use your own numbers from the server replies.

1. Send `!vessels`. Find your rover by name and ID. Suppose it is **1**.
2. Send `!pilots 1`. Find your friend under **Allow**. Suppose Sam Kerman is **2**.
3. Send `!allow 1 2` while Sam is online. Sam selects the parked rover and sends `!unlock`.
4. Send `!pilots 1` again. Check that **2. Sam Kerman** appears under **Trusted pilots**.
5. To remove access, send `!revoke 1 2`. Sam can be offline. If Sam is driving, access ends on departure.

**Change a number** — Send `!vessels` and find your craft. If its number is 42, send `!number 42 57` to change it to 57. Use a free number from 1 to 999. The current number must appear on your most recent vessel page. If you prefer, use the full LMP ID instead of the current number. Your PIN and trusted pilots stay the same.

**More results** — `!vessels 2` lists the next five craft. `!pilots 1 2` opens page two of vessel 1’s pilots. Only the latest pilot page is active. Refresh the pilot list after changes. After reconnecting, start again with `!vessels`.

**Using exact names** — `!vessels ID [PAGE]`, `!allow ID PLAYER` and `!revoke ID PLAYER` still work. For example, `!allow F64170E9 Sam Kerman` uses the vessel ID and full name. Use this form for numeric usernames too. In **Permissions**, **Copy name** copies the entire name.

If Sam knows the PIN, change it too. Resetting a PIN keeps the trusted list. [Device changes and duplicate names](README.md#trusted-pilots)

### Owner controls

**While flying your own protected craft**

```text
!showpin
!resetpin [PIN]
!makepublic
!makepublic confirm
```

- `!showpin` displays your PIN privately. Use the in-game keypad if you want to keep it out of chat history.
- `!resetpin` generates a replacement. `!resetpin 0915` sets a specific replacement. The old PIN stops working.
- `!makepublic` shows the warning. `!makepublic confirm` removes the lock, ownership and trusted list.

**While the craft is parked**

```text
!resetpin ID confirm
!makepublic ID confirm
```

Check `!vessels ID` first. For example, `!resetpin F64170E9 confirm` generates a replacement for that rover. `!makepublic F64170E9 confirm` removes its protection.

### Older command names

`!security`, `!park`, `!pin` and `!unpark` still work as `!status`, `!lock`, `!unlock` and `!makepublic`. `!pilots ID [PAGE]` lists pilots. `!lang` selects a language. `!rvs` and `!pinhelp` open help.

`!changepin PIN` chooses a replacement. `!drive ID PIN` checks the ID against the selected craft. `!resume` and `!owner` resume control. For an older lock with a 24-character owner key, use `!resume KEY` once to migrate it.

## Server terminal

[First-time password setup](README.md#admin-and-host-access) · [Backups and recovery](README.md#recovery-and-backups)

Only someone with access to the **LMP server console** can use these commands. Type `/vs` for the numbered menu. Press Esc to cancel or enter `0` at a numbered choice.

```text
/vs
/vs help
/vs password
/vs admins
/vs vessels
/vs welcome
/vs welcome on
/vs welcome off
```

| Command | What to do next |
| --- | --- |
| `/vs` | Choose 1 Passwords, 2 Admin sessions, 3 Vessels, 4 Help or 5 Welcome message. |
| `/vs help` | Print the command reference without opening the menu. |
| `/vs password` | Choose 1 for the private host password or 2 for the shared admin password. Wait for the hidden prompt. |
| `/vs admins` | Choose 1 to list sessions, 2 to sign out an admin or 3 to disable shared login. |
| `/vs vessels` | Choose 1 to list protected craft, 2 to transfer a parked craft or 3 to make a craft public. Verify its ID before confirming. |
| `/vs welcome` | Show the current setting. `/vs welcome off` stops greetings. `/vs welcome on` restores them. |

**Example** — To rotate the shared admin password, type `/vs password`, choose `2` and enter the new password twice at the hidden prompts. Everyone signs out of management. Share only the new admin password with your admins.

[Host setup and recovery](README.md#hosts) · [Player guide](README.md#players)
