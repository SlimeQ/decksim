# DDJ-FLX6 Mapping Guide

## Intent
Make DeckSim feel like a DDJ-FLX6 first, while remaining extensible. Use this as the target spec when refining controls and driver behavior.

## Core controls to mirror
- Play / Cue / Sync per deck.
- Jog wheels with smooth scratch/nudge; sensitivity tuned to FLX6 feel.
- Pitch fader per deck.
- Crossfader and channel faders.
- Deck toggles (LB for 1/3, RB for 2/4 when using gamepad analog).

## Default bindings (current)
- Jog: Left stick X → active left deck (1↔3 via LB), Right stick X → active right deck (2↔4 via RB).
- Mouse jog: Shift + 1/2/3/4 + mouse X.
- Other buttons/faders: user-assignable (right-click).

## Behavior targets
- Jog wheel delta scaling should feel natural for beatmatching; consider separate modes for scratch vs. nudge.
- Sync/Cue should emit distinct control messages when the virtual driver is implemented.
- Pitch resolution should allow fine-grain tempo control; consider coarse/fine modes.

## Next steps
- Define MIDI/HID mappings that align with FLX6 defaults (notes/CCs, jog resolution).
- Add pad/FX sections if/when UI is expanded; document mapping here.
- Validate latency and deadzone handling against real hardware behavior.
