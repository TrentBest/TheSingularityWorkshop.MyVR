# Implementation Notes

These notes separate intended architecture from source-proven behavior. A diagram or roadmap item is not evidence that an integration exists.

## Source-integrated baseline

The current `development` source contains:

- `src/MyVR.Core` targeting .NET 8 with immutable Experience identity values, separate MyVR session identity, a portable immersive-session state machine, device-capability snapshots, a runtime-adapter seam, stereo eye pose/FOV values, and a per-frame image-lifecycle guard.
- `tests/MyVR.Core.Tests` with deterministic coverage for identity validation, capability behavior, lifecycle transitions, stereo pose/FOV validation, runtime-reported swapchain descriptor selection, frame sequencing, and swapchain-image ownership ordering.
- `src/MyVR.Quest2.Android`, a separate .NET 10 Android ARM64 application. Android/OpenXR/Vulkan types remain outside the portable core.
- Separate core CI and Android host workflows. The Android workflow builds/publishes a signed ARM64 APK and verifies the manifest and packaged Khronos OpenXR loader.

### What the Android host currently does

The Android activity:

1. Loads the Khronos Android OpenXR loader and initializes it with the JavaVM and Activity context.
2. Enumerates extensions and requires Android instance creation and Vulkan enable2.
3. Creates an OpenXR instance and selects the HMD system.
4. Queries the runtime's Vulkan API requirements.
5. Uses OpenXR Vulkan enable2 to obtain the runtime-selected physical device and create the Vulkan device/graphics queue.
6. Creates an OpenXR session using the negotiated Vulkan graphics binding and creates a LOCAL reference space.
7. Processes OpenXR session events on a dedicated Android `HandlerThread`, gates `xrBeginSession` on both READY and Android resume, handles STOPPING and terminal events, and performs ordered teardown.
8. Runs `xrWaitFrame` → `xrBeginFrame` → `xrEndFrame` while the session is running. The runtime's predicted display time is preserved, and the event pump schedules its next iteration after each runtime-paced frame.
9. On renderable frames, calls `xrLocateViews` for `PRIMARY_STEREO`, validates two views and valid position/orientation flags, and transfers both eye poses plus asymmetric FOV angles into the portable core contract.
10. Uses `ImmersiveFrameSubmission` to validate the stereo view order and the future per-eye image lifecycle. Since no swapchain exists yet, it submits an empty OpenXR frame with zero layers; it does not render scene content.

This is now a real OpenXR session/frame/view-tracking milestone, not merely a loader/session bootstrap. It is still not a visible immersive Experience: the Android activity shows diagnostic status text.

### Host lifecycle integration

`DeviceSessionLifecycleBridge` consumes a separate `DeviceRuntimeSession`, which exists independently of Experience selection. Android resume/pause and OpenXR READY/running/STOPPING/loss signals are forwarded into the portable bridge. The portable lifecycle state is exercised by deterministic tests and connected to the actual host event path.

The activity retains native OpenXR session state and a running flag only for native API precondition checks. This is not a second portable lifecycle model.

## Spatial observation boundary

The portable core now includes a narrow device-observation contract in `SpatialPoseObservation.cs`:

- `SpatialPoseObservation` carries source and effector identity, a monotonic nanosecond timestamp, an explicitly named coordinate frame, metre-based position, normalized orientation, tracking confidence, and a tracked/not-tracked/lost state.
- `SpatialCoordinateFrameTransform` performs a validated rigid transform between explicitly named frames while preserving observation time and tracking metadata.
- `SpatialObservationSequence` retains the latest observation per source/effector pair and rejects duplicate or out-of-order timestamps independently for each effector.
- Deterministic tests cover pose normalization, frame conversion, frame mismatch, timestamp ordering, independent effectors, tracking-loss samples, and invalid input.

This is the MyVR-owned adapter boundary requested by [MyVR #47](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/issues/47): device-specific OpenXR/controller/hand structures are converted into this portable observation before any Experience or Gestures consumer sees them. The contract deliberately does not define action IDs, anchors, target volumes, acceptance envelopes, guidance phases, or completion rules; those belong to Gestures and the Experience. It also does not make a low-confidence or tracked observation authorized, accepted, or physically successful.

The current Android host does **not** yet populate this contract from live controller/hand tracking. The observation values and ordering guard are source-integrated and host-independent; native tracking acquisition, coordinate-frame calibration, timestamp conversion from the OpenXR runtime clock, and haptic/audio output remain pending. No FSM_UserIO or Gestures package dependency has been added.

## Runtime view-configuration and swapchain-selection contract

The portable core now models each runtime-reported primary-stereo view configuration with validated recommended/maximum image dimensions and sample counts. `ImmersiveSwapchainSelection.SelectPrimaryStereo` selects one common single-layer configuration to apply to the separate left- and right-eye swapchains, clamps dimensions to limits supported by both eyes, chooses a caller-preferred format only when the runtime reports it, and uses a common recommended sample count. Format identifiers remain opaque host/runtime tokens; no OpenXR or Vulkan enum enters MyVR.Core.

This is a deterministic selection contract only. The Android host does not yet enumerate native view-configuration descriptors or swapchain formats, feed those values into the selector, create the selected swapchain, or acquire images. Do not describe the contract as native swapchain integration.

## Stereo frame contract

`ImmersiveView` and `ImmersiveFieldOfView` are SDK-neutral, validated values. They preserve left/right eye identity, position, normalized orientation, and OpenXR's asymmetric left/right/up/down FOV angles.

`ImmersiveFrameSubmission` is a portable guard for one primary-stereo frame. It validates frame begin, exactly two ordered views, per-eye image acquire/wait/release, projection-layer preparation, successful completion, and abort after releasing acquired images. It also handles `shouldRender=false` without allowing view, image, or layer work.

The portable contract does not create native OpenXR swapchains or submit Vulkan commands. The Android host currently uses only the begin/view/abort portion because no swapchain image can yet be acquired.

## Not implemented yet

The current source does **not** implement:

- Primary-stereo view-configuration enumeration and runtime view descriptor selection.
- OpenXR swapchain format/dimension/sample selection, swapchain creation, or swapchain image enumeration.
- Native swapchain acquire/wait/release, projection-view construction, projection-layer submission, or non-empty `xrEndFrame` layers.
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
- The typed RuntimeAssembly handoff is not yet implemented in FSM_Execution; track it through [FSM_Execution #23](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution/issues/23).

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

## Exact-development verification

At the prior stereo-selection implementation revision [`7481a64`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/7481a64bee4c612bfcca7e246b0bbc4d809cb5dc), MyVR CI [#47987343877](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/47987343877) and Quest 2 Android Host [#47987343841](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/47987343841) passed. The later documentation checkpoint [`c757f8b`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/c757f8b5425c2a79a3c7ced89988face2f11ead1) passed MyVR CI [#48010987375](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48010987375), Quest 2 Android Host [#48010987428](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48010987428), and Sith Policy [#48010987360](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48010987360).

### Spatial observation increment

- Core implementation: [`5940ee4`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/5940ee4134d3a26d0b0ffddbea6fbfa4fef28eed).
- Deterministic tests: [`0575352`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/057535261a333d8769696929946a5dcb09e8b656).
- Floating-point test tolerance correction: [`0e50bb7`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/0e50bb75c16200e6937f7a960bb2c486a30bdcff).
- The first core run [#48202118499](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48202118499) compiled successfully but failed one exact-equality Vector3 assertion (89/90 tests passed). The observed discrepancy was below one micrometre; the assertion now uses a 1e-5 metre tolerance.
- Corrected core validation [#48202353873](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48202353873) and Android host build [#48202353781](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48202353781) were queued at the corrected source revision. The later documentation head [`9915b59`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/9915b5905f16b447b27fcae9c8fa16b4179aedcf) also has exact-head MyVR CI [#48202393226](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48202393226) and Quest 2 Android Host [#48202393109](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48202393109) queued. Do not report the new spatial slice as green until those runs complete.

### Pages and policy evidence

- The refreshed Arrival Bay source passed Pages Preview [#48202155544](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48202155544). The uploaded `myvr-pages-preview` artifact is 6,487 bytes with SHA-256 `b3b519cd9e802c4ffb39771f41b5f47053183ff75d31827b4a63c830311826be`; it expires 2026-12-23. This is a review artifact, not a Pages deployment.
- Sith Policy [#48202155478](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48202155478) completed successfully, but the live branch inventory is still 16. The required exact pair remains `development` + `master`; no branches were deleted or rewritten.

All CI and preview evidence above is software/build/artifact evidence. It does not prove physical Quest compatibility, live controller/hand tracking, non-empty projection submission, or visible Moniker rendering.
