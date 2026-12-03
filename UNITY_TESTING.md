# Last Delivery — Unity Test Framework

This branch includes an initial automated test suite for the Intermediate Game Development final project.

## Setup

- Unity editor version from `ProjectSettings/ProjectVersion.txt`: **6000.5.9f1**.
- Unity Test Framework is already present in `Packages/packages-lock.json` (1.7.0 transitively). If the Test Runner is unavailable in the Editor, install **Test Framework** from Package Manager.
- `Assets/Scripts/LastDelivery.Gameplay.asmdef` compiles runtime gameplay scripts into a reusable assembly. It explicitly references `Unity.TextMeshPro` and `UnityEngine.UI`.
- `Assets/Scripts/Tests/Tests.asmdef` is the **EditMode** test assembly.
- `Assets/Tests/PlayMode/LastDelivery.PlayModeTests.asmdef` is the **PlayMode** test assembly.
- Two unused editor-only imports were removed from `CargoManager.cs`, which now compiles as runtime code.

## How to run

1. Open the Unity project in **Unity 6000.5.9f1**.
2. Let Unity import the new assets and compile scripts.
3. Open **Window > General > Test Runner** (or **Window > General > Test Framework**).
4. Select **EditMode** and run all tests.
5. Select **PlayMode** and run all tests.

### EditMode tests

`Assets/Scripts/Tests/CargoManagerEditModeTests.cs`:

- Zero maximum health returns zero stars.
- Seven scoring boundary cases return the correct number of stars.
- Active and delivered health combine when calculating the live rating.
- Package damage reduces HP and notifies subscribers.
- Partial damage keeps the correct remaining health.

### PlayMode tests

`Assets/Tests/PlayMode/DeliveryPlayModeTests.cs`:

- A package entering its assigned trigger checkpoint completes delivery.
- Entering the wrong checkpoint does not complete delivery.
- Package damage forwards an event, updates total damage and live rating.
- Ruined packages remain physically present, are counted only once, and have zero health.\n- Zero-health packages can still be delivered to their assigned checkpoints.

The PlayMode tests construct temporary GameObjects, ScriptableObjects, Rigidbody components and trigger colliders; they do not load or modify the playable scene. Tests restore `Time.timeScale` after each case.

## Notes

- The test suite has **not been executed in the Unity Editor** from the GitHub integration. Passing results must be verified locally.
- `CargoManager.DeliveriesCompleted` now counts successful checkpoint deliveries, including ruined cargo delivered at zero HP. `DeliveriesFailed`/`TotalPackagesDestroyed` counts packages ruined at any point. These counts can overlap by design.
- Zero-health packages are **not** destroyed as GameObjects; they remain until delivered. `CompleteDelivery()` performs the scene removal.
- The tests use reflection to configure existing private fields rather than changing production APIs solely for testing.

## Gameplay regression review (December 3, 2026)

Updated production scripts: `Package`, `CargoManager`, `PlayerStats`, `Timer`, `CheckPoint`, `DrivingPause`, `PackageRatingUI`, and `Package_SO`.

- At 0 HP, package damage stops and a one-time destroyed event fires; the package stays deliverable.
- The HUD shows `<package name> destroyed` for 2.5 seconds using unscaled time. The PlayerStats component automatically adds a popup under the existing Canvas; an optional TMP text can be assigned in the Inspector instead.
- Ruined packages increment **Packages Destroyed** once when ruined, while **Packages Delivered** increments only at a checkpoint.
- Zero-health deliveries award no health toward the live star rating, but satisfy the destination requirement.
- Mission completion now waits until all cargo reaches its checkpoints (or the timer expires) and cannot trigger twice.
- The timer stops after completion; missing pause-panel references no longer cause a second controller to consume Escape.
- Ending-screen outcome is a win only for a completed, non-timeout run with no destroyed cargo.

**Manual scene smoke test:** Start TestScene; verify three packages appear and three stars show. Damage one to 0 HP: confirm the popup appears once, the destroyed counter increases by one, and the physical package stays in the vehicle. Deliver it to its assigned checkpoint: confirm the delivered counter increases and the destroyed counter remains unchanged. Deliver the others to trigger the ending screen. Restart and test pausing, resuming, and waiting for the timer to expire. Check Unity Console for missing-reference errors.

**Validation caveat:** GitHub file inspection and source-level checks are not a substitute for compiling or running the game inside Unity; no Unity Editor runtime is available through the current GitHub connection.
