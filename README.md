# Retooled Vessel Security

Optional per-vessel PIN protection for Kerbal Space Program servers running LunaMultiplayer 0.29.2.

The server recognizes a returning owner by the exact LMP name and device identifier. Guests use a four-digit PIN and keep control until they leave. Players can use ordinary LMP chat or add the in-game panel. Use this with a trusted group. LMP reports the name and device without independent account verification.

[Installation, commands and recovery](docs/Guide.md) · [Validation](docs/Validation.md) · [Feature map](docs/Coverage.md)

## Using Vessel Security

Install the server plugin to enable protection. The in-game panel is optional. While piloting a public vessel, choose **Set PIN** in the LMP window or use `!lock` in chat. Check for a private response to `!pinhelp` before sending a PIN. Ordinary chat is public.

## New in 0.11.1

Boarding a locked ship now keeps the Kerbal in the server save while the pilot enters a PIN. The optional panel can refresh a stale spectator crew count and return focus to the protected ship if KSP loses the selection during coupling. This update also fixes ownership recovery for separated vessels using legacy credentials.

## Docking and boarding

When LMP reports an unauthorized docking or EVA boarding attempt, the server blocks the change and privately tells the player how to get control. LMP applies spectator controls when the protected vessel is active. Unlock before docking when possible.

Separated craft inherit protection. Clear one lock before joining two protected craft. Hosts should back up the universe and server key together, even with automatic lock database snapshots enabled.

## Source

| Directory | Contents |
| --- | --- |
| `src/Server` | Access rules, storage, chat and host commands |
| `src/Client` | Optional LMP menu, keypad and flight panel |
| `src/Shared` | Protocol, PIN validation and 14 languages |
