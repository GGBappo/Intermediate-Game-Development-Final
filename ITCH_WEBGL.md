# Last Delivery — itch.io WebGL publishing

## Build directly in Unity (recommended first run)

1. Pull `Hassan-CarDev-Branch` and open the project in **Unity 6000.5.9f1**.
2. In Unity Hub, install **WebGL Build Support** for this editor if it is missing.
3. Wait for Unity's first script compile and resolve any Console errors.
4. Open **Tools > Last Delivery > Build WebGL for itch.io**.
5. After the build succeeds, the output is **`Builds/LastDelivery-itchio-WebGL.zip`**.
6. Check the ZIP opens with `index.html` at its root, alongside `Build/` and `TemplateData/` directories.
7. On itch.io, create/edit your project, set **Kind of project: HTML**, upload the ZIP, and select **This file will be played in the browser**. Start with an approximately **960 × 600** or **1280 × 720** embed, then test fullscreen.

The build script uses the enabled scenes in `ProjectSettings/EditorBuildSettings.asset` (MainMenu first, then TestScene). It selects the WebGL build target, uses **uncompressed WebGL output** to avoid host content-encoding mismatches, and creates the itch.io-ready archive automatically.

**Do not upload the whole Unity source project or ZIP the `Builds` folder itself.** Itch.io needs `index.html` directly inside the uploaded archive.

## GitHub Actions alternative

The repository includes `.github/workflows/webgl-itchio.yml`. It uses GameCI to run the same Unity export script and uploads `LastDelivery-itchio-WebGL.zip` as a workflow artifact.

For GitHub Actions, Unity must be licensed. Configure the appropriate GitHub Actions repository secrets according to [GameCI's activation instructions](https://game.ci/docs/github/activation/):

- `UNITY_LICENSE` — your Unity license file content where required by the license type
- `UNITY_EMAIL`, `UNITY_PASSWORD` — only if your license type/activation method requires them

**Never commit license files, keys, or passwords to the repository or send them in chat.** GitHub Actions is not guaranteed to build until the credentials and supported Unity Docker version are available. If GameCI doesn't support this exact Unity editor version, build locally through the Tools menu instead.

Open **GitHub > Actions > Build Last Delivery WebGL for itch.io** to see whether the build completed. On a successful run, download the artifact and extract the outer GitHub artifact ZIP to get `LastDelivery-itchio-WebGL.zip` for itch.io.

## Improved destroyed-package notification

The new `PackageDestroyedPopup` creates its own overlay canvas rather than attaching to potentially hidden results UI. It has a dark panel, orange warning stripe, headline `<name> destroyed`, and subtitle explaining that the cargo is still deliverable. It fades and slides in/out, works during pause using unscaled time, and queues multiple destroyed-package messages rather than losing them.

`PlayerStats` adds and connects this component automatically. No scene wiring is needed. It also catches packages already ruined during initial scene setup.

## Before publishing

- Verify the banner appears once when package HP first reaches zero, is visible during driving, then hides automatically.
- Verify zero-HP packages can still be delivered and destroyed counts remain accurate.
- Test starting, pausing, resuming, finishing, restarting, and returning to MainMenu from the Quit control.
- Test the WebGL build in a browser **via an HTTP server or itch.io preview**. Opening `index.html` directly as a `file://` URL may not work.
- Confirm the camera works in browser and **click the game frame to give keyboard focus**.
- Confirm audio, controls, timer, UI scaling, memory usage, startup time, and map rendering. The current game assets are sizable, so WebGL download size and mobile-device performance may need further optimization.

## Verification

Sources were reviewed and changes committed on `Hassan-CarDev-Branch`. **The initial GitHub Actions build attempt failed before Unity launched because the repository has no `UNITY_LICENSE` secret or `UNITY_SERIAL` activation secret. The Unity compiler, WebGL packaging, browser playtesting, and automated tests have therefore not run.** An actual playable ZIP requires running Unity locally or a successfully licensed GitHub Actions build.
