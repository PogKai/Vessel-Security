# Validation for 0.11.0

## Two secondary Retooled instances on LMP 0.29.2

Two local KSP installations used different LMP names on the same device. One had the optional RVS panel and the other used LMP chat. A local helper triggered game actions and recorded state. Neither distribution contains the helper.

| Scenario | Observed result |
| --- | --- |
| PIN and roles | The panel owner chose a PIN beginning with zero. A seated pilot kept control. After release, the chat guest saw E01 for a wrong PIN and could retry immediately. Guest requests to display the PIN and remove protection failed. |
| EVA boarding | The guest went on EVA and boarded the now-parked ship. LMP locked flight input and entered spectator mode. The final run delivered one private unlock prompt. A wrong PIN left the player spectating. The correct PIN restored guest control. |
| Crew synchronization | The server save and the boarding client showed one crew member after unlock. The other client still showed zero after an LMP reload. Its log included a vessel module mismatch and an exception in a third-party EVA mod. The cause of the stale count remains unresolved. |
| Separation | KSP separated boosters from a protected ship. The detached vessel had its own reserved lock. Selecting it put the guest in spectator mode. The inherited PIN granted temporary control. |
| Docking | Repeated docking messages produced a single private hint. A forced KSP part coupling with a protected parent also produced a private prompt. KSP lost active vessel focus during the forced join. After reselecting the parent, LMP blocked input until the correct PIN, then denied guest PIN display. |
| Chat privacy | Across two runs, the public server log contained only the deliberately sent number and altitude in each run. Neither client recorded public PIN commands or extra public messages during the bursts. |

The last separation and forced coupling used the chat player after the panel user disconnected. The forced join involved debris, a collision and damage to the test launch pad. A normal orbital rendezvous and automatic camera selection after losing focus remain unverified. RVS can protect server state while a client plays a local animation or shows stale crew. Check the active vessel before using a PIN.

## Server and integration checks

All 24 check groups passed against isolated LMP queues and temporary universes.

- 2,400 concurrent requests across 24 simulated connections, eight vessels and three device IDs. Replies reached the intended recipients.
- Eight races of 24 correct PIN submissions produced one pilot per vessel. A separate burst of 24 wrong PINs allowed an immediate correct retry.
- 100 boarding attempts and 100 docking attempts produced one correction and private prompt per burst. Another 800 mixed events from 20 connections left protected records unchanged.
- A held boarding update reached the LMP vessel store only after matching authorization. Incorrect PINs, a competing grant, a different vessel ID, disconnection and expiry were checked.
- Split and undock inheritance, independent PIN changes, conflicting protected merges, changes of surviving vessel ID, guest removal restrictions and delayed cleanup were checked.
- Restart, damaged primary recovery, failure of both database copies, missing server key, legacy migration, owner recovery and host override were checked.
- Both interfaces, private syntax feedback, identity changes, four-digit PIN handling and all 14 language catalogs were checked.

## Scope

The high-volume checks ran in process. Live coverage used two local clients. Internet latency, large live servers and independent physical devices remain untested. LMP reports player identity without independent verification. Four-digit PINs allow immediate retries and should be used only with a trusted group.
