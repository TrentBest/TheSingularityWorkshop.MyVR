![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

# Quest 2 Android host bootstrap

## Purpose

This project is the first deployable Android application experiment for the standalone Quest 2 target. It is deliberately separate from `MyVR.Core`: Android lifecycle, OpenXR bindings, and native loader packaging belong to the device host, not the portable session contract.

## Current slice

- Targets `net10.0-android` and packages only the `arm64-v8a` ABI.
- References the existing `net8.0` `MyVR.Core` project without changing its target or dependencies.
- Uses Silk.NET OpenXR, KHR extension, and Vulkan 2.23.0 bindings.
- Includes the Khronos `openxr_loader_for_android` 1.1.62 AAR from Maven Central.
- Declares Meta's immersive-HMD Android launcher intent filter.
- CI publishes a signed APK, verifies `lib/arm64-v8a/libopenxr_loader.so`, and uploads the APK artifact.
- The Android Activity obtains the JavaVM and Activity JNI handle, resolves `xrInitializeLoaderKHR` through `xrGetInstanceProcAddr` with a null instance, and calls it before extension enumeration.
- It enumerates runtime extensions and requires both `XR_KHR_android_create_instance` and `XR_KHR_vulkan_enable2`.
- It creates an OpenXR instance with `XrInstanceCreateInfoAndroidKHR`, requests the head-mounted-display system, and queries the runtime's minimum/maximum Vulkan API version through `xrGetVulkanGraphicsRequirements2KHR`.
- It creates a Vulkan instance through `xrCreateVulkanInstanceKHR`, asks OpenXR for the runtime-selected physical device, selects a graphics queue family, creates the Vulkan device through `xrCreateVulkanDeviceKHR`, and creates an OpenXR session with `XrGraphicsBindingVulkan2KHR`.

The loader, Android instance creation, Vulkan instance/device creation, and OpenXR session-creation paths are implemented in the Android host. The Activity now polls OpenXR events on the Android main looper, begins the session on `READY`, ends it on `STOPPING`, and reports `VISIBLE` and `FOCUSED` states. On `LOSS_PENDING` or `EXITING`, it stops polling and destroys the terminal session without calling `xrEndSession`. On the instance-level `INSTANCE_LOSS_PENDING` event, it stops polling and finishes the Android Activity so normal teardown can retire the native resources; the instance/Vulkan resources remain available for orderly Activity teardown. If session destruction fails, dependent resources remain retained. Session recreation is not implemented; after `LOSS_PENDING`, the host requires Activity restart for a fresh initialization. On `EXITING`, the host retires the session and leaves the non-XR Activity available to display the terminal status. The event pump is stopped during Activity destruction. If event polling or a session lifecycle operation throws, the host now stops the pump and finishes the Activity so the normal ordered teardown runs instead of leaving a live session without event processing. Teardown destroys the session directly rather than calling `xrEndSession` outside the runtime's `STOPPING` transition; OpenXR permits `xrDestroySession` in any session state. If session destruction fails, teardown retains dependent Vulkan and OpenXR resources instead of invalidating handles that may still be live. Android lifecycle now tracks the Activity's resumed state. If the runtime reports `READY` before the first `OnResume`, `xrBeginSession` is deferred until both the session is `READY` and the Activity is resumed. `OnPause` records the Activity as not resumed but does not call `xrEndSession` or request session exit; the host waits for the runtime's `STOPPING` event and ends the session there. This follows the lifecycle pattern in [Meta's OpenXR sample framework](https://github.com/meta-quest/Meta-OpenXR-SDK/blob/main/Samples/SampleXrFramework/Src/XrApp.cpp), which updates its resumed flag from Android pause/resume commands, asserts that `READY` is handled while resumed, and handles `STOPPING` through `xrEndSession`. Physical Quest 2 validation remains outstanding. CI verifies compilation and APK packaging only; it does **not** execute these calls on a device. The host still does **not** create a swapchain, submit frames, render the Workshop moniker, or process controller input. A successful APK build/package check is not proof of runtime initialization.

## Validation boundary

The portable core has hardware-free automated tests. The Android host is built and packaged by CI for the ARM64 Android target, including verification that the Khronos OpenXR loader is present in the APK. These checks establish compile-time and packaging integrity only.

They do not prove that the Quest runtime loads the native library, accepts the requested extensions, selects an HMD system, creates Vulkan resources, creates an OpenXR session, or follows the expected lifecycle on a headset. Those remain physical-device checks in the first test below.

## Why .NET 10 Android

The Khronos loader is distributed as an Android AAR. The `AndroidMavenLibrary` build item that resolves Maven artifacts is available in .NET 9 and later, so this host uses the current .NET 10 Android target while continuing to consume the portable .NET 8 core. The Android project does not force a framework upgrade on `MyVR.Core`.

The AAR packages `libopenxr_loader.so`. The host explicitly loads that exact library name and supplies Silk.NET with a native context backed by its exports; Silk.NET's default Android search name includes a `.so.1` suffix and does not match the AAR's packaged filename.

## Deferred physical-device test — do not run yet

**Owner setup is intentionally blocked at this stage.** The current candidate has no projection swapchain, frame submission, or moniker renderer. A successful APK build is not the result the owner asked to see.

Do not ask the owner to enable Developer Mode, install Android platform-tools, connect the headset, install the APK, or configure the runtime until [issue #42](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/issues/42) is complete and the pre-device checks are green.

After that gate is declared ready, the ARM64 signed package named `myvr-quest2-android-arm64-apk` will be available from the [Quest 2 Android workflow](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/workflows/quest2-android.yml). The artifact is retained for seven days, so download it after the gate is ready.

Before connecting the headset, enable Meta Quest Developer Mode for the headset/account and USB debugging when prompted. Connect the headset by USB and accept the debugging authorization prompt. With Android platform-tools installed, run:

```bash
adb devices
adb install -r myvr-quest2-android-arm64.apk
adb logcat -c
adb shell monkey -p org.thesingularityworkshop.myvr.quest2 1
adb logcat -s MyVR.Quest2
```

If using Meta Quest Developer Hub, the same APK can be installed and launched there; keep a logcat capture available for diagnosis. Record the headset model, OS/runtime version, install result, launch result, and the complete `MyVR.Quest2` log. The first pass is only to verify loader initialization, required extension discovery, HMD system selection, Vulkan instance/device creation, OpenXR session creation, and the READY/STOPPING plus pause/resume lifecycle. A successful launch does not yet prove rendering; this host intentionally has no swapchain or frame loop.

If initialization fails, capture the first failing operation and its returned OpenXR/Vulkan result before retrying. Do not repeatedly reinstall or change runtime settings until we have the first failure log.

## Next gates

The Android pause/resume gate is implemented: `READY` is gated on Activity resume, `STOPPING` drives `xrEndSession`, terminal session states retire the session, and instance-level loss closes the Activity. CI verifies that this code builds and packages; runtime behavior still requires physical-device evidence.

1. Install and execute the current signed APK on physical Quest 2. Capture loader initialization, extension enumeration, instance creation, HMD-system selection, Vulkan device creation, session creation, pause/resume behavior, terminal-state handling, and teardown.
2. Create and enumerate the projection swapchain using the session's supported view configuration and formats.
3. Implement a minimal wait/begin/acquire/wait/release/end frame loop and submit a clear frame on physical Quest 2.
4. Record device/runtime versions and actual headset evidence.
5. Add spatial rendering and semantic controller input only after the frame loop is proven.

If managed Android/OpenXR interop requires fragile runtime-specific workarounds, stop and move the native OpenXR host behind an explicit bridge rather than leaking those details into `MyVR.Core`.

## Official references

- [Meta Quest OpenXR support](https://developers.meta.com/vr/documentation/native/android/mobile-openxr/)
- [Meta OpenXR instance and session creation](https://developers.meta.com/vr/documentation/native/android/mobile-openxr-instance-session/)
- [Khronos OpenXR session lifecycle specification](https://registry.khronos.org/OpenXR/specs/1.1/html/xrspec.html#session)
- [Khronos OpenXR SDK releases and Android loader](https://github.com/KhronosGroup/OpenXR-SDK/releases)
- [Silk.NET OpenXR bindings](https://www.nuget.org/packages/Silk.NET.OpenXR/)

---

<p align="center">
  <a href="https://github.com/TrentBest/TheSingularityWorkshop" aria-label="The Singularity Workshop">
    <img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="112" />
  </a><br />
  <strong>The Singularity Workshop</strong><br />
  <em>If a picture is worth a thousand words, what is a living picture worth?</em>
</p>
