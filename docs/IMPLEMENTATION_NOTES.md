# Implementation Notes

These notes separate intended architecture from source-proven behavior. A diagram or roadmap item is not evidence that an integration exists.

## Source-integrated baseline

The current `development` source contains:

- `src/MyVR.Core` targeting .NET 10 with immutable Experience identity values, separate MyVR session identity, a portable immersive-session state machine, device-capability snapshots, a runtime-adapter seam, validated stereo eye pose/FOV values, runtime view-configuration/swapchain selection, spatial observation values, and a per-frame image-lifecycle/projection-readiness guard.
- `tests/MyVR.Core.Tests` with deterministic coverage for identity validation, capability behavior, lifecycle transitions, stereo pose/FOV validation, runtime-reported swapchain descriptor selection, frame sequencing, swapchain-image ownership ordering, rendered-eye projection gating, spatial pose normalization, coordinate-frame conversion, tracking loss, and per-effector timestamp ordering.
- `src/MyVR.Quest2.Android`, a separate .NET 10 Android ARM64 application. Android/OpenXR/Vulkan types remain outside the portable core.
- Separate core CI and Android host workflows. The Android workflow builds/publishes a signed ARM64 APK and verifies the manifest and packaged Khronos OpenXR loader.

## Manifest contract consumption (repository-source mode)

MyVR now has an optional source-integration path to the authoritative `TheSingularityWorkshop.Experiences.Contracts` project. Build with `WorkshopUseRepositorySources=true` when the sibling Experiences repository is checked out beside MyVR.

- `ExperienceManifestSnapshotParser` delegates JSON parsing and schema/identity validation to `ExperienceManifest.Parse`; it does not duplicate the Experiences schema.
- The MyVR snapshot preserves Experience metadata, every immutable artifact root (BundleId + exact version + SHA-256), and each semantic capability requirement/version interval. Multiple roots are never collapsed into one `ExperienceIdentity`.
- A dedicated CI job checks out the Experiences `development` source and builds/tests this adapter. The ordinary MyVR build remains independently buildable without sibling checkouts.
- No NuGet dependency or package version is added or published. The source reference is conditional and NuGet remains frozen.

This is the first manifest-consumption seam, not the complete manifest-to-running-Experience pipeline. It does not retrieve or verify artifact bytes, resolve provider ambiguity, materialize dependency closure, call FSM_COS, hand off a RuntimeAssembly to FSM_Execution, choose among hosts, or activate an Experience. Experiences #74 remains authoritative for the immutable published Experience identity/canonical-byte contract; FSM_COS and FSM_Execution retain their own composition/execution boundaries.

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
10. Uses `ImmersiveFrameSubmission` to validate stereo view order and per-eye image lifecycle. Native per-eye swapchains and runtime image enumeration are source-integrated; on renderable frames the host acquires, waits for, and releases one runtime-owned image per eye and records the operations in the portable guard. The guard separately requires each eye to be marked rendered while still acquired before projection preparation is allowed. Because no renderer is connected, the Android host does not mark either eye rendered, aborts the renderable frame after releasing both images, and submits zero layers.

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

This is the MyVR-owned device-observation half of the host boundary requested by [MyVR #47](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/issues/47). Its semantic effector, monotonic timestamp, named frame, metre position, confidence, and tracking-state fields align with the input fields consumed by Gestures' current `GestureSpatialObservation`; MyVR additionally retains source identity and orientation for host sequencing, diagnostics, and future orientation-aware contracts. Coordinate transforms and monotonic clock conversion happen in MyVR before an observation is offered to a consumer.

The actual evaluator adapter remains pending [CiAi #21](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/21), whose exact-commit dependency-policy gate is not yet implemented. No Gestures or FSM_UserIO project/package dependency is added until that gate and its authorization/evidence requirements pass. The current MyVR observation contract therefore remains independent and does not duplicate Gestures' target definitions, acceptance evaluator, or result states. A future adapter must map these already-normalized observations into the authoritative Gestures contract; it must not infer authorization, contact, or physical success from tracking data.

The current Android host does **not** yet populate this contract from live controller/hand tracking. The observation values and ordering guard are source-integrated and host-independent; native tracking acquisition, coordinate-frame calibration, timestamp conversion from the OpenXR runtime clock, and haptic/audio output remain pending. No FSM_UserIO or Gestures package dependency has been added.

## Runtime view-configuration and swapchain-selection contract

The portable core now models each runtime-reported primary-stereo view configuration with validated recommended/maximum image dimensions and sample counts. `ImmersiveSwapchainSelection.SelectPrimaryStereo` selects one common single-layer configuration to apply to the separate left- and right-eye swapchains, clamps dimensions to limits supported by both eyes, chooses a caller-preferred format only when the runtime reports it, and uses a common recommended sample count. Format identifiers remain opaque host/runtime tokens; no OpenXR or Vulkan enum enters MyVR.Core.

This portable selector is connected to the native Android host: it enumerates primary-stereo view descriptors and Vulkan formats, selects a common configuration, creates separate left/right OpenXR swapchains, enumerates runtime-owned `SwapchainImageVulkan2KHR` images, and performs per-renderable-frame acquire/wait/release for both eyes. Exact-head Android build and ARM64 APK packaging passed at [`7974cf7`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/7974cf7962c813b76bdab6c9af4bee5f166b4068) ([run #50462920731](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/50462920731)). No rendering or projection layer is submitted.

## Stereo frame contract

`ImmersiveView` and `ImmersiveFieldOfView` are SDK-neutral, validated values. They preserve left/right eye identity, position, normalized orientation, and OpenXR's asymmetric left/right/up/down FOV angles.

`ImmersiveFrameSubmission` is a portable guard for one primary-stereo frame. It validates frame begin, exactly two ordered views, per-eye image acquire/wait/release, projection-layer preparation, successful completion, and abort after releasing acquired images. It also handles `shouldRender=false` without allowing view, image, or layer work.

`ImmersiveFrameSubmission.MarkSwapchainImageRendered` now separates image release from successful rendering: each eye must be acquired, waited, marked rendered while still acquired, and released before `PrepareProjectionLayer` succeeds. Diagnostic abort frames may still acquire/wait/release without rendering, but they cannot be promoted to a projection layer. Tests cover render-before-wait, render-after-release, and both-eye render readiness.

The portable contract does not create native OpenXR swapchains or submit Vulkan commands. The Android host connects the guard to native per-eye acquire/wait/release operations, then aborts the renderable frame because no Vulkan draw or projection layer is submitted yet. The current native helper releases each eye image before the frame is aborted; the future renderer integration must split acquire/wait from release so GPU work can execute while the runtime image is still acquired, then mark rendering complete and release it.

## Not implemented yet

The current source does **not** implement:

- Projection-view construction, projection-layer submission, or non-empty `xrEndFrame` layers.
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
- MyVR owns the VR host, device lifecycle, OpenXR frame loop, presentation, spatial input observation, and delivery of semantic interaction intents. The owning Experience/domain remains authoritative for operation meaning, validation, state mutation, persistence, and outcomes.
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

The last verified exact-head source/build checkpoint before the subsequent documentation-only alignment is [`7974cf7`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/7974cf7962c813b76bdab6c9af4bee5f166b4068):

- [MyVR CI #50462920758](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/50462920758) — passed.
- [Quest 2 Android Host #50462920731](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/50462920731) — passed; Android ARM64 APK packaging, immersive manifest validation, and packaged OpenXR loader verification all succeeded.
- [Sith Policy #50462920744](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/50462920744) — evaluator executed successfully, but the repository remains NON-COMPLIANT with 16 branches instead of the required `development` + `master` pair.
- No branch was deleted or rewritten; branch cleanup remains owner-controlled.

Pages Preview [#48469477094](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48469477094) passed at site revision `038a297`; its artifact was inspected. This was an earlier artifact-only validation, not a Pages deployment. The current workflow deploys every `development` push; see [Pages Experience](PAGES_EXPERIENCE.md) for the current publication contract.

These results remain software and artifact evidence. They do not prove physical Quest runtime compatibility, live tracking, swapchain-backed rendering, non-empty projection-layer submission, or visible Moniker output.
