# Quest 2 Android host

**Status:** source-integrated bootstrap candidate; physical Quest 2 compatibility is not yet verified.

## Target and dependencies

- Standalone Meta Quest 2 / Android ARM64 target.
- .NET 10 Android host, referencing the portable .NET 8 MyVR core.
- Silk.NET OpenXR, OpenXR KHR extensions, and Vulkan bindings at 2.23.0.
- Khronos `openxr_loader_for_android` AAR version 1.1.62.
- Android, OpenXR, and Vulkan APIs remain in `src/MyVR.Quest2.Android`; they are not referenced by `src/MyVR.Core`.

## Implemented host bootstrap

The Android activity currently:

1. Loads `libopenxr_loader.so` and calls `xrInitializeLoaderKHR` with the JavaVM and Android Activity context before extension enumeration.
2. Requires `XR_KHR_android_create_instance` and `XR_KHR_vulkan_enable2`.
3. Creates the OpenXR instance and selects the head-mounted-display system.
4. Queries the runtime's Vulkan API version requirements.
5. Uses the OpenXR Vulkan enable2 extension to obtain the runtime-selected Vulkan physical device and create the logical device/graphics queue.
6. Creates an OpenXR session with the negotiated Vulkan graphics binding.
7. Processes OpenXR session-state events on the Android main looper. It starts only after both Android resume and OpenXR READY, ends on STOPPING, tracks visibility/focus and terminal loss/exit, and tears down acquired host resources in order.

This is meaningful loader/device/session bootstrap code. It is not yet an immersive rendering host.

## Not yet implemented

- Primary-stereo view configuration enumeration and view descriptors.
- OpenXR swapchain format/dimension/sample selection and swapchain creation.
- Frame pacing and submission: `xrWaitFrame`, `xrBeginFrame`, view location, swapchain acquire/wait/release, projection views/layer, and `xrEndFrame`.
- Vulkan render pass/pipeline, shader loading, vertex/index/material resource upload, and drawing into OpenXR-owned swapchain images.
- Renderer → Visualize resource resolution and a Visualize Vulkan backend that borrows the OpenXR-owned instance/device/queue.
- Controller/hand tracking, input, haptics, and spatial audio.
- Canonical Experience artifact resolution, default Experience 0 selection, and Moniker → Workshop Experience transition.

The current activity displays a diagnostic `TextView` that reports bootstrap status and explicitly lists missing rendering/input paths.

## Core lifecycle bridge status

The portable `DeviceSessionLifecycleBridge` is deterministic and tested, but the current Android activity does not consume it. The activity currently maintains its own Android/OpenXR state flags. Until the host uses one authoritative lifecycle model (or a deliberately specified adapter between the two), the portable bridge must not be described as the live Android host lifecycle source of truth.

## CI evidence

The repository workflows now separate:

- .NET 8 portable-core restore/build/test.
- .NET 10 Android ARM64 restore/build, signed APK publication, native OpenXR loader presence check, and APK artifact upload.

A passing CI run proves only that the tested source builds, its portable tests pass, and the expected native loader is packaged. It does not prove installation, launch, runtime extension support, Vulkan session compatibility, frame submission, or visual output on a physical Quest 2.

## Path to a physical headset test

Before requesting headset time:

1. Unify the Android activity and portable session lifecycle contract.
2. Implement and test stereo view/projection data and the complete swapchain image lifecycle.
3. Implement a frame-safe OpenXR loop and actual projection-layer submission.
4. Implement the Moniker's Vulkan rendering path using the OpenXR-negotiated device and swapchain.
5. Resolve Experience 0 and the distinct Workshop Experience through canonical Experiences identity/artifact contracts; implement the explicit transition.
6. Add package/shader/asset verification and a desktop/headless harness for the maximum testable rendering path.
7. Verify all deterministic and exact-head CI gates; leave only device/runtime compatibility and visual confirmation for the headset.

No emulator or CI workflow can guarantee physical Quest 2 compatibility. The device test remains the final integration gate, not the next development step.
