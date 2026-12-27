# Validation for 0.12.2

Two secondary Retooled clients with the GUI connected to one isolated LMP server. Scripted actions exercised the panel handlers. Screenshots verified the initial layout. The host paired at the Space Center. The second client could not reuse the code. Grant, reference access, revoke, mismatched passwords, password creation, shared login and disabling access were exercised. The host saw the active vessel's owner and matching PIN, then removed protection while the other client retained control. No public chat messages appeared in the server log.

The interactive terminal accepted menu selection, invalid input, cancellation and empty lists. Separate isolated checks covered host persistence, rejection of a different device, stale player and vessel selections, guided recovery, administrator role boundaries and the direct override requirement for full GUIDs. Both secondary clients were restored. The final panel background and command separators were adjusted after visual inspection and were not recaptured in game.

## Previous validation for 0.12.1

An isolated LMP 0.29.2 server accepted initial setup and password changes using the hidden terminal prompt. Invalid length, mismatch and Escape preserved the saved verifier. The test values appeared in neither captured output nor the server logs. A fresh plugin instance loaded the terminal-created key, rejected the old login, accepted the new login and preserved active access after an empty import attempt. The full 40-group regression suite passed. This patch did not require a new game flight.

## Previous game validation for 0.12.0

## Mixed-client flight on LMP 0.29.2

Two secondary Retooled clients connected to an isolated server on one computer. One used the panel and one used standard LMP chat. A local helper invoked game actions and menu handlers. The checks covered the following behaviors.

| Scenario | Result |
| --- | --- |
| Help | The server terminal printed the host reference. The player help window, admin tips and authorized console reference rendered separately. |
| Sign-in | The panel rejected a wrong password and accepted the configured one. A host appointment enabled the console reference after logout. Logging out again returned the admin window to the password prompt. |
| Active craft | The panel distinguished the owner from a different pilot. The revealed PIN matched the four-digit test value, including its leading zero. The server rejected an admin clear while occupied. |
| Trusted pilot | The chat player resumed without a PIN and could neither view the PIN nor make the craft public. Revocation left the pilot seated until departure. |
| Boarding | After EVA and boarding, the untrusted player stayed in spectator mode, received a private prompt, failed to resume and received E01 for a wrong PIN. A correct retry worked. Both clients reported one Kerbal aboard. |
| Remote management | While spectating, the owner reset the parked lock. Admin transfer removed it from the previous owner's list. Only the recipient received the private replacement PIN. Admin removal while parked restored public access. |
| Privacy | The only two public chat entries were a bare number and an altitude. The other player saw no commands, PINs or private errors in the monitored chat. |

The final build removes a redundant save notice on login and uses a localized vessel label with the short ID in chat when KSP supplies a localization token. These display changes were built and regression tested after the flight. The run used scripted menu actions and visual checks, leaving manual clicks and keyboard focus outside this test.

## Earlier live runs on 0.11.1

The two secondary Retooled installations used different LMP names on one machine. The owner had the optional panel. The guest used LMP chat. A local helper triggered KSP actions and recorded vessel, input and crew state. It is excluded from both packages.

| Scenario | Result |
| --- | --- |
| PIN and roles | A leading-zero PIN worked. The current pilot retained control. The guest received E01 for an incorrect PIN and could retry immediately. The guest could neither view the PIN nor remove protection. |
| EVA boarding | The guest went on EVA, returned to a locked ship and received a private unlock prompt with flight input locked. After a wrong PIN, the server still had the Kerbal on EVA and an empty ship. |
| Crew count | The original spectator failure showed one occupied seat and a vessel count of zero. After the fix, both clients and the server save showed one Kerbal aboard after authorization. No duplicate EVA appeared during the repeated check. |
| Separation | Switching to a detached booster triggered spectator controls. The owner could resume it without the PIN. |
| Coupling | The pilot forced a KSP part coupling with the locked parent. The overlay brought the protected ship back into focus with spectator input locks and a private resume prompt. After an earlier rejected join, the attempting client had shown 27 parts while the server retained 24. The final build corrected the active ship to 24 parts on both clients and the server. Both clients still showed one occupant when the guest took control. |
| Chat privacy | The public server log contained only the deliberately sent bare number and altitude in each run. No PIN command appeared in public chat. |

## Automated checks

All 40 groups passed against isolated LMP queues and temporary universes.

- 1,050 interleaved management requests from one admin and 15 other players. Separate checks covered simultaneous admins, appointment, selective revocation, disconnect, expiration, password reload, terminal help, guest refusal, restart and stale selections.
- 2,400 requests across 24 simulated connections, eight vessels and three device IDs. Each connection received its own replies.
- Eight races with 24 correct PIN submissions produced one pilot each. A burst of 24 incorrect PINs allowed an immediate correct retry.
- 100 boarding attempts and 100 docking attempts produced one correction and private prompt per burst. Another 800 mixed events from 20 connections left protected records unchanged.
- Held boarding updates were checked against incorrect PINs, competing grants, different vessel IDs, duplicate notifications, a missing destination, both message orders, public boarding, disconnect and expiry.
- Thirty refused docking attempts produced one targeted reload of a 24-part ship. A client without a confirmed spectator target received no reload. The LMP client queue also preserved the reload flag, vessel ID and part count.
- Other checks covered split and undock inheritance, independent PIN changes, recovery of inherited legacy locks, pilot departure, guest removal restrictions and cleanup after removal.
- Storage checks covered restart, recovery from a damaged primary, loss of the server key, unreadable current copies and loss of both current copies with an older snapshot remaining.
- Both interfaces, private syntax help, ownership changes, four-digit PINs, host override and all 14 language catalogs were checked.

## Limits

The forced coupling used a detached booster at the launch pad. LMP removed the detached booster during its ordinary debris cleanup. Subsequent local physics damaged the test craft. A normal orbital docking, internet latency, independent devices and large live servers remain untested. The overlay can restore lost focus and repair a stale crew list. Standard LMP players may need to reselect or reload a vessel. The Retooled logs included a third-party first-person EVA exception and LMP module-count warnings. These remain outside RVS.

LMP reports player identity without independent verification. Four-digit PINs have no retry cooldown. Use this with a trusted group.
