# Vessel Security

**Kerbal Space Program · LunaMultiplayer 0.29.2 · 1.0.0-rc.1**

Park a rover on the Mun, share it with a friend, and come back to it later. Vessel Security lets the pilot protect an individual vessel with a four-digit PIN. Public vessels keep normal LMP behavior. The server enforces access whether players install the optional panel or use LMP chat.

[Installation and commands](docs/Guide.md) · [Release notes](CHANGELOG.md) · [Test results](docs/Validation.md) · [Feature map](docs/Coverage.md)

## Install

| Who | What to install |
| --- | --- |
| Server host | Stop LMP and back up the universe. Copy `Server/Plugins/VesselSecurity.Server.dll` from the full ZIP into the server’s `Plugins` folder. Start the server and check for `Vessel Security ready`. |
| Player using chat | Join with your existing LMP installation. No additional download is required. |
| Player using the GUI | Close KSP. Merge the client ZIP’s `GameData` folder into KSP alongside your working LMP and Harmony installation. Open **LMP → Vessel Security**. |

Use the packaged ZIPs for installation. GitHub’s source archive contains the C# source. Existing installations should follow the [upgrade instructions](docs/Guide.md#upgrading-to-vessel-security).

## Protect your first vessel

1. Send `!help` in LMP chat. **Wait for a private [Vessel Security] reply before entering a PIN.** Without the server plugin, commands can appear in public chat.
2. While flying, select **Set PIN** or type `!lock` to generate one. Use `!lock 0123` to choose your own four digits. Ordinary numbers sent alone are public.
3. Leave the craft. It stays protected until you make it public. A guest can spectate and enter the PIN once the pilot leaves.
4. Return with the same LMP name and device. Use **Resume control** or `!unlock`. You can also grant a trusted pilot access through **Permissions**.

| Task | LMP chat |
| --- | --- |
| Check the selected vessel | `!status` |
| Fly as a guest | `!unlock 0123` using the actual PIN |
| Find your vessels and manage pilots | `!vessels` |
| See or replace your PIN | `!showpin` or `!resetpin` |
| Remove protection | `!makepublic confirm` |
| Get private command help | `!help unlock` |

![Permissions showing the pilot’s active and parked craft, distinguished by short IDs](docs/images/permissions.png)

## Hosting

Type `/vs` in the server terminal. Choose **Passwords** to set the host and shared admin passwords. Give the admin password only to people you trust with **all protected PINs**. Keep the host password private. Open **Admin → Host** to change settings in game.

Back up the **entire universe**, including `Universe/RVS`. The database and identity key belong together. Removing the optional panel leaves protection in place. Removing the server plugin disables protection for everyone.

![Host controls for passwords and shared access in the LMP menu](docs/images/host.png)

## Multiplayer limits

- No PIN can displace an active pilot. Guest access ends on departure. A separated vessel inherits protection, then changes independently.
- After a split or EVA, check `!status`. If the crew, part count or orbit looks wrong, reconnect before taking control. [Docking and crew behavior](docs/Guide.md#docking-eva-and-separation) explains when to reselect a vessel.
- Use disposable game PINs on trusted servers. LMP supplies the name and device identifier. Four-digit PINs allow immediate retries. Chat history and server logs can retain information.
- The plugin controls piloting and protected vessel changes. It cannot prevent every physics interaction, collision or weapon impact.

## Compatibility and credits

Tested with the LMP 0.29.2 server and two modded KSP installations on Windows. The panel uses the existing LMP interface and Harmony. KSP, LunaMultiplayer and Harmony are separate dependencies and are not bundled here.

Server code is in [src/Server](src/Server), the optional panel in [src/Client](src/Client), and shared PIN and language definitions in [src/Shared](src/Shared).
