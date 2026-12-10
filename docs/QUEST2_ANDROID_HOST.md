# Quest 2 Android host

**Status:** source-integrated OpenXR session and empty-frame candidate; physical Quest 2 compatibility is not yet verified.

## Target and dependencies

- Standalone Meta Quest 2 / Android ARM64 target.
- .NET 10 Android host, referencing the portable .NET 8 MyVR core.
- Silk.NET OpenXR, OpenXR KHR extensions, and Vulkan bindings at 2.23.0.
- Khronos `openxr_loader_for_android` AAR version 1.1.62.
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
12. On renderable frames, the host acquires, waits for, and releases one runtime-owned image per eye, validates the native image index against the enumerated image count, and records the lifecycle in `ImmersiveFrameSubmission`. The portable guard now requires `MarkSwapchainImageRendered` for both eyes, after wait and before release, before it will prepare a projection layer. The Android host does not call this render-completion gate yet; it still submits zero projection layers.

The frame loop and stereo view acquisition are real source integrations, but the host still displays a diagnostic Android `TextView`; no visible Experience is rendered.

## Current rendering boundary

The portable core includes `ImmersiveViewConfiguration` and `ImmersiveSwapchainSelection`, which validate runtime-reported per-eye limits and select a common single-layer configuration for separate left/right swapchains. The Android source candidate now enumerates native primary-stereo descriptors and Vulkan formats, applies the selector, creates the per-eye swapchains, and enumerates their runtime-owned Vulkan images. Candidate source: [`3fb8cb7`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/3fb8cb71e1505772a278c9dcdb26263c0da3abad). Exact-head Android build verification for this native integration is still pending.

<badge>Implemented</badge> Runtime-paced `xrWaitFrame` / `xrBeginFrame` / `xrEndFrame` cadence and primary-stereo `xrLocateViews` for renderable frames.

<badge>Source candidate</badge> Native primary-stereo view/format enumeration, common selection, separate left/right swapchain creation, runtime Vulkan image enumeration, and per-renderable-frame acquire/wait/release for both eyes. Exact-head build verification is pending. The portable frame guard also requires both eye images to be marked rendered before projection preparation; the host does not yet have a renderer to satisfy that gate.

<badge>Pending</badge> Projection-view/layer construction, Vulkan drawing into acquired images, and non-empty layer submission.

<badge>Pending</badge> Vulkan render pass/pipeline, shader loading, vertex/index/material resource upload, and drawing into OpenXR-owned swapchain images.

<badge>Pending</badge> Renderer → Visualize resource resolution and a Visualize Vulkan backend that borrows the OpenXR-owned instance/device/queue with explicit ownership and synchronization.

<badge>Partial</badge> The portable core now validates timestamped, confidence-bearing spatial pose observations, named coordinate-frame transforms, tracking-loss states, and per-effector ordering. The Android host does not yet acquire live OpenXR controller/hand poses or feed this contract; haptics and spatial audio remain pending.

<badge>Pending</badge> Canonical Experience artifact resolution, default Experience 0 selection, and Moniker → Workshop Experience transition.

The host's frame loop is not a scene renderer, and an empty `xrEndFrame` is not visual presentation.

## Core lifecycle bridge status

The Android activity creates a `DeviceRuntimeSession` after OpenXR session creation and connects `DeviceSessionLifecycleBridge` to the real host event path:

- Android `OnResume` / `OnPause` map to `HostResumed` / `HostPaused`.
- OpenXR READY / successful `xrBeginSession` / STOPPING map to `RuntimeReady` / `RuntimeRunning` / `RuntimeStopping`.
- Instance loss, session loss, EXITING, and ordered teardown map to `RuntimeLost`.

The device runtime session is independent of Experience identity; canonical Experience resolution can occur later without blocking host lifecycle tracking. Native OpenXR state remains in the Android host for SDK precondition checks.

## Current exact-head evidence

At development revision [`24fb724`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/24fb724adc55341d980c91a2e51c3a18e392b20b):

- [MyVR CI #48237288607](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48237288607) — succeeded.
- [Quest 2 Android Host #48237288679](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48237288679) — succeeded.
- [Sith Policy #48237288611](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48237288611) — succeeded.
- The live branch inventory is 16, above the required `development` + `master` pair. No branch was deleted or rewritten; cleanup remains owner-controlled.

The spatial observation lookup now normalizes source and effector identifiers on both insertion and retrieval; the regression test covers surrounding whitespace. This is portable-core behavior and does not imply live Quest tracking.

The Pages preview artifact previously passed at [#48202155544](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48202155544), but that artifact predates the current five-station walkthrough. The current checkpoint [15441aa](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/15441aa7aefe8712027da647c1421a523ffd0d47) has queued exact-head MyVR CI [#48452703980](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48452703980), Quest 2 Android Host [#48452703913](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48452703913), and Pages Preview [#48452703919](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48452703919), plus pending Sith Policy [#48452703928](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48452703928). These are not yet pass results. The Pages workflow validates and uploads a review artifact only; no Pages deployment has been performed.

These workflow results establish exact-head software build/test/package and policy evidence. They do not execute the APK on a physical headset, prove runtime extension support, prove a projection layer was submitted, or prove visible output.

## Path to the first visible Experience

1. Native primary-stereo view/format enumeration, common selection, separate left/right swapchain creation, Vulkan image enumeration, and per-renderable-frame acquire/wait/release are source-integrated; exact-head Android build verification remains pending.
2. Construct projection views from located poses/FOV and acquired image subresources; submit a projection layer only after both eye images have been rendered and released correctly.
3. Construct projection views from the located poses/FOV and acquired image subresources; submit a projection layer only after both eye images have been rendered and released correctly.
4. Build the Vulkan presentation path against the OpenXR-negotiated device and OpenXR-owned swapchain images. Do not create an unrelated Vulkan device.
5. Integrate Renderer draw intent with Visualize resource resolution and prove borrowed-context ownership/synchronization.
6. Resolve canonical Experience 0 and the distinct Workshop Experience through Experiences identity/artifact contracts; implement the explicit transition.
7. Add asset/shader packaging checks and a desktop/headless harness for the maximum testable rendering path.
8. Verify deterministic and exact-head CI gates; leave physical Quest compatibility and visual confirmation as the final owner-device gate.

No emulator or CI workflow can guarantee physical Quest 2 compatibility. Do not request headset setup until the software path can show the Workshop Moniker rather than the diagnostic bootstrap screen.
