# Vessel Security

Optional per-vessel PIN protection for Kerbal Space Program servers running LunaMultiplayer 0.29.2.

The server recognizes a returning owner by the exact LMP name and device identifier. Guests use a four-digit PIN and keep control until they leave. Players can use ordinary LMP chat or add the in-game panel. Use this with a trusted group. LMP reports the name and device without independent account verification.

[Installation, commands and recovery](docs/Guide.md) · [Validation](docs/Validation.md) · [Feature map](docs/Coverage.md)

## Using Vessel Security

Install the server plugin to enable protection. The in-game panel is optional. Check for a private **[Vessel Security]** response to `!help` before sending a PIN. Ordinary chat is public.

- `!status` shows the current vessel and actions available to you.
- `!lock` protects your craft with a random PIN. Use `!lock 0123` to pick your own.
- `!unlock` resumes a parked craft for owners and trusted pilots. Guests use `!unlock 0123`.
- `!vessels` lists your craft. Follow with `!vessels ID` for pilots and parked-vessel actions.

## Host controls in 0.12.4

Type `/vs` in the interactive LMP server terminal. Select **1. Passwords**, then **1** for the private host password. Repeat with **2** for the shared admin password. Wait for the hidden prompt each time. Use different passwords of 16–128 printable ASCII characters without leading or trailing spaces. Share only the admin password.

The shortcuts are `/vs password`, `/vs admins`, `/vs vessels` and `/vs help`. The terminal accepts numbered choices and Esc cancels. Existing installations keep their locks and saved passwords. See the [upgrade instructions](docs/Guide.md#upgrading-to-vessel-security) before replacing the plugins.

Open **LMP → Vessel Security → Admin** and sign in with the shared password. **Host** appears in the vessel list only after sign-in and requires the private host password. Change either password here. Changing or disabling shared access signs everyone out, including the host. Use the terminal to restore disabled access. Run `/vs` for guided commands or `/vs help` for syntax.

## Permissions and administration

Open **LMP → Vessel Security → Permissions** to manage parked craft, grant a trusted pilot access or reset a PIN. Chat-only owners can start with `!vessels`.

Anyone with the shared password can sign in. **Admin** shows the owner, current pilot, lock state, trusted pilots and a temporary PIN reveal. Anyone given admin access can read protected PINs. Use disposable game PINs.

Use **Help** for player help, **Admin → Help** for management and `/vs help` in the host terminal. Only **Host → Help** includes the terminal reference.

## Docking and boarding

When LMP reports an unauthorized docking or EVA boarding attempt, the server blocks the change and privately tells the player how to get control. LMP applies spectator controls when the protected vessel is active. Unlock before docking when possible.

Separated craft inherit protection. Clear one lock before joining two protected craft. Hosts should back up the universe and server key together, even with automatic lock database snapshots enabled.

## Source

| Directory | Contents |
| --- | --- |
| `src/Server` | Access rules, storage, chat and host commands |
| `src/Client` | Optional LMP menu, keypad and flight panel |
| `src/Shared` | Protocol, PIN validation and 14 languages |
