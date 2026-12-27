# Vessel Security feature map

Follow the branches to see who can control a vessel, change a PIN or recover ownership.

| I want to… | Start here |
| --- | --- |
| Protect a craft or share it | [Player guide](Guide.md) |
| Look up a command | [Chat and terminal syntax](Commands.md) |
| Set up admins or restore a backup | [Hosting](Hosting.md) |
| Check tested behavior and known issues | [Test results](Validation.md) |

## How the features fit together

```mermaid
mindmap
  root((Vessel Security))
    Vessel
      Public until protected
      One record per vessel GUID
      No part or craft dependencies
      Server numbers 1 to 999
        Automatic or chosen when protected
        Renumber without changing PIN or pilots
        Skip debris and craft without a controller
        Keep numbers during power loss
        Resume pending cleanup after restart
      Search by vessel name, ID or number
      Admin search by owner or active pilot
      Standard in-game GUI
        Players without the mod use LMP chat
        Send one private welcome with !help per connection by default
        Vessel Security below LMP icons
        Toggle instructions without changing the checkbox
        Open on next flight once
        Toggle the panel in flight
        Set the PIN while controlling the vessel
        Use LMP skin and buttons
      Name and short ID without a vessel viewer
    PIN
      Exactly four digits including leading zeros
      Confirm a chosen PIN
      Generate or reset
      Reject stale codes
      Mask and clear display
      Show E01 and allow immediate retry
      Explain malformed or unchanged PINs with E02 and E03
    Owner
      Exact LMP username and device ID per vessel
      Recognize owners across chat and GUI
      Migrate old keys after owner proof
      Display the current PIN with owner proof
      Resume without PIN
      Remove protection
      Regain access after losing PIN
      Permissions from space center or flight
        List owned locks in chat and GUI
        Allow an online pilot and revoke even if offline
        Reset or clear parked locks
        Keep pilot trust on PIN rotation and clear on ownership transfer
    Admin
      Sign in with the shared admin password
      View protected vessels and piloted public craft
      Separate owner from pilot and reveal available PIN for 30 seconds
      Manage trusted pilots without interrupting control
      Transfer or clear parked locks after confirmation
      Separate player help and admin tips
      End session on logout or disconnect or inactivity
    Multiplayer
      Spectate by default when locked
      Allow guest until exit
      Reject unauthorized docking and boarding updates
        Reassert spectator control on the active vessel
        Privately suggest unlock or owner resume
        Apply held boarding only after matching authorization
        Discard pending boarding on timeout or competing grant
        Retain tracked EVA until the server sees the occupied seat
        Suppress duplicate EVA during sync for the boarding player
        Repair stale spectator roster in the overlay
        Restore missing focus on a guarded survivor in the overlay
      Preserve ownership on split and undock
      Decline conflicting protected merges
        Refresh the saved vessel for the affected spectator
        Block duplicate docking removal
      Keep active driver in control
      Distinguish waiting for control from an occupied craft
      Request available control without forcing a takeover
      Refuse guest changes
      Restore reserved lock on departure
      Keep protection active without the panel
        Reserve protected craft on the server
        Show a private PIN prompt in standard LMP chat
        Share one authorization path for chat and panel
        Keep commands starting with ! private
        Allow ordinary numbers in public chat
        Leave public craft and normal chat alone
      Notify players using a six-digit GUI to upgrade
      Language and help
        Follow LMP in the overlay
        Use private language choices per connection
        Keep quick help to four everyday commands
        Offer additional actions through status and vessel selection
        Give private syntax help before checking flight status
        Never echo a supplied PIN or key in an error
    Host
      Show Host after admin login and require a second private password
      Switch private greetings on or off in game or at the terminal
      Set or disable shared login from the Host window
      Restrict terminal reference to the host
      Clear protection without taking over an occupied vessel
      Offer numbered terminal fallback with cancellation
      End an active session or rotate the shared password
      Require terminal setup to reopen disabled admin login
      Set or change the password at a hidden terminal prompt
      Cancel without ending current sessions
      Rotate or disable shared credentials
      Persist salted verifier, encrypted PIN and owner fingerprint
      Recover to one verified player while parked
      Restore state on restart
      Automatically mirror lock records
      Block controls if only an outdated snapshot survives
      Retire confirmed removals after a grace period
      List protected vessels
      Clear one lock from the console
      Keep old locks protected until reset or cleared
```
