# Vessel Security

**Kerbal Space Program · LunaMultiplayer 0.29.2 · 0.5.0 prerelease**

Park a rover on the Mun, share it with a friend, and come back to it later. Vessel Security lets the pilot protect an individual vessel with a four-digit PIN. Public vessels keep normal LMP behavior. The mod includes the in-game GUI. Players who join without Vessel Security use LMP chat for vessel access. The server enforces the same locks for everyone.

[Installation and commands](docs/Guide.md) · [Release notes](CHANGELOG.md) · [Test results](docs/Validation.md) · [Feature map](docs/Coverage.md)

## Install

| Who | What to install |
| --- | --- |
| Player | Close KSP and merge the ZIP’s `GameData` folder into your KSP directory. With LMP and Harmony installed, the GUI appears under **LMP → Vessel Security**. |
| Server host | Stop LMP and back up the universe. Copy `Server/Plugins/VesselSecurity.Server.dll` into the server’s `Plugins` folder. Restart and check for `Vessel Security ready`. Hosts who also play follow both steps. |
| Player without Vessel Security | Join with your existing LMP installation. Use the chat commands below for all vessel access. |

Use [Vessel-Security-0.5.0.zip](https://github.com/PogKai/Vessel-Security/releases/download/v0.5.0/Vessel-Security-0.5.0.zip) for installation. GitHub’s source archive contains the C# source. Existing installations should follow the [upgrade instructions](docs/Guide.md#upgrading-to-vessel-security).

By default, a private **[Vessel Security]** message points you to `!help` and the LMP menu once per connection. Hosts can turn it off. You can still use `!help` without a greeting.

## Protect your first vessel

1. Open **LMP → Vessel Security** while flying a public craft.
2. Choose **Set PIN** and enter four digits twice, or choose **Generate random PIN**.
3. Leave the craft. A guest can spectate and enter the PIN once the pilot leaves.
4. Return with the same LMP name and device and choose **Resume control**. Use **Permissions** to grant a trusted pilot access.

## Joining without the mod

Send `!help` in LMP chat. **Wait for a private [Vessel Security] reply before entering a PIN.** Without the server plugin, commands can appear in public chat. Ordinary numbers sent alone are public.

| Task | LMP chat |
| --- | --- |
| Set a PIN in flight | `!lock` generates a PIN. Use `!lock 0123` to choose one. |
| Resume as owner or trusted pilot | `!unlock` |
| Check the selected vessel | `!status` |
| Fly as a guest | `!unlock 0123` using the actual PIN |
| Find your vessels and manage pilots | `!vessels` |
| See or replace your PIN | `!showpin` or `!resetpin` |
| Remove protection | `!makepublic confirm` |
| Get private command help | `!help unlock` |

![Permissions showing the pilot’s active and parked craft, distinguished by short IDs](docs/images/permissions.png)

## Hosting

Type `/vs` in the server terminal. Choose **Passwords** to set the host and shared admin passwords. Give the admin password only to people you trust with **all protected PINs**. Keep the host password private. Open **Admin → Host** to change settings in game.

Use **Admin → Host → Welcome message** to switch greetings on or off. In the server terminal, use `/vs welcome` to check the setting and `/vs welcome off` or `/vs welcome on` to change it.

Back up the **entire universe**, including `Universe/RVS`. The database and identity key belong together. Uninstalling the mod from a player’s game leaves protection in place. Removing the server plugin disables protection for everyone.

![Host controls for passwords and shared access in the LMP menu](docs/images/host.png)

*The current Host menu also includes Welcome message below Host password.*

## Multiplayer limits

- No PIN can displace an active pilot. Guest access ends on departure. A separated vessel inherits protection, then changes independently.
- After a split or EVA, check `!status`. If the crew, part count or orbit looks wrong, reconnect before taking control. [Docking and crew behavior](docs/Guide.md#docking-eva-and-separation) explains when to reselect a vessel.
- Use disposable game PINs on trusted servers. LMP supplies the name and device identifier. Four-digit PINs allow immediate retries. Chat history and server logs can retain information.
- The plugin controls piloting and protected vessel changes. It cannot prevent every physics interaction, collision or weapon impact.

## Compatibility and credits

Tested with the LMP 0.29.2 server and two modded KSP installations on Windows. The panel uses the existing LMP interface and Harmony. KSP, LunaMultiplayer and Harmony are separate dependencies and are not bundled here.

Server code is in [src/Server](src/Server), the in-game GUI in [src/Client](src/Client), and shared PIN and language definitions in [src/Shared](src/Shared).

## License

Copyright © 2026 PogKai · [CC BY-NC-SA 4.0](LICENSE.md)
