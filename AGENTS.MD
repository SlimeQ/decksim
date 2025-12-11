# Guidance for future agents

- Always update the wiki alongside code changes. The entry point is `wiki/INDEX.md`; add or adjust pages there when features evolve.
- Preserve the core contract: Windows WPF app that looks like a DJ deck, supports hotkey + gamepad bindings (including analog jog control), has a single-file installer published via `publish-to-github.ps1`, and an in-app updater that fetches `decksim_installer.exe` from GitHub releases.
- Keep focus on DDJ-FLX6 parity first while keeping the design extensible to other controllers.
- The virtual driver is currently a stub. If you add HID/MIDI plumbing for Rekordbox detection, document the protocol and any dependencies in `wiki/virtual-driver-notes.md`.
- When adding controls or changing mappings, ensure right-click binding flows still work (keyboard, gamepad button, analog) and document the defaults in `wiki/bindings-and-input.md`.
- Avoid removing user data in `%AppData%\DeckSim\`; bindings persist there.
- Publish flow relies on `GH_TOKEN` (`repo` scope). If you change release packaging, update `publish-to-github.ps1` and `wiki/publishing-and-updates.md`.
