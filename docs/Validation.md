# Vessel Security 0.14.0

Two automated secondary Retooled installations connected to an isolated LMP 0.29.2 server on one PC. Rowan had the GUI. Quinn used standard LMP chat. Test actions used game methods and the LMP chat sender. The flight series included full client and server restarts.

- A simultaneous request gave control to one pilot. The first build returned a misleading missing-argument message during a pilot change. The revised build reported the occupied vessel, pending sync and existing control correctly. A parked guest still needs a PIN.
- Quinn boarded from EVA and received a private prompt in spectator mode. Wrong PINs kept control blocked. After authorization the two clients agreed on one occupant. During a later orbital EVA the chat-only client again needed authorization to resume. Trust revocation applied on exit.
- At 130 km a protected vessel separated. Its probe accepted the inherited PIN and the two users could pilot separate craft. Early approach attempts failed when the probe left physics range. Test automation was corrected to use local physics velocity.
- At 193 km the GUI client used an automated approach with KSP docking ports. The chat-only client stayed connected at the space center. Both ports reported docked. The protected craft kept its owner. After undocking the server stored two two-part craft with two protected IDs. The owner reset the parked probe PIN separately.
- The host removed protection without ejecting the pilot. Admin and host password changes survived a restart. The empty admin list now reports an empty page. Private unlock help was requested in all 14 languages. Sampled chat showed ordinary numbers on both clients and no public commands or PINs.
- An isolated 0.13.1 test save retained the same lock file hashes when LMP ran without the plugin. Reinstalling 0.14.0 restored owner, trusted pilot and rotated PIN behavior.
- The final build passed 42 regression groups, 100 chat requests across three queues and guided terminal tests. A separate accelerated test exercised 1,000 synthetic records on the initial candidate.

The tests used loopback, scripted input and short flights. They do not cover internet latency, independent computers or an overnight session. Other installed mods logged exceptions, including first-person EVA and rendering plugins. A spectator briefly reported a stale crew count during a split. The crew was present in the part and saved vessel records and the count was correct after reloading.

# Vessel Security 0.13.1

This server maintenance release saves expired vessel records in one batch. It keeps the existing file format and client protocol.

- All 42 regression groups, 98 chat requests and guided menu checks passed. The race tests sent 24 valid requests for each of eight vessels and confirmed a single driver per vessel.
- A local benchmark with 500 synthetic locks retired 100 expired records in 10 ms, down from 599 ms on the previous build. These single-run timings depend on hardware and storage.
- An accelerated run with 1,000 synthetic locks completed 14,400 updates. A blocked write left all records and control guards intact. The retry retired 500 expired locks in one save and preserved the other 500, including a vessel with a saved file.
- An isolated process stopped during a temporary primary write restarted with the original 1,000 records. An interruption during the mirror write restarted with the committed 999 records. Both files matched the expected snapshot after restart.

These checks used the server plugin and LMP assemblies. The latest live two-client flight used 0.13.0.

# Vessel Security 0.13.0

Two secondary Retooled clients joined an isolated LMP 0.29.2 server. One used the optional GUI and the other used standard LMP chat. Both used local test automation. The flight covered occupied and parked vessels, 15 incorrect PIN attempts, guest control in both directions, trusted pilot access and revocation, ownership transfer, a client restart, PIN changes and making a vessel public. Both players received ordinary numeric messages. No command or private PIN was observed in public chat.

All five terminal commands ran on the live server. Signing out an admin ended the nested host session. Disabling shared login cleared the displayed PIN. Transferring an occupied vessel was refused. Removing protection preserved the active pilot.

After the flight, empty fleet replies, legacy key help and terminal vessel labels were revised. Server checks passed across 42 regression groups and 98 chat requests. Guided menu checks covered invalid choices, cancellation, stale selections, recovery and removal. The revised wording was checked outside the game.

# Validation for 0.12.4

The server tests exercised 96 chat-only requests through three independent LMP player queues. They checked PIN-free resumption for verified owners and trusted pilots, PIN enforcement for other players, vessel selection, private replies and existing aliases. The earlier recorded flights used 0.12.3. The updated help panel was compiled but has not been recaptured in KSP.

# Validation for 0.12.3

The local regression suite passed 42 groups against LMP 0.29.2. Tests covered separate admin and host sessions, 1,050 interleaved management requests, expiry, reconnection, targeted sign-out, password changes, restart and disabled access. An isolated LMP terminal accepted the host password through the numbered menu and the admin password through its direct hidden prompt. The previous pairing and appointment checks below refer to older builds.

A follow-up server test sent 90 chat-only requests through LMP message objects for three simulated players and checked all three outgoing queues. It covered all 15 command help entries, two player names differing only by repeated spaces, trust, revocation, PIN and ID-based access, and parked-vessel confirmation errors. Four ordinary chat messages passed through unchanged. This parser revision was tested at the server boundary after the recorded flights.

Two isolated secondary KSP clients ran scripted actions against a local LMP 0.29.2 server. In the final run the Space Center menu and initial sign-in hid Host. Two admins signed in, and the shared password failed at the nested host prompt. A parked transfer changed ownership. Ending that admin session returned the pilot to sign-in without interrupting flight. The master override made the active vessel public without ejecting the pilot. Both password changes, rejection of the old shared password, disable and terminal recovery were verified. The clients were restored and their original settings and DLL hashes checked.

The walkthrough combines cropped in-game recordings from separate test flights with captions and reformatted terminal and chat transcripts. The local harness drove menu actions directly. This does not check every physical mouse click, font, screen size or third-party plugin.

# Validation for 0.12.2

Two secondary KSP clients with the GUI connected to one isolated LMP server. Scripted actions exercised the panel handlers. Screenshots verified the initial layout. The host paired at the Space Center. The second client could not reuse the code. Grant, reference access, revoke, mismatched passwords, password creation, shared login and disabling access were exercised. The host saw the active vessel's owner and matching PIN, then removed protection while the other client retained control. No public chat messages appeared in the server log.

The interactive terminal accepted menu selection, invalid input, cancellation and empty lists. Separate isolated checks covered host persistence, rejection of a different device, stale player and vessel selections, guided recovery, administrator role boundaries and the direct override requirement for full GUIDs. Both secondary clients were restored. The final panel background and command separators were adjusted after visual inspection and were not recaptured in game.

## Previous validation for 0.12.1

An isolated LMP 0.29.2 server accepted initial setup and password changes using the hidden terminal prompt. Invalid length, mismatch and Escape preserved the saved verifier. The test values appeared in neither captured output nor the server logs. A fresh plugin instance loaded the terminal-created key, rejected the old login, accepted the new login and preserved active access after an empty import attempt. The full 40-group regression suite passed. This patch did not require a new game flight.

## Previous game validation for 0.12.0

## Mixed-client flight on LMP 0.29.2

Two secondary KSP clients connected to an isolated server on one computer. One used the panel and one used standard LMP chat. A local helper invoked game actions and menu handlers. The checks covered the following behaviors.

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

The two secondary KSP installations used different LMP names on one machine. The owner had the optional panel. The guest used LMP chat. A local helper triggered KSP actions and recorded vessel, input and crew state. It is excluded from both packages.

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

The forced coupling used a detached booster at the launch pad. LMP removed the detached booster during its ordinary debris cleanup. Subsequent local physics damaged the test craft. A normal orbital docking, internet latency, independent devices and large live servers remain untested. The overlay can restore lost focus and repair a stale crew list. Standard LMP players may need to reselect or reload a vessel. The game logs included a third-party first-person EVA exception and LMP module-count warnings. These remain outside Vessel Security.

LMP reports player identity without independent verification. Four-digit PINs have no retry cooldown. Use this with a trusted group.
