# Quest 2 Android host

**Status:** source-integrated OpenXR session and empty-frame candidate; physical Quest 2 compatibility is not yet verified.

## Target and dependencies

- Standalone Meta Quest 2 / Android ARM64 target.
- .NET 10 Android host, referencing the portable .NET 10 MyVR core and .NET 10 test suite.
- Silk.NET OpenXR, OpenXR KHR extensions, and Vulkan bindings at 2.23.0.
- Khronos `openxr_loader_for_android` AAR version 1.1.62.
- The Quest manifest declares `com.oculus.permission.HAND_TRACKING` and the optional `oculus.software.handtracking` feature (`required=false`), preserving installability when hands are unavailable while the interaction target remains hand-first.
- Android, OpenXR, and Vulkan APIs remain in `src/MyVR.Quest2.Android`; they are not referenced by `src/MyVR.Core`.

## Implemented host path

The Android activity currently:

1. Loads `libopenxr_loader.so` and calls `xrInitializeLoaderKHR` with the JavaVM and Android Activity context before extension enumeration.
2. Requires `XR_KHR_android_create_instance` and `XR_KHR_vulkan_enable2`.
3. Creates the OpenXR instance and selects the head-mounted-display system.
4. Queries the runtime's Vulkan API version requirements.
5. Uses OpenXR Vulkan enable2 to obtain the runtime-selected Vulkan physical device and create the logical device/graphics queue.
6. Creates an OpenXR session with the negotiated Vulkan graphics binding and a LOCAL reference space.
7. Processes OpenXR session-state events on a dedicated Android `HandlerThread`; it begins the session only after both Android resume and OpenXR READY, ends on STOPPING, tracks visibility/focus and terminal loss/exit, and tears down acquired host resources in order.
8. Runs the OpenXR frame cadence on the XR worker while the session is running: `xrWaitFrame`, `xrBeginFrame`, and `xrEndFrame`. The event pump immediately schedules the next iteration after the runtime-paced frame; it uses a modest delayed poll while the session is not running.
9. For renderable frames, calls `xrLocateViews` for `PRIMARY_STEREO` at the predicted display time in the LOCAL space, requires exactly two views and valid position/orientation flags, and copies each eye pose and asymmetric FOV into the portable `ImmersiveView` contract.
10. Uses `ImmersiveFrameSubmission` to validate frame state and stereo-view ordering. The current diagnostic frame intentionally aborts its portable render-work path and ends the native OpenXR frame with zero layers.
11. The current source candidate enumerates runtime primary-stereo view descriptors and Vulkan swapchain formats, applies `ImmersiveSwapchainSelection`, creates separate left/right color-attachment swapchains, and enumerates their `SwapchainImageVulkan2KHR` images. Swapchains are destroyed before the session during ordered teardown.
12. On renderable frames, the host acquires and waits for both runtime-owned eye images before releasing either one, validates each native image index against the enumerated image count, and records the lifecycle in `ImmersiveFrameSubmission`. The interval while both images remain acquired is the reserved Renderer/Visualize draw window. No GPU draw occurs there yet: the host releases both images without calling `MarkSwapchainImageRendered`, so the portable guard continues to reject projection-layer preparation and the host submits zero layers.

The frame loop and stereo view/image lifecycle are real source integrations, but the host still displays a diagnostic Android `TextView`; no visible Experience is rendered.

## Current rendering boundary

The portable core includes `ImmersiveViewConfiguration` and `ImmersiveSwapchainSelection`, which validate runtime-reported per-eye limits and select a common single-layer configuration for separate left/right swapchains. The Android source candidate now enumerates native primary-stereo descriptors and Vulkan formats, applies the selector, creates the per-eye swapchains, and enumerates their runtime-owned Vulkan images. Candidate source: [`3fb8cb7`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/3fb8cb71e1505772a278c9dcdb26263c0da3abad). Exact-head Android build and ARM64 APK packaging passed at `9953c87` in [run #48468953388](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48468953388).

<badge>Implemented</badge> Runtime-paced `xrWaitFrame` / `xrBeginFrame` / `xrEndFrame` cadence and primary-stereo `xrLocateViews` for renderable frames.

<badge>Source candidate</badge> Native primary-stereo view/format enumeration, common selection, separate left/right swapchain creation, runtime Vulkan image enumeration, and per-renderable-frame acquisition/wait of both eye images before either is released. Commit `d32505c` creates the two-eye renderer insertion window; no draw is issued and no eye is marked rendered. The portable frame guard therefore continues to reject projection preparation.

<badge>Pending</badge> Projection-view/layer construction, Vulkan drawing into acquired images, and non-empty layer submission.

<badge>Pending</badge> Vulkan render pass/pipeline, shader loading, vertex/index/material resource upload, and drawing into OpenXR-owned swapchain images.

<badge>Pending</badge> Renderer → Visualize resource resolution and a Visualize Vulkan backend that borrows the OpenXR-owned instance/device/queue with explicit ownership and synchronization.

<badge>Partial</badge> The portable core now validates timestamped, confidence-bearing spatial pose observations, named coordinate-frame transforms, tracking-loss states, and per-effector ordering. The Android host now enables `XR_EXT_hand_tracking` when advertised, resolves its native entry points without adding a package, creates left/right session-owned hand trackers, and calls `xrLocateHandJointsEXT` for the 26-joint default set at each renderable frame's predicted display time in the same LOCAL space as the eye views. It now converts the 26 native joint slots into SDK-neutral `HandJointObservation` values in the named `openxr.local` frame, uses the predicted display time as the monotonic nanosecond timestamp, maps OpenXR validity/tracked flags into `Tracked` / `NotTracked` / `Lost`, and sends the poses through `SpatialObservationSequence` so duplicate or out-of-order samples are rejected. An inactive hand publishes explicit `Lost` observations rather than reusing stale positions. The current adapter still has no consumer/render path for these observations: it does **not yet** render hand meshes, drive shared Gestures/FSM_UserIO semantics, or submit a projection layer. Haptics and spatial audio remain pending.

<badge>Pending</badge> Canonical Experience artifact resolution, default Experience 0 selection, and Moniker → Workshop Experience transition.

The host's frame loop is not a scene renderer, and an empty `xrEndFrame` is not visual presentation.

## Core lifecycle bridge status

The Android activity creates a `DeviceRuntimeSession` after OpenXR session creation and connects `DeviceSessionLifecycleBridge` to the real host event path:

- Android `OnResume` / `OnPause` map to `HostResumed` / `HostPaused`.
- OpenXR READY / successful `xrBeginSession` / STOPPING map to `RuntimeReady` / `RuntimeRunning` / `RuntimeStopping`.
- Instance loss, session loss, EXITING, and ordered teardown map to `RuntimeLost`.

The device runtime session is independent of Experience identity; canonical Experience resolution can occur later without blocking host lifecycle tracking. Native OpenXR state remains in the Android host for SDK precondition checks.

## Current exact-head evidence

At exact development revision [`7974cf7`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/7974cf7962c813b76bdab6c9af4bee5f166b4068), all three repository workflows ran against that commit:

- [MyVR CI #50462920758](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/50462920758) — passed.
- [Quest 2 Android Host #50462920731](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/50462920731) — passed; Android ARM64 APK build/package, immersive manifest, and packaged OpenXR loader checks succeeded.
- [Sith Policy #50462920744](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/50462920744) — evaluator executed successfully, but policy status remains NON-COMPLIANT: 16 branches exist instead of exactly `development` + `master`.
- No branch was deleted or rewritten; cleanup remains owner-controlled.

This checkpoint includes a documentation-only ServerApp companion-boundary clarification after the native swapchain implementation. It does not represent a new renderer or projection-layer integration.

The spatial observation lookup normalizes source and effector identifiers on insertion and retrieval; deterministic regression coverage verifies whitespace-normalized lookup. This is portable-core behavior and does not imply live Quest tracking.

Pages Preview [#48469477094](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48469477094) passed at site revision `038a297`; its artifact was inspected. That historical workflow uploaded a review artifact only. The current workflow deploys every `development` push; see [Pages Experience](PAGES_EXPERIENCE.md).

These workflow results establish software build/test/package evidence. They do not execute the APK on a physical headset, prove runtime extension support, prove a projection layer was submitted, or prove visible output.

## Path to the first visible Experience

1. Native primary-stereo view/format enumeration, common selection, separate left/right swapchain creation, Vulkan image enumeration, and a two-eye acquire/wait window before release are source-integrated at `d32505c`; exact-head CI evidence is pending.
2. Build the Vulkan presentation path against the OpenXR-negotiated device and OpenXR-owned swapchain images. Construct projection views from the located poses/FOV and acquired image subresources; submit a non-empty projection layer only after both eye images have completed GPU rendering and have been released correctly.
3. Integrate Renderer draw intent with Visualize resource resolution and prove borrowed-context ownership, image-layout transitions, queue synchronization, resource lifetime, and per-eye completion.
4. Resolve canonical Experience 0 and the distinct Workshop Experience through Experiences identity/artifact contracts; implement the explicit transition.
5. Add asset/shader packaging checks and a desktop/headless harness for the maximum testable rendering path.
6. Verify deterministic and exact-head CI gates; leave physical Quest compatibility and visual confirmation as the final owner-device gate.

No emulator or CI workflow can guarantee physical Quest 2 compatibility. Do not request headset setup until the software path can show the Workshop Moniker rather than the diagnostic bootstrap screen.

## Owner-directed next playable milestone — ConstructorBots, hand-first

The immediate MyVR product target is now the ConstructorBots Foundry vertical slice, not completion of the entire Workshop architecture. It must be a native MyVR Quest 2 application and must use tracked hands as the primary interaction surface; a controller-only port is not acceptance. The canonical Workshop Moniker remains the intended arrival when Experiences provides immutable identity and the shared resolver path. Until then, a development-only Foundry fixture must be visibly labelled and must not invent canonical Experience identity.

The first physical play loop is: visible stereo Worksite → visible tracked hands → approach the workcell → point/pinch to inspect → deliberate hand confirmation → existing ConstructorBots delivery/dispatch/working/completed lifecycle and authoritative output.

The current Android host does **not** yet acquire live hand joints, render hands or the Worksite, or submit a projection layer. The portable spatial-observation contract is not a substitute for native OpenXR hand acquisition. Follow [Quest 2 hand-first interaction](QUEST2_HAND_INTERACTION.md) for extension negotiation, predicted-time joint sampling, validity/confidence/tracking-loss handling, shared semantic interpretation, and acceptance evidence. Tracking/focus/session loss must release held interactions; a gesture never bypasses ConstructorBots' station authorization or Simulation validation.

When paired, AnyApp is the preferred optional local desktop peer for bounded heavy, non-frame-critical work. It may provide artifact caching/materialization, persistence/indexing, content preparation, larger simulation batches, and supported desktop CPU/GPU computation. MyVR must remain independently launchable and keep hand tracking, immediate interaction, and every XR frame local. ServerApp remains the optional governed remote-compute host. Desktop pairing is deferred until there is a software candidate worth installing.
