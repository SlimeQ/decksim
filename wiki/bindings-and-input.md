# Bindings and Input

## Binding UX
- Right-click any control (play/cue/sync, pitch faders, jog wheels, crossfader, channel faders) to open the binding dialog.
- You can bind:
  - Keyboard keys (any key).
  - Gamepad buttons (XInput; e.g., Xbox controller).
  - Analog sources (mouse X/Y, left/right stick X/Y) with an associated deck.
- Bindings are persisted to `%AppData%\DeckSim\bindings.json`.

## Defaults and gestures
- Jog wheels: left stick X controls the active left deck; right stick X controls the active right deck.
- Deck toggles: LB flips left stick between decks 1 and 3; RB flips right stick between decks 2 and 4.
- Mouse jog: hold Shift+`1|2|3|4` and move the mouse on X to nudge that deck’s wheel.
- Buttons and sliders are unbound by default; assign per your controller preference.

## Event model
- `InputBindingService` routes keyboard, gamepad button, and analog activations to control IDs.
- `GamepadWatcher` polls XInput at ~60Hz, emitting button and analog events (with deadzone handling).
- `JogWheelEngine` maps analog sources to deck jog deltas and surfaces deck target changes when bumpers toggle.

## DDJ-FLX6 intent
- Goal: mirror FLX6 layout and behavior where possible (play/cue/sync, pitch, jog responsiveness, deck toggles).
- Controller-agnostic architecture: bindings are user-defined; defaults aim to feel FLX6-like with an Xbox pad.

## Extending
- When adding new controls, set a unique `ControlId` and ensure right-click binding is wired.
- If you add new analog sources, document them here and in tooltips, and update the binding dialog list.
