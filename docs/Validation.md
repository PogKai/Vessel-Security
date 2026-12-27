# Validation for 0.10.0

## Two Retooled clients on LMP 0.29.2

Both game instances ran on one machine with different player names and a shared LMP device ID. A test helper drove input and recorded state changes. It was excluded from both distribution archives.

| Scenario | Observed result |
| --- | --- |
| Mixed installation | The panel owner set a leading-zero PIN. The chat-only guest could drive, but attempts to resume as owner, view, change, reset and remove the PIN were denied. |
| Role reversal | After confirmed removal, the chat player protected the rover, changed the PIN and granted temporary access to the panel user. Guest management was denied. |
| Fresh chat session | The chat owner restarted the game. The private hint suggested `!resume`, and the owner resumed and viewed the PIN without entering an owner key. |
| Both panels | The server and both clients restarted, retaining the same vessel record. The chat owner installed the panel and received **Resume control**. The other player received the keypad. |
| Contention | The owner and guest requested control together. One became the pilot. The other saw a busy vessel. Leaving restored the parked lock. |
| Host recovery | A seated pilot kept control. While parked, the host transferred ownership. Only the recipient received the private recovery notice. The former owner lost management and the old PIN returned E01. |
| Master override | The host cleared the parked record, the database became empty and a waiting client took public control. |
| Chat | Each run deliberately sent one bare four-digit number and an altitude. Those four entries were the complete public server chat history. Neither client reported other public messages, even during command bursts. |

## Automated checks

The checks used isolated LMP message queues and temporary universes. They covered both front ends, fourteen languages, private syntax errors, invalid or changed device IDs, changed usernames, old keys, incomplete backups, restart persistence, revocation and unauthorized changes to a protected vessel.

- 2,400 parallel message submissions across 24 simulated players, eight vessels and three device identifiers with eight workers. Each recipient received the expected 100 replies. No unauthorized change was saved.
- Eight races of 24 correct PIN requests. Exactly one connection controlled each vessel and the owner could resume after release.
- 24 simultaneous wrong PIN submissions returned E01. A correct PIN succeeded immediately afterward. PIN verification is serialized and can delay other requests during sustained load.

## Limits

The concurrency runs exercised server handlers in process. The live sessions used two local clients. Internet latency, physical device changes, larger live servers and untrusted clients remain outside the live test coverage. The server cannot independently verify LMP's client-reported name and device. A four-digit PIN has 10,000 possibilities and no escalating lockout.
