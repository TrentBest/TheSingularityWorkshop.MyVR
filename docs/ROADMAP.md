![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

# Roadmap

## Phase 0 - Theory

Define MyVR as the VR-device Experience execution pipeline. Establish the two-stage visitor journey: Experience 0—the Workshop Moniker—as the initial arrival, followed by the distinct Workshop Experience as the destination workspace. Define AnyApp as a separate desktop compute/service host reached through an optional delegation bridge, never an application running inside MyVR.

## Phase 1 - Device Skeleton

**Status: In progress — Quest 2 Android/OpenXR host implemented; physical-device validation outstanding.**

Implemented in the portable .NET 8 core:

- [x] Portable core project and deterministic test project.
- [x] Immutable capability snapshot with adapter-owned capability names.
- [x] Device/runtime adapter interface; fake adapter exercised by tests.
- [x] Separate immutable Experience identity and MyVR session identity.
- [x] Explicit session lifecycle with invalid-transition rejection, suspend/resume, disconnect, and reconnect tests.\n- [x] Typed tactical command contracts, bounded workflow validation, and a host adapter seam; authorization and execution effects remain host-owned.
- [x] Pull-request and development build/test workflow.

Implemented in the separate Quest 2 Android host:

- [x] Candidate target selected: standalone Quest 2, Android ARM64, .NET 10 Android host over the portable .NET 8 core.
- [x] Silk.NET OpenXR/Vulkan integration and packaged Khronos Android OpenXR loader.
- [x] Android loader initialization, required extension checks, HMD system selection, runtime-selected Vulkan instance/device creation, and OpenXR session creation paths.
- [x] Android-coordinated OpenXR event polling and session lifecycle handling, including READY/resume gating, STOPPING, terminal session states, and ordered teardown.
- [x] CI Release build, signed APK packaging, packaged-loader verification, and artifact upload.

Still outstanding — in this order:

- [ ] Create and validate the primary stereo projection swapchain from runtime-reported view configuration, image formats, dimensions, and sample counts.
- [ ] Implement a lifecycle-correct wait/begin/locate/acquire/wait/release/end frame loop, including safe behavior when the session is not running or is not focused.
- [ ] Implement the real Vulkan renderer and render **Experience 0: The Workshop Moniker** as the initial immersive arrival. Preserve the authored moniker's identity and living visual character through a deliberate VR rendering adaptation; do not reduce it to a disposable logo smoke scene.
- [ ] Add deterministic tests for frame coordination, view/projection data, swapchain selection, resource lifetime, and failure/teardown paths; add CI checks for shader and asset packaging plus APK contents.
- [ ] Exercise the rendering path with the strongest available desktop/headless harness and capture CI/package evidence.
- [ ] Only after the preceding gates pass, ask the owner to configure and run the APK on the physical Quest 2. The requested device session should be limited to final runtime compatibility and visual confirmation.
- [ ] Record device/runtime versions and preserve the first complete device log as runtime evidence.
- [ ] Add semantic controller/hand input only after the first visible moniker and the FSM_UserIO dependency-policy gate are available and approved.

**Owner setup gate:** Do not ask the owner to perform Quest Developer Mode, USB debugging, Android tooling, installation, or runtime configuration until the moniker renderer, swapchain, frame loop, APK packaging checks, deterministic tests, and pre-device harness are complete. Track this gate in [issue #42](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/issues/42).

**Evidence boundary:** CI proves that the Android host builds and packages the loader into an APK. It does not prove runtime initialization, frame submission, or visual output on a headset. The fake adapter proves only the portable core contract; it is not hardware detection. No physical Quest validation has yet been recorded.

The host currently has no swapchain, frame loop, frame submission, spatial rendering, live tracking, or controller/hand input. Session creation is not visual output.

## Phase 2 - Moniker and Workshop Experience identities

Resolve the canonical immutable identities and declared capability requirements for both Experience 0: the Workshop Moniker and the distinct Workshop Experience destination. MyVR startup must select Experience 0 first and execute its baseline immersive presentation locally. The visitor journey must then provide an explicit transition into the Workshop Experience; do not collapse the two Experiences into one manifest or invent either identity.

Determine whether the VR device can satisfy the required immersive and interaction capabilities locally. Identify optional/delegable work that a separate desktop AnyApp host may supply through the MyVR bridge. AnyApp is not embedded in or launched by MyVR.

A requirement failure is an Experience capability mismatch, not a reason to redefine MyVR's architectural role.

## Phase 3 - Moniker arrival and Workshop destination

Resolve and open the canonical Workshop Moniker Experience on MyVR startup. Render its authored identity and presentation in the headset, then support the transition into the separate Workshop Experience. The Workshop destination must provide the parent ecosystem's discovery/workspace entry and invoke the explicit parent publication/admission authority boundary. Child ecosystems may publish locally within their own namespaces; parent admission requires Workshop-controlled review and authorization.

Both baseline Experiences must run on MyVR alone without an AnyApp connection.

## Phase 4 - Desktop execution bridge

Connect the VR-device execution pipeline to a separate desktop AnyApp host when an Experience requires or benefits from desktop CPU/GPU computation or other local services. Negotiate capabilities, bind requests to the same immutable Experience/session identity, and delegate one non-frame-critical operation with timeout, cancellation, reconnect, and disconnected fallback behavior.

AnyApp remains independently usable without MyVR. It is never run inside the headset. The bridge contract and validation plan are tracked in [issue #43](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/issues/43).

## Phase 5 - WebApp + MyVR

Coordinate browser and VR manifestations when an Experience requires browser capabilities, browser computation, distribution, or other WebApp-native capabilities that are not available locally on the VR device.

## Phase 6 - Co-entangled Manifestations

WebApp <-> AnyApp <-> MyVR coordinated session, manifestation handoff, shared bounded Experience events, and capability-aware behavior.

Demonstrate an Experience that intentionally uses all three manifestations simultaneously.

## Phase 7 - Spatial Experience

Observer/camera model, spatial layout, detail horizon, interaction horizon, controller/hand interaction, and appropriate audio/haptic affordances.

## Phase 8 - Device Expansion

Additional runtimes, native/OpenXR implementations where appropriate, WebXR manifestation where appropriate, and device-specific optimization behind adapters.

## Non-goals

MyVR is not Unity infrastructure, a second desktop host, a second composition OS, a repository server, a remote-control shell, a replacement for WebApp, or a requirement for every Experience.


---

<p align="center">
  <a href="https://github.com/TrentBest/TheSingularityWorkshop" aria-label="The Singularity Workshop">
    <img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="112" />
  </a><br />
  <strong>The Singularity Workshop</strong><br />
  <em>If a picture is worth a thousand words, what is a living picture worth?</em>
</p>
