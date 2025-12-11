# Virtual Driver Notes

## Goal
Expose DeckSim as a virtual controller Rekordbox will recognize, mirroring DDJ-FLX6 capabilities (jog, play/cue/sync, transport, faders, buttons).

## Current state
- `Drivers/VirtualDeckDriver.cs` is a stub that logs jog/button events.
- No MIDI/HID endpoints are presented yet.

## Planned approach
- **MIDI:** Present a virtual MIDI port (e.g., via loopMIDI/rtmidi equivalent) and map control IDs to notes/CCs. Jog wheel could be pitch-bend or high-resolution CC.
- **HID:** Define a HID descriptor matching expected DJ deck inputs and expose via a virtual driver (requires kernel/driver layer or a user-mode virtual HID framework).
- **Discovery:** Ensure device name/vendor/product IDs align with what Rekordbox will accept; consider mirroring FLX6 IDs or a custom profile if supported.

## Tasks
- Choose and integrate a virtual MIDI/HID library that works without extra setup where possible.
- Map control IDs to MIDI notes/CCs and jog deltas to high-res messages; document mapping tables.
- Validate Rekordbox detection and control response.
- Add configuration to toggle between controller profiles.
- Update this doc with wiring, dependencies, and troubleshooting.
