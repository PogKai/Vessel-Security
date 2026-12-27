# Prerelease validation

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

The documentation update after this test kept both DLLs byte-for-byte identical. Earlier orbital, EVA and separation checks below used internal build 1.0.0-rc.1.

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

No independent-computer, internet latency, overnight or large live-server test was performed. Local automation exercised game and LMP methods directly. It cannot verify every physical mouse click, language layout, third-party plugin or modpack. See the [guide](Guide.md) for operating limits and recovery steps.
