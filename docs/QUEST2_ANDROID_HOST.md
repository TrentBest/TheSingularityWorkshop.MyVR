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

The frame loop and stereo view acquisition are real source integrations, but the host still displays a diagnostic Android `TextView`; no visible Experience is rendered.

## Current rendering boundary

The portable core now includes `ImmersiveViewConfiguration` and `ImmersiveSwapchainSelection`, which validate runtime-reported per-eye limits and select a common single-layer configuration for separate left/right swapchains. This selector is deterministic and graphics-SDK-neutral; the Android host has not yet enumerated native descriptors/formats or applied the selection to actual swapchains.

<badge>Implemented</badge> Runtime-paced `xrWaitFrame` / `xrBeginFrame` / `xrEndFrame` cadence and primary-stereo `xrLocateViews` for renderable frames.

<badge>Pending</badge> Primary-stereo view-configuration enumeration, swapchain format/dimension/sample selection, swapchain creation, image enumeration, acquire/wait/release, projection-view/layer construction, and non-empty layer submission.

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

## Exact-head CI evidence

At the prior portable stereo-selection revision [`7481a64`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/7481a64bee4c612bfcca7e246b0bbc4d809cb5dc), [MyVR CI #47987343877](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/47987343877) and [Quest 2 Android Host #47987343841](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/47987343841) passed. Documentation checkpoint [`c757f8b`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/c757f8b5425c2a79a3c7ced89988face2f11ead1) also passed [MyVR CI #48010987375](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48010987375), [Quest 2 Android Host #48010987428](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48010987428), and [Sith Policy #48010987360](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48010987360).

The new spatial observation core is in [`5940ee4`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/5940ee4134d3a26d0b0ffddbea6fbfa4fef28eed), with deterministic tests in [`0575352`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/057535261a333d8769696929946a5dcb09e8b656) and a floating-point assertion tolerance correction in [`0e50bb7`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/0e50bb75c16200e6937f7a960bb2c486a30bdcff). The first core run compiled successfully but failed one exact Vector3 equality assertion (89/90 passed); the assertion now uses a 1e-5 metre tolerance.

Corrected core CI [#48202353873](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48202353873) and Android host build [#48202353781](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48202353781) were queued. The subsequent documentation head [`9915b59`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/9915b5905f16b447b27fcae9c8fa16b4179aedcf) has exact-head [MyVR CI #48202393226](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48202393226) and [Quest 2 Android Host #48202393109](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48202393109) queued. Do not report the spatial increment as CI-green until those runs complete.

The refreshed Arrival Bay review artifact passed [Pages Preview #48202155544](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48202155544) (6,487 bytes; SHA-256 `b3b519cd9e802c4ffb39771f41b5f47053183ff75d31827b4a63c830311826be`; expires 2026-12-23). It is not a Pages deployment. [Sith Policy #48202155478](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48202155478) completed successfully, but 16 branches remain; the exact `development` + `master` inventory is still not satisfied and no branch was deleted.

The Android workflow validates restore/build, ARM64 APK packaging, and native OpenXR loader/manifest checks. It does not execute the APK on a headset, prove runtime extension support, prove a frame was accepted by a physical runtime, or prove visible output.

## Path to the first visible Experience

1. Enumerate runtime-supported primary-stereo view descriptors and select compatible swapchain dimensions, format, and sample count.
2. Create the stereo swapchain(s), enumerate their images, and implement exception-safe acquire/wait/release around every renderable frame.
3. Construct projection views from the located poses/FOV and acquired image subresources; submit a projection layer only after both eye images have been rendered and released correctly.
4. Build the Vulkan presentation path against the OpenXR-negotiated device and OpenXR-owned swapchain images. Do not create an unrelated Vulkan device.
5. Integrate Renderer draw intent with Visualize resource resolution and prove borrowed-context ownership/synchronization.
6. Resolve canonical Experience 0 and the distinct Workshop Experience through Experiences identity/artifact contracts; implement the explicit transition.
7. Add asset/shader packaging checks and a desktop/headless harness for the maximum testable rendering path.
8. Verify deterministic and exact-head CI gates; leave physical Quest compatibility and visual confirmation as the final owner-device gate.

No emulator or CI workflow can guarantee physical Quest 2 compatibility. Do not request headset setup until the software path can show the Workshop Moniker rather than the diagnostic bootstrap screen.
