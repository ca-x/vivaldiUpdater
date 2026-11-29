## vivaldi updater 
 vivaldi updater is an updater for  windows vivaldi browser with vivaldi++ 
### Screenshots

**Nintendo theme · Chinese · updater release available**

<img width="548" alt="Chinese Nintendo theme with the updater version in its own title-bar button" src="docs/screenshots/updater-nintendo.png" />

**Pink theme · English**

<img width="548" alt="English Pink theme with browser and Vivaldi++ versions and settings" src="docs/screenshots/updater-pink.png" />

### Proxy settings

Version checks and downloads have separate proxy options. With the version-check proxy enabled, the updater tries it first and retries directly if the proxy connection fails.

### Command line options

The updater can run unattended, which makes it usable in scripts and scheduled tasks:

| Option | Effect |
| --- | --- |
| `--auto-update` | Right after the startup check, installs pending Vivaldi / Vivaldi++ / updater updates automatically, honoring the toggles in the interface. |
| `--auto-exit` | Exits automatically once the update run finishes, or right after the startup check when there is nothing to do. |

Example for a scheduled task: `VivaldiUpdater.exe --auto-update --auto-exit`. Switches accept `-`, `--` and `/` prefixes, matching is case-insensitive, and unknown switches are ignored. When the updater updates itself, the restarted instance keeps the original switches, so an automated run completes end to end.

## Publishing a release

1. In `Properties/AssemblyInfo.cs`, bump `AssemblyVersion` and `AssemblyFileVersion` to the same four-part version, higher than the latest stable release. Commit the version bump.
2. Push the release commit to `main`. Then tag that commit with the matching version (for example, `git tag v1.0.3.10`) and push the tag separately (`git push origin v1.0.3.10`). The **Release VivaldiUpdater** workflow builds on Windows and rejects tags that do not match the executable's `AssemblyVersion`.

The workflow publishes a stable GitHub release marked **Latest**, with `Release.zip` as its only uploaded asset. The self-updater reads the release version from `vivaldi.czyt.tech/api/vivaldiupdater` and downloads the matching GitHub asset. Keep `Release.zip` as the only asset for older clients. For a manual install, extract the whole ZIP before running `VivaldiUpdater.exe`.

If updating from v1.0.3.9 or earlier fails while the English interface is active, close Vivaldi Updater and extract the full `Release.zip` into its existing directory. Keep the existing `settings.json` and `App` folder.

## roadmap
 - [x] self update
 - [ ] auto install mod scripts
 - [x] vivaldi install and update
 - [x] vivaldi++ install and update
## refered projects
+ [ChromeUpdater](https://github.com/TkYu/ChromeUpdater)
+ [VivaldiCustomLauncher](https://github.com/Aldaviva/VivaldiCustomLauncher/)

## mod scripts
+ https://github.com/luetage/vivaldi_modding
+ https://github.com/benzBrake/VivaldiMods

## 修复说明
+ 添加了Vivaldi++下载的回退机制，当镜像地址下载失败时会自动回退到GitHub原始地址
