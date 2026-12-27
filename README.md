<div align="center">

[![Support me on Ko-fi](https://img.shields.io/badge/Ko--fi-Support%20my%20mods-ff5e5b?style=for-the-badge&logo=kofi&logoColor=white)](https://ko-fi.com/pogkai)

# Vessel Security

<img src="docs/images/banner.png" alt="Rover with its headlights on beside a lander on the Mun in Kerbal Space Program" width="100%">

<br>

[![Prerelease](https://img.shields.io/badge/prerelease-v1.0.0--rc.1-2b7bb9?style=flat-square)](https://github.com/PogKai/Vessel-Security/releases/tag/v1.0.0-rc.1)
[![LunaMultiplayer](https://img.shields.io/badge/LunaMultiplayer-0.29.2-4c9a4c?style=flat-square)](#install)
[![License](https://img.shields.io/badge/license-CC%20BY--NC--SA%204.0-lightgrey?style=flat-square)](LICENSE.md)

**[Download ZIP](https://github.com/PogKai/Vessel-Security/releases/download/v1.0.0-rc.1/Vessel-Security-1.0.0-rc.1.zip)**
&nbsp;·&nbsp; [Commands](docs/Commands.md)
&nbsp;·&nbsp; [Player guide](docs/Guide.md)
&nbsp;·&nbsp; [Hosting](docs/Hosting.md)
&nbsp;·&nbsp; [Changelog](CHANGELOG.md)

</div>

<br>

## What it does

Park a rover on the Mun, log off and come back tomorrow. Give a friend permission to drive it while you’re away, or keep it to yourself. The rest of the fleet stays public until someone sets a PIN.

| | |
|---|---|
| **Lock one vessel** | Set a four-digit PIN in flight. The vessel locks when you leave. Each new launch starts public. |
| **Resume control** | Return with the same LMP name and device. Owners and trusted pilots can fly without entering a PIN. |
| **Share a ride** | Guests can use the PIN to fly until they leave. Nobody can take over from an active pilot. |
| **Manage parked craft** | Open Permissions at the Space Center to manage pilots, reset a PIN or make a vessel public. |

<br>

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

**Merge folders.** Leave `Players` and `Hosts` behind. If prompted to replace an entire folder, cancel and copy its contents into the matching folder instead. Keep other mods and plugins intact.

### Check the installation

- **Player** — Look for `GameData/VesselSecurity/Plugins/VesselSecurity.dll` under KSP. Keep LMP and compatible Harmony installed. Join a server running Vessel Security and open **LMP → Vessel Security** in flight.
- **Host** — Look for `Plugins/VesselSecurity.Server.dll` under the server folder. Start LMP and check for **Vessel Security ready**. Run `/vs help` in the server terminal.
- **Missing menu or startup message?** Check for an extra folder such as `GameData/GameData` or `Plugins/Plugins`.

For the management menus, run `/vs password` in the server terminal. Choose **1** for the private host password. Run it again and choose **2** for the shared admin password. [Host setup](docs/Hosting.md#set-up-the-two-passwords)

**Release candidate** · Internet testing on separate computers is still pending. Tested with LunaMultiplayer 0.29.2 on Windows. [Upgrading an existing install](docs/Hosting.md#upgrading-to-vessel-security) · [Removing the mod](docs/Hosting.md#removing-vessel-security)

<br>

## Lock your first vessel

While flying a public craft, leave **Vessel number** on **Auto** or choose a free number from **1–999**. Numbers are shared across the server and stay with the vessel through restarts. Debris and craft without a command part are excluded. A dead battery won’t cost you your number. [How numbers work](docs/Guide.md#vessel-numbers)

<img src="docs/images/number.png" alt="Prospector Rover with automatic vessel numbering selected" width="336">

Choose **Set PIN** and enter four digits twice. **Generate random PIN** picks one for you. Leave the craft to lock it. Next time you select it, choose **Resume control**.

Forgot the PIN? Resume as the owner and choose **View current PIN** or **Reset PIN**. From the editor, **Open on next flight** brings up the controls after launch.

<br>

## Let a friend fly

Open **LMP → Vessel Security → Permissions**. Search by name, ID or `#42`. You can change a number here without resetting the PIN or trusted pilots. Two craft can share a name, so check the ID beside the one you want.

<img src="docs/images/permissions.png" alt="Permissions lists vessel numbers, permanent IDs and lock status" width="446">

1. Select the vessel and check its owner and full ID.
2. Ask your friend to join. Find their exact LMP name under **Pilot access** and choose **Allow**. A ✓ marks a trusted pilot. **Copy name** copies the full name, including spaces.
3. Your friend can now select the parked craft and choose **Resume control** without knowing the PIN.

Use **Revoke** to remove access, even while the player is offline. If they already know the PIN, change it too. [Names, devices and trusted pilots](docs/Guide.md#permissions-without-flying)

<br>

## Using LMP chat

**Send `!help` first. Wait for a private [Vessel Security] reply before sending a PIN.** Digits sent alone are public. Choose a PIN unique to this game.

| Example | What it does |
|---|---|
| `!status` | Check which vessel you have selected. |
| `!lock 0472 42` | Set PIN `0472` and request vessel number `42`. Use your own PIN. |
| `!lock` | Generate a PIN for the public craft you’re flying. |
| `!unlock` | Resume as owner or trusted pilot. Guests use `!unlock 0472` with the actual PIN. |
| `!vessels` | Find your rover’s number and ID. |
| `!pilots 1` | List pilots for vessel 1. Check the name under **Allow**. |
| `!number 42 57` | Move your listed vessel from #42 to #57 if available. |
| `!allow 1 2` | Trust pilot 2 on vessel 1. Use the numbers from your lists. |
| `!revoke 1 2` | Remove pilot 2 after checking the latest `!pilots 1` list. |

**The ID identifies the vessel.** You don’t need a player ID. [All commands, syntax and examples](docs/Commands.md)

<br>

## Running a server

Type `/vs` in the **server terminal** and choose **Passwords**. Set a private host password and a separate shared admin password. Only share the admin password with people you trust to see every protected PIN.

<img src="docs/images/fleet.png" alt="Fleet search with separate owner and current pilot fields" width="446">

- **Admin** manages the fleet, trusted pilots and ownership recovery.
- **Admin → Host** controls passwords, sessions and the private welcome message. The greeting points players to `!help` once per connection by default.
- **`/vs help`** prints the [terminal commands](docs/Commands.md#server-terminal). Keep the entire `Universe/RVS` folder with your universe backup.

<img src="docs/images/host.png" alt="Host screen showing the password controls and the enabled Welcome message switch" width="462">

<br>

## Good to know

- Unlock before docking. If both vessels are protected, one owner needs to remove protection first. After separation, check both vessels.
- If crew, parts or orbit look wrong after EVA or a split, reconnect and check `!status` before flying again.
- Use a trusted server. PIN retries have no cooldown. LMP logs and chat history may retain information. A lock controls who can pilot a craft. Collisions and weapons can still damage it.

<br>

## Learn more

| | |
|---|---|
| [Start here](docs/README.md) | The combined player and host guide included in the ZIP |
| [Player guide](docs/Guide.md) | Keypad, permissions, languages, EVA and recovery |
| [Command reference](docs/Commands.md) | Raw syntax, examples and server terminal commands |
| [Host guide](docs/Hosting.md) | First setup, backups and transferring a vessel |
| [Troubleshooting](docs/Guide.md#troubleshooting) | Missing replies, PIN errors and stale vessel details |
| [Feature map](docs/Coverage.md) · [Test results](docs/Validation.md) | What the prerelease covers and what still needs testing |

<br>

## License and credits

Vessel Security is free to use and share under [CC BY-NC-SA 4.0](LICENSE.md). Credit PogKai, link to the license, note any changes and share adaptations under the same terms. Commercial use is excluded.

Built for Kerbal Space Program with LunaMultiplayer and Harmony. These dependencies are distributed separately.

<div align="center">

[Official releases](https://github.com/PogKai/Vessel-Security/releases) · by PogKai

</div>
