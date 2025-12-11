# Publishing and Updates

## Installer
- Use `publish-to-github.ps1` to build a single-file, self-contained installer named `decksim_installer.exe`.
- Requirements: `GH_TOKEN` with `repo` scope; defaults to repo `quinc/decksim` if origin is unavailable.
- Output: `artifacts/decksim_installer.exe` plus `artifacts/publish/` for the published app.

### Command
```powershell
./publish-to-github.ps1 -Version v0.1.0 -Repo yourorg/yourrepo
```
- Flags: `-Configuration` (default Release), `-Runtime` (default win-x64), `-Draft` to create a draft release.

## Release upload
- Script creates a GitHub release and uploads `decksim_installer.exe` as the asset.
- Asset name must remain `decksim_installer.exe` so the updater can find it.

## In-app updater
- Menu: Help → “Update from Github”.
- Logic:
  1. Fetch latest release from GitHub.
  2. Download `decksim_installer.exe` to temp.
  3. Launch installer with `--self-replace "<current exe>"`.
  4. Current app exits; installer copies over and relaunches.
- If you change asset naming or release flow, update `UpdateConfig` and this doc.

## Signing and verification (to do)
- Add code-signing for the installer.
- Add checksum/signature verification before executing the downloaded installer.
