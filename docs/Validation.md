# Prerelease validation

## 1.0.0-rc.1 · Local release candidate

Two Retooled clients used LMP 0.29.2 on one Windows PC. One had the panel and the other used LMP chat alone. The session included deliberate disconnects and server restarts.

| Check | Observed result |
| --- | --- |
| Permissions | A trusted pilot retained access after #42 became #57. A nonowner could not renumber the vessel. Stale selections required a fresh list. |
| Contention | Both clients requested #999 together. One received it and the other retained its original number. |
| Flight | The capsule kept #82 through docking and undocking. The separated probe received a distinct number. Protected staging left debris unnumbered. |
| Shutdown | After recovery and destruction were recorded, the server was interrupted before cleanup. Restart released both numbers. A separate staging test exposed a stale entry. After the fix, three missing fragments cleared on restart and the parent retained #200. |
| Fleet | Admin search distinguished the owner from the pilot. A server with 1,001 generated records filled all 999 slots, then reassigned a freed number. A configured custom module qualified. |
| Languages | Checked localized number help in 14 languages and sampled translated panel layouts. |
| Upgrade | Starting the candidate on a copy of a 0.5.1 universe preserved all five records and their existing fields. |
| Offline | 12,773 checks covered permissions, numbering and cleanup logic. |

The fleet test used generated records on a local server. Internet play on separate computers and an overnight session remain untested.

## 0.5.1 · Vessel numbers and removal

Two isolated Retooled clients connected to a local LMP 0.29.2 server on Windows. One used the GUI and the other used native LMP chat. The run included repeat tests after fixes.

| Check | Observed result |
| --- | --- |
| Existing locks | Three pre-numbering records received #1, #2 and #3. Recovering #2 left #1 and #3 unchanged. A restart preserved saved numbers and trusted access. |
| Conflicting requests | In 17 paired attempts across the test builds, just one craft received each contested number. Zero, 1000 and already assigned numbers were rejected. |
| Recovery and destruction | A trusted pilot’s recovery attempt left the server record intact. The owner recovered the rover. Simultaneous recovery and destruction removed both records after the grace period. Stale pilot selections failed and the destroyed craft’s panel stayed closed. |
| Command hardware | The uncrewed stock Prospector Rover received #42 with two external seats and no command pod or probe core. Zero-charge probe and crewed command parts remained eligible. Removing the final command module or switching to Debris released the number. |
| Offline stress | 12,759 assertions on isolated numbering, permission and cleanup logic included a simulated 1,200-record fleet, 500 pending removals and 5,000 allocation and release cycles. |

The hardware check recognizes saved KSP command and external seat modules. Custom parts that implement control only through unrelated third-party modules were not tested.

## 0.5.0 · Previous release

**Vessel Security 0.5.0 · LunaMultiplayer 0.29.2 · Windows**

We downloaded the public 0.5.0 ZIP and installed it on a fresh LMP server with no saved locks. Two isolated copies of the secondary Retooled installations ran on the same Windows PC over loopback. One had the GUI, the other used standard LMP chat. Local automation drove game actions and recorded LMP state. We also reviewed the rendered Host screen and its command reference.

## Fresh install and mixed clients

| Check | Observed result |
| --- | --- |
| New server | The terminal reported Vessel Security ready. Both passwords were set through the hidden prompts in `/vs password`. |
| Welcome enabled | Each client received one private greeting on its first connection. Changing scenes did not repeat it. |
| Host controls | Signing in as admin and then host opened the Host menu. The welcome toggle saved immediately. The terminal reported the same setting. Logging out and entering a wrong admin password denied access. |
| Welcome disabled | The chat-only client reconnected without a greeting. Private `!help` and typo corrections still worked. Turning greetings back on restored one greeting on the next connection. |
| Rover handoff | The GUI pilot set a four-digit PIN. The other player spectated while the pilot drove. After departure a wrong PIN returned E01 and the correct PIN granted control. |
| Chat privacy | A standalone four-digit message reached both clients. No tested PIN command appeared in the other player’s public chat. |

The documentation update after this test kept both DLLs byte-for-byte identical. Earlier orbital, EVA and separation checks below used a pre-0.5 internal build labeled 1.0.0-rc.1. The public candidate results are at the top of this page.

## Installation checks

Both folders in the 0.5.0 ZIP were merged into separate test directories with existing files. The files stayed in place, and the installed DLLs matched the previous 0.5.0 release byte for byte.

| Installed location | Expected file |
| --- | --- |
| KSP | `GameData/VesselSecurity/Plugins/VesselSecurity.dll` |
| LMP server | `Plugins/VesselSecurity.Server.dll` |

[Installation instructions](README.md) · [Troubleshooting](Guide.md#troubleshooting)

## Earlier server compatibility checks

| Configuration | Result |
| --- | --- |
| Fresh LMP server without plugins | Both clients joined. The panel timed out, showed Offline and left flight controls available. No PIN was sent. |
| Fresh LMP server with only the packaged server DLL | Both clients joined. The host set passwords through the terminal, then signed in through Admin and Host. |
| Chat and GUI pilots | The active pilot retained control. Both clients rejected incorrect PINs, then granted guest control for the correct PIN. The owner resumed after reconnecting. |
| Chat visibility | Ordinary numeric messages reached both clients. The observed public queues contained no PIN commands. This depends on the server plugin being active. |

## Crew display after a split or EVA

The chat-only spectator sometimes reported zero crew while the part and saved vessel contained one Kerbal. This happened during an orbital separation on both servers. With the GUI installed on the spectator, the initial count corrected to one and stayed consistent during the check.

After EVA boarding, the chat-only client could retain the stale count even after acquiring control. A quick return to flight loaded an earlier four-part launch-pad state. The server and other client retained the two-part orbiting capsule and its occupant. LMP logged a module-count mismatch. A full reconnect and selection of the correct short ID restored matching part count, crew, orbit and control. The underlying cause of the stale scene remains unresolved.

**If the vessel looks wrong, reconnect before flying or boarding again.** Check the short ID with `!status`, especially when two craft have the same name.

## Automated results

The server regression, chat and guided terminal checks passed again on 0.5.0. The fleet and interrupted-save results below are from the internal build.

| Check | Result |
| --- | --- |
| Server regression suite | 42 groups passed, including 24 simultaneous valid requests per vessel and a single resulting pilot |
| Chat and localization | 100 requests across three simulated queues, 152 messages in each of 14 languages |
| Private welcome | One private message after 100 status updates. Checked language selection, disconnect before delivery, reconnect, disabled state across restart and re-enabling for new connections. |
| Guided terminal | Passed invalid input, cancellation, stale choices, recovery and removal |
| Synthetic fleet | 14,400 accelerated updates with 1,000 records. A failed write preserved control guards and the retry retired 500 expired locks in one save. |
| Interrupted saves | Separate test processes recovered 1,000 original records before primary replacement and 999 committed records after replacement. |

## Earlier coverage and limits

Version 0.14.0 also exercised automated docking and undocking at 193 km, independent PIN changes after separation, restart and an upgrade from a 0.13.1 save. These earlier checks are distinct from the candidate flight tests.

Local automation exercised game and LMP methods directly. It cannot verify every physical mouse click, language layout, third-party plugin or modpack. See the [guide](Guide.md) for operating limits and recovery steps.
