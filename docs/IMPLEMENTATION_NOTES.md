# Implementation Notes

These notes separate intended architecture from source-proven behavior. A diagram or roadmap item is not evidence that an integration exists.

## Source-integrated baseline

The first implementation slice is now present on `development`:

- `src/MyVR.Core` targets .NET 8 and contains immutable Experience identity values, a distinct MyVR session identity, a portable immersive-session state machine, device-capability snapshots, and a runtime-adapter capability seam.
- `tests/MyVR.Core.Tests` exercises identity validation, capability behavior, lifecycle transitions, suspend/resume, disconnect/reconnect, and the portable lifecycle bridge.
- `src/MyVR.Quest2.Android` is a separate .NET 10 Android ARM64 application. Android/OpenXR/Vulkan types remain outside the portable core.
- `.github/workflows/ci.yml` builds and tests the portable core.
- `.github/workflows/quest2-android.yml` builds the Android host, publishes a signed ARM64 APK, checks that the Khronos OpenXR loader is packaged, and uploads the APK artifact.

### What the Android host currently does

The Android activity:

1. Loads the Khronos Android OpenXR loader and initializes it with the JavaVM and Activity context.
2. Enumerates extensions and requires Android instance creation and Vulkan enable2.
3. Creates an OpenXR instance and selects the HMD system.
4. Queries the runtime's Vulkan API requirements.
5. Uses the OpenXR Vulkan enable2 path to obtain the runtime-selected physical device and create the Vulkan device/graphics queue.
6. Creates an OpenXR session with the negotiated Vulkan graphics binding.
7. Pumps OpenXR session events, gates `xrBeginSession` on both READY and Android resume, handles STOPPING and terminal session events, and performs ordered teardown.

The current activity still displays a diagnostic Android `TextView`. This is a loader/device/session bootstrap, not the first visible Workshop Experience.

### Host lifecycle integration

`DeviceSessionLifecycleBridge` now consumes a separate `DeviceRuntimeSession`, which can exist before an Experience is selected. `MainActivity` creates that device session after OpenXR session creation and forwards Android resume/pause, OpenXR READY/running/STOPPING, and terminal-loss signals into the portable bridge. The bridge state is exercised by deterministic tests and is now connected to the actual host event path.

The activity still records OpenXR's last native session state and whether `xrBeginSession` succeeded. Those values guard OpenXR-specific API calls; they are not a second portable lifecycle model.

The current core identity type validates supplied values; it does not resolve or authenticate a canonical published Experience artifact. The Android host does not yet resolve Experience 0 or select it at startup.

## Stereo frame lifecycle contract

`ImmersiveFrameSubmission` is now a portable, SDK-neutral guard for one primary-stereo frame. It validates the ordering of frame begin, exactly two located views, per-eye swapchain image acquire/wait/release, projection-layer preparation, successful completion, and abort after releasing acquired images. It also handles the runtime's `shouldRender=false` path without allowing views, images, or layers.

This is a deterministic contract and test surface, not an OpenXR frame loop. The Android host does not yet call `xrWaitFrame`, `xrBeginFrame`, `xrLocateViews`, swapchain operations, or `xrEndFrame`; those native operations must be wired through this contract in the next host implementation slice.

## Not implemented yet

The current source does **not** implement:

- OpenXR primary-stereo view enumeration or stereo swapchain creation.
- `xrWaitFrame`, `xrBeginFrame`, located stereo views, swapchain acquire/wait/release, projection-layer construction, or `xrEndFrame`.
- A Vulkan graphics pipeline targeting OpenXR-owned swapchain images.
- Borrowed host-owned Vulkan context support in Visualize, resource upload from Renderer/Visualize contracts, or a live Renderer-driven scene.
- Controller/hand tracking, input mapping, haptics, or spatial audio.
- Canonical Experience artifact resolution, Experience 0 default selection, or the Moniker → Workshop Experience transition.
- The typed `RuntimeAssembly` → FSM_Execution handoff; this remains an upstream contract gap in [FSM_Execution #23](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution/issues/23).
- A production MyVR-to-AnyApp delegation bridge. AnyApp remains optional and must not be required for Moniker startup.

## Dependency and handoff direction

```text
Experience definition / manifest + configuration
                      |
                      v
                   FSM_COS
          resolve / validate / compose
                      |
                      v
                RuntimeAssembly
                      |
             host receives assembly
                      |
                      v
                FSM_Execution
         shared execution lifecycle
                      |
             host capability adapters
                      |
                      v
                    MyVR
        Android / OpenXR / Vulkan / input
```

- FSM_COS owns composition and returns `RuntimeAssembly`.
- The host receives the assembly and supplies environment-specific capabilities/adapters.
- FSM_Execution owns shared execution lifecycle and orchestration through its supported contracts.
- MyVR owns the VR host, device lifecycle, OpenXR frame loop, presentation, and immediate device interaction.
- The typed `RuntimeAssembly` handoff is not yet implemented in FSM_Execution; track it through [FSM_Execution #23](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution/issues/23).

## Rendering ownership

- Renderer owns observer-relative representation selection and platform-neutral `RenderFrame` / `RenderDrawCommand` intent.
- Visualize owns backend-neutral resource resolution, planning, and visualization execution.
- MyVR owns the OpenXR-negotiated Vulkan context, swapchain integration, device-specific resource lifetime, and presentation.
- Do not create a parallel geometry/material registry in MyVR.
- Do not assume copying Renderer resource IDs supplies geometry/material bytes or GPU resources.
- Visualize's current Vulkan adapter creates its own device. OpenXR requires the Vulkan device negotiated for its session. A borrowed-context mode, explicit ownership/synchronization contract, real resource upload/submission, and swapchain interop must be proven before claiming headset rendering.

## First end-to-end Experience

The first visitor journey is two distinct canonical Experiences:

1. **Experience 0 — Workshop Moniker:** initial arrival and identity threshold.
2. **Workshop Experience:** distinct creative home and parent-ecosystem admission/publication authority.

Resolve both identities and immutable artifacts through Experiences contracts. Do not invent BundleId, version, content hash, or substitute a Git blob SHA. MyVR presents the Moniker first, then provides an explicit transition to the Workshop Experience. Running an Experience does not grant parent-ecosystem publication rights.

The identity/artifact contract is tracked by [Experiences #74](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/74).

## Verification sequence

1. Exact-commit core build/test and Android APK build/package checks.
2. Host-independent tests for Experience identity validation, stereo projection data, frame-state transitions, swapchain selection, and resource-lifetime rules.
3. Integration tests using real FSM_COS RuntimeAssembly and FSM_Execution contracts once the typed handoff exists.
4. Android/OpenXR host tests for lifecycle, view configuration, swapchain selection, frame submission, and error-path cleanup.
5. Renderer → Visualize → borrowed Vulkan context/resource path tests, including real resource upload and presentation-target interop.
6. Shader/asset packaging checks for the authored Moniker Experience.
7. Desktop/headless harness exercising as much of the frame/render path as the platform allows.
8. Physical Quest runtime compatibility and visual confirmation as the final gate.

## Latest exact-development evidence

At development revision [`c2bcf98`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/c2bcf987249a3648b3d2a71152002674b1de6eff):

- [MyVR CI #47954186917](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/47954186917) passed the .NET 8 core restore/build/test workflow.
- [Quest 2 Android Host #47954186896](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/47954186896) passed Android restore/build, signed ARM64 APK publication, packaged OpenXR loader verification, and artifact upload.
- Artifact: `myvr-quest2-android-arm64-apk`, 5,612,002 bytes, SHA-256 `a3836a713a0fc334b5225f375b0a258fb17c8b04c1c10555fb60d6a2b4c97d40`, retained until 2026-12-15.
- [MyVR Pages Preview #47953078552](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/47953078552) passed the static preview checks at the previous source revision; no Pages deployment was performed.

These are exact-development software/package results for the code baseline. They do not prove installation or launch on a physical Quest, OpenXR frame submission, projection presentation, or visible Moniker rendering.

Android APK build/package evidence is not proof of OpenXR frame submission or physical-device compatibility.
