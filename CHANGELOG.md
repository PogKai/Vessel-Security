# Changelog

## [1.0.0-rc.1](https://github.com/PogKai/Vessel-Security/releases/tag/v1.0.0-rc.1) · Release candidate

- Change a protected vessel’s number in Permissions or with `!number`. The owner, PIN and trusted pilots stay the same.
- Search by name, number or ID and filter by status. Admins can find the owner and active pilot separately.
- Support additional command modules through an optional server list.
- Resume pending recovery, destruction and separation checks after a restart.
- Add localized number help and refresh the installation and fleet guides.

## [0.5.1](https://github.com/PogKai/Vessel-Security/releases/tag/v0.5.1) · Prerelease

- Added server-wide vessel numbers from 1 to 999. Choose one when setting a PIN or keep Auto. Existing eligible vessels receive available numbers on upgrade.
- Excluded debris and vessels without control hardware while keeping numbers through power loss.
- Hid retiring vessels from Permissions and chat, rejected stale pilot selections and stopped the PIN panel reopening on a destroyed craft.
- Added numbered vessel and pilot choices in LMP chat. Existing ID and name commands still work.
- Added **Copy name** to the owner’s Permissions screen.

## [0.5.0](https://github.com/PogKai/Vessel-Security/releases/tag/v0.5.0) · Prerelease

- Separated the download into `Players` and `Hosts` folders for drag-and-drop installation.
- Consolidated the ZIP documentation into `README.md` for players and hosts and `Commands.md` for chat and terminal examples.
- Added a private welcome with `!help` and the LMP menu location for GUI and chat-only players. It appears once per connection by default.
- Added a persistent **Welcome message** switch under **Admin → Host** and a server terminal fallback with `/vs welcome on` and `/vs welcome off`.
- Combined the standard in-game GUI and server plugin in one ZIP. Players without the mod use LMP chat.
- Simplified `!unlock` so it uses the same vessel selection as other flight commands.
- Added a private-reply reminder to panel help in all 14 languages. The flight panel waits for a manual retry after a server timeout.
- Cleared pending confirmations and displayed PINs when hiding the flight UI.
- Rechecked the local crew list when a spectator first selects a loaded vessel.
- Kept the 0.14.0 lock format and client protocol. No data conversion is required.

## Earlier internal builds

These versions predate the first public release, 0.5.0. [Upgrade instructions](docs/Hosting.md#upgrading-to-vessel-security)

### 0.14.0

- Improved responses during pilot changes and clarified empty admin pages.
- Validated docking, undocking, EVA boarding and restarts with mixed GUI and chat clients.

### 0.13.1

- Batched expired lock cleanup to reduce disk writes on large servers.
- Verified recovery from interrupted primary and backup writes.

### 0.13.0

- Renamed the project to Vessel Security and simplified player and server commands.
- Retained older command spellings and the existing universe data directory.
