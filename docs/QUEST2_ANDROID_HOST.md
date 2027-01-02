# Quest 2 Android host

**Status (2027-01-01):** the Visualize-backed stereo smoke path is source-integrated and the exact-head ARM64 signed APK build has passed. Physical Quest 2 pixel confirmation remains the next gate.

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
10. Uses `ImmersiveFrameSubmission` to validate both eyes' acquire, wait, render, fence-completion, release, and projection-preparation transitions. A projection layer is prepared only after both eye draws have completed and both runtime images have been released.
11. Enumerates runtime primary-stereo view descriptors and Vulkan swapchain formats, applies `ImmersiveSwapchainSelection`, explicitly chooses 1x sampling for the current renderer, creates separate left/right color-attachment swapchains, and enumerates their `SwapchainImageVulkan2KHR` images. Swapchains are destroyed before the session during ordered teardown.
12. On renderable frames, the host acquires and waits for both runtime-owned eye images, creates generation/index-scoped Visualize borrowed targets, renders a shared world-space smoke triangle with each eye's located pose/FOV, waits for both Visualize fences, releases both images, and submits a real two-view OpenXR projection layer.

The frame loop and stereo view/image lifecycle are real source integrations, but the host still displays a diagnostic Android `TextView`; no visible Experience is rendered.

## Current rendering boundary

MyVR source-references `TheSingularityWorkshop.Visualize.GPU.Vulkan` directly. The Quest Android build checks out Visualize, FSM_API, and MicroBundleDomain source; it does not publish or consume a Visualize NuGet package.

The host passes the exact OpenXR-negotiated Vulkan instance, physical device, logical device, graphics queue, queue family, and one shared synchronization gate into `VulkanBorrowedDeviceContext`. Each eye swapchain maintains generation/index-specific acquisition leases. Visualize creates its own color image view and paired device-local depth attachment, renders into the runtime-owned color image without taking ownership of it, and returns only after its fence signals. MyVR releases each image only after the corresponding completion and submits projection views from the exact `xrLocateViews` poses and FOVs.

The first workload is one shared world-space triangle placed and oriented from the initial stereo pose. Both eyes use the same world transform with their own view/projection matrices, so the triangle should remain fixed in the room as the user moves their head. Visualize reuses its graphics pipeline and small immutable workload buffers across eyes and frames. This is deliberately diagnostic geometry—not a canonical Experience, the Workshop Moniker, or the ConstructorBots Foundry scene.

**Build evidence:** MyVR exact-head CI passed 114/114 tests and the Experiences manifest source-contract check. The exact-head Quest Android workflow produced a signed ARM64 APK and verified the Quest/OpenXR manifest markers, ARM64 OpenXR loader, and both compiled Visualize shader assets. The APK artifact is available from [Quest Android Host run #53227203083](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/53227203083).

**Still unverified:** the APK has not yet been run on a physical Quest 2. No physical headset pixel proof is claimed. Renderer-produced production workloads, canonical Experience identity/Moniker resolution, visible hand rendering, and the ConstructorBots Foundry interaction loop remain future gates.
## Core lifecycle bridge status

The Android activity creates a `DeviceRuntimeSession` after OpenXR session creation and connects `DeviceSessionLifecycleBridge` to the real host event path:

- Android `OnResume` / `OnPause` map to `HostResumed` / `HostPaused`.
- OpenXR READY / successful `xrBeginSession` / STOPPING map to `RuntimeReady` / `RuntimeRunning` / `RuntimeStopping`.
- Instance loss, session loss, EXITING, and ordered teardown map to `RuntimeLost`.

The device runtime session is independent of Experience identity; canonical Experience resolution can occur later without blocking host lifecycle tracking. Native OpenXR state remains in the Android host for SDK precondition checks.

## Latest exact-head evidence — 2027-01-01

Latest verified application-source head: [`f5a95b24c022733d5c0ac28cfc5a82733057fc81`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/f5a95b24c022733d5c0ac28cfc5a82733057fc81). The current `development` head [`2b3a6e80d2e21e5244ef06c31c323a8c0e3c5320`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/2b3a6e80d2e21e5244ef06c31c323a8c0e3c5320) consists of documentation-only follow-ups after that verified application-source commit.

- [MyVR CI #53227203192](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/53227203192) — passed; **114/114** MyVR.Core tests passed and the Experiences manifest source-contract job passed.
- [Quest 2 Android Host #53227203083](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/53227203083) — passed on the exact MyVR head. Produced the signed ARM64 APK `org.thesingularityworkshop.myvr.quest2`. Manifest checks passed for Quest VR/OpenXR categories and Quest 2 device marker. APK checks passed for `lib/arm64-v8a/libopenxr_loader.so`, `assets/triangle.vert.spv`, and `assets/triangle.frag.spv`.
- [Sith Policy #53227203081](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/53227203081) — passed.
- [MyVR GitHub Pages #53227203387](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/53227203387) — validation, artifact packaging, and deployment passed.

APK artifact: `myvr-quest2-android-arm64-apk`, artifact ID `18436902781`, expires 2027-01-09. SHA-256 of the extracted signed APK: `e4f407c4e429e060f86a90a877be7d0e48b0bed2ec623c78382439ca9dad7e49`.

The Android workflow checked out Visualize source commit [`6bd1420e0b46b7317113f42b937586ef11a443d5`](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/commit/6bd1420e0b46b7317113f42b937586ef11a443d5), plus FSM_API commit `9d39eb4dc7605ff82dcfee31c34d7f0d0a5c3651` and the MicroBundleDomain `development` source. The Visualize production project compiled as part of the Android build. Visualize's newer development head [`d955165a`](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/commit/d955165a) then passed 318/318 tests, the GUI/SVG integration test, Vulkan software-transfer proof, Drone Construction frame proof, Observer-driven Renderer proof, and Capsule Clinic proof. Visualize Sith Policy still fails because its repository has four branches; no branch was altered.

No branch was deleted, merged, or rewritten. NuGet remains frozen. These results prove exact-head source compilation, portable tests, Android packaging, and APK contents—not physical Quest runtime compatibility or visible headset output.
## Path to the first visible Experience

1. Install the signed ARM64 APK on Quest 2 and confirm the smoke triangle appears in both eyes and remains anchored in world space during head movement. Capture the first physical runtime/log evidence.
2. Replace the diagnostic workload with Renderer-produced draw intent while preserving Experiences as the authority for canonical identity, authored semantics, and shared state. [Experiences #74](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/74) remains the publication-identity gate; do not add a local MyVR resolver or fake canonical IDs.
3. Add visible tracked-hand presentation and verify tracking/focus/session loss releases held interactions. Keep shared Gestures/FSM_UserIO semantics in their owning repositories.
4. Resolve the canonical Workshop Moniker and Foundry Experience through Experiences contracts, then complete the [ConstructorBots #40](https://github.com/TrentBest/ConstructorBots/issues/40) playable loop: inspect Worksite, dispatch BOT-01 through `workshop.construction.machine-dispatch`, and observe authoritative lifecycle/output.
## Visualize stereo smoke path — source integration and APK build complete

The Android host now has a source dependency on `TheSingularityWorkshop.Visualize.GPU.Vulkan`. Its build workflow checks out Visualize plus the FSM_API and MicroBundleDomain source dependencies; no NuGet package is published or consumed for this bridge.

The host passes the Vulkan instance, runtime-selected physical device, logical device, graphics queue, queue family, and one shared synchronization gate into `VulkanBorrowedDeviceContext`. For each OpenXR swapchain generation and image index, it maintains an acquisition lease, creates a Visualize-owned image view and depth attachment, and disposes those Visualize-owned resources before the host destroys the corresponding swapchain.

The first visible candidate is a bright triangle positioned two metres in front of each located eye. The Android workflow compiles the existing Visualize triangle shaders into APK assets. MyVR renders both eyes through `RenderBorrowedAsync`, waits for its completion result, releases both images, and constructs the projection views from the exact `xrLocateViews` poses and FOVs.

**Verification status:** exact-head MyVR CI and signed ARM64 APK build passed; the APK contains the Visualize shaders and ARM64 OpenXR loader. This does not establish a live OpenXR runtime or Quest 2 pixel proof. Do not treat the smoke triangle as the canonical Workshop/Foundry scene. The next acceptance checkpoint is physical headset observation showing the triangle remains stable as the user moves their head.

## Owner-directed next playable milestone — ConstructorBots, hand-first

The immediate MyVR product target is now the ConstructorBots Foundry vertical slice, not completion of the entire Workshop architecture. It must be a native MyVR Quest 2 application and must use tracked hands as the primary interaction surface; a controller-only port is not acceptance. The canonical Workshop Moniker remains the intended arrival when Experiences provides immutable identity and the shared resolver path. Until then, a development-only Foundry fixture must be visibly labelled and must not invent canonical Experience identity.

The first physical play loop is: visible stereo Worksite → visible tracked hands → approach the workcell → point/pinch to inspect → deliberate hand confirmation → existing ConstructorBots delivery/dispatch/working/completed lifecycle and authoritative output.

The Android host now negotiates `XR_EXT_hand_tracking` when advertised, creates session-owned left/right trackers, samples the 26-joint set at predicted display time, and publishes SDK-neutral observations with explicit validity/tracking-loss state. This is source/build evidence, not proof that the extension works on a physical Quest 2. Visible hand rendering and semantic interaction remain unimplemented. Follow [Quest 2 hand-first interaction](QUEST2_HAND_INTERACTION.md) for shared semantic interpretation and acceptance evidence. Tracking/focus/session loss must release held interactions; a gesture never bypasses ConstructorBots' station authorization or Simulation validation.

When paired, AnyApp is the preferred optional local desktop peer for bounded heavy, non-frame-critical work. It may provide artifact caching/materialization, persistence/indexing, content preparation, larger simulation batches, and supported desktop CPU/GPU computation. MyVR must remain independently launchable and keep hand tracking, immediate interaction, and every XR frame local. ServerApp remains the optional governed remote-compute host. Desktop pairing is deferred until there is a software candidate worth installing.
