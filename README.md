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

Protect a rover, station or ship with a four-digit PIN in LunaMultiplayer. The server enforces the lock for everyone. Owners and trusted pilots can resume control with their LMP name and device. Guests can fly with the PIN until they leave.

**1.0 RC 1** was tested on Windows with two local clients running LMP 0.29.2. Testing across separate computers over the internet is pending. [Results and known issues](docs/Validation.md)

## Install

**Joining through LMP chat?** Skip the download and [start with `!help`](#using-lmp-chat).

For the in-game menu or server plugin, download the ZIP above and extract it. If you host and play, follow both rows.

| Role | Before copying | What to copy |
| --- | --- | --- |
| Player | Close KSP. Keep LMP and compatible Harmony installed. | Open `Players` and drag `GameData` into the KSP folder beside `KSP_x64.exe`. |
| Host | Stop LMP and back up the whole universe, including `Universe/RVS`. | Open `Hosts` and drag `Plugins` beside `Server.exe`. For a remote server, upload only `VesselSecurity.Server.dll` into its `Plugins` folder. |

**Merge folders.** If prompted to replace a whole folder, cancel and copy its contents into the matching folder instead. [Upgrading an older installation?](docs/Hosting.md#upgrading-to-vessel-security)

Start the server and check for **Vessel Security ready**. Join the server and open **LMP → Vessel Security** in flight. [Installation checks](docs/README.md#check-the-installation)

## Lock your first vessel

While flying a public craft, leave **Vessel number** on **Auto** or choose a free number from **1–999**. Numbers are shared across the server and stay with the vessel through restarts. Debris and craft without a command part are excluded. A dead battery won’t cost you your number. [How numbers work](docs/Guide.md#vessel-numbers)

<img src="docs/images/number.png" alt="Prospector Rover with automatic vessel numbering selected" width="336">

Choose **Set PIN** and enter four digits twice. **Generate random PIN** picks one for you. Leave the craft to lock it. Next time you select it, choose **Resume control**.

Forgot the PIN? Resume as the owner and choose **View current PIN** or **Reset PIN**. From the editor, **Open on next flight** brings up the controls after launch.

## Let a friend fly

Open **LMP → Vessel Security → Permissions**. Search by name, ID or `#42`. You can change a number here without resetting the PIN or trusted pilots. Two craft can share a name, so check the ID beside the one you want.

<img src="docs/images/permissions.png" alt="Permissions lists vessel numbers, permanent IDs and lock status" width="446">

1. Select the vessel and check its owner and full ID.
2. Ask your friend to join. Find their exact LMP name under **Pilot access** and choose **Allow**. A ✓ marks a trusted pilot. **Copy name** copies the full name, including spaces.
3. Your friend can now select the parked craft and choose **Resume control** without knowing the PIN.

Use **Revoke** to remove access, even while the player is offline. If they already know the PIN, change it too. [Names, devices and trusted pilots](docs/Guide.md#permissions-without-flying)

## Using LMP chat

Send `!help` and wait for a **private [Vessel Security] reply** before entering a PIN. Digits sent alone appear in public chat. Use a PIN unique to this game.

| Action | Example |
| --- | --- |
| Check the selected vessel | `!status` |
| Protect the craft you’re flying | `!lock` generates a PIN. `!lock 0472 42` requests #42 with an example PIN. |
| Resume control | `!unlock` for owners and trusted pilots. Guests enter `!unlock 0472` with the actual PIN. |
| Share #42 | Send `!vessels`, then `!pilots 42`. If your friend is listed as 2 under **Allow**, send `!allow 42 2`. |
| Revoke access | Refresh `!pilots 42`. If the same player is now 3 under **Trusted pilots**, send `!revoke 42 3`. |
| Change #42 to #57 | Send `!vessels` and confirm #42 is on the page. Send `!number 42 57`. |

Vessel numbers stay assigned across restarts. Pilot numbers refer to the latest list, so check the name before acting. [All commands and examples](docs/Commands.md)

## Running a server

In the **server terminal**, run `/vs password` and choose **1** to set the private host password. Run it again and choose **2** for the shared admin password. Admins can see every protected PIN. [Host setup](docs/Hosting.md#set-up-the-two-passwords)

<img src="docs/images/fleet.png" alt="Fleet search with separate owner and current pilot fields" width="446">

- **Admin** manages the fleet, trusted pilots and ownership recovery.
- **Admin → Host** controls passwords, sessions and the private welcome message. The greeting points players to `!help` once per connection by default.
- **`/vs help`** prints the [terminal commands](docs/Commands.md#server-terminal). Keep the entire `Universe/RVS` folder with your universe backup.

<img src="docs/images/host.png" alt="Host screen showing the password controls and the enabled Welcome message switch" width="462">

## Good to know

- Unlock before docking. If both vessels are protected, one owner needs to remove protection first. After separation, check both vessels.
- If crew, parts or orbit look wrong after EVA or a split, reconnect and check `!status` before flying again.
- Use a trusted server. PIN retries have no cooldown. LMP logs and chat history may retain information. A lock controls who can pilot a craft. Collisions and weapons can still damage it.

## Learn more

| Guide | What you’ll find |
|---|---|
| [Start here](docs/README.md) | The combined player and host guide included in the ZIP |
| [Player guide](docs/Guide.md) | Keypad, permissions, languages, EVA and recovery |
| [Command reference](docs/Commands.md) | Raw syntax, examples and server terminal commands |
| [Host guide](docs/Hosting.md) | First setup, backups and transferring a vessel |
| [Troubleshooting](docs/Guide.md#troubleshooting) | Missing replies, PIN errors and stale vessel details |
| [Feature map](docs/Coverage.md) · [Test results](docs/Validation.md) | What the prerelease covers and what still needs testing |

## License and credits

Vessel Security is free to use and share under [CC BY-NC-SA 4.0](LICENSE.md). Credit PogKai, link to the license, note any changes and share adaptations under the same terms. Commercial use is excluded.

Built for Kerbal Space Program with LunaMultiplayer and Harmony. These dependencies are distributed separately.

<div align="center">

[Official releases](https://github.com/PogKai/Vessel-Security/releases) · by PogKai

</div>
