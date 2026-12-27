# Retooled Vessel Security

Optional per-vessel PIN protection for Kerbal Space Program servers running LunaMultiplayer 0.29.2.

The server recognizes a returning owner by the exact LMP name and device identifier. Guests use a four-digit PIN and keep control until they leave. Players can use ordinary LMP chat or add the in-game panel. Use this with a trusted group. LMP reports the name and device without independent account verification.

[Installation, commands and recovery](docs/Guide.md) · [Validation](docs/Validation.md) · [Feature map](docs/Coverage.md)

## Using Vessel Security

Install the server plugin to enable protection. The in-game panel is optional. While piloting a public vessel, choose **Set PIN** in the LMP window or use `!lock` in chat. Check for a private response to `!pinhelp` before sending a PIN. Ordinary chat is public.

## Host controls in 0.12.2

Install the server plugin and the optional panel on the host's game. On first start, read the private single-use code in the server terminal. Open **LMP → Vessel Security → Host** and enter it once. RVS remembers one host by LMP name and device. Keep the code private. Use `/rvs pair` at the terminal to issue a replacement if necessary.

Use **Host** to manage connected admins, change or disable the shared password, and manage vessels even from the Space Center. **Admin** is for delegated vessel management. If the panel is unavailable, run `/rvs menu` in the interactive server terminal for guided actions or `/rvs help` for direct commands.

## Permissions and administration

Open **LMP → Vessel Security → Permissions** to manage parked craft, grant a trusted pilot access or reset a PIN. Chat-only owners can start with `!vessels`.

Hosts can appoint connected admins or enable an optional shared password. **Admin** shows the owner, current pilot, lock state, trusted pilots and a temporary PIN reveal. Anyone given admin access can read protected PINs. Use disposable game PINs.

Use **?** for player help, **Admin → Help** for management and `/rvs help` in the host terminal. The host can also enable a read-only command reference in the admin menu.

## Docking and boarding

When LMP reports an unauthorized docking or EVA boarding attempt, the server blocks the change and privately tells the player how to get control. LMP applies spectator controls when the protected vessel is active. Unlock before docking when possible.

Separated craft inherit protection. Clear one lock before joining two protected craft. Hosts should back up the universe and server key together, even with automatic lock database snapshots enabled.

## Source

| Directory | Contents |
| --- | --- |
| `src/Server` | Access rules, storage, chat and host commands |
| `src/Client` | Optional LMP menu, keypad and flight panel |
| `src/Shared` | Protocol, PIN validation and 14 languages |
