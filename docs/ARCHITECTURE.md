# MyVR Architecture

## Purpose

![MyVR capability arrangement](assets/myvr-capability-arrangement.svg)

**MyVR is the VR-device manifestation of The Singularity Workshop.** It is a spatial host for presenting, inspecting, and participating in Workshop Experiences through VR-capable devices. It can host immersive authoring, design, construction, configuration, and operation workflows when the owning Experience exposes them. MyVR owns device interaction and presentation, not the operation semantics or authoritative project state. It is not a second FSM_COS, a replacement for AnyApp, or the canonical owner of Experience state.

## The complete runtime path

The intended application path separates composition, shared execution, and host realization:

```text
Experience manifest + configuration
                 |
                 v
              FSM_COS
  resolve dependencies, validate, compose
                 |
                 v
           RuntimeAssembly
                 |
        handoff to the host
                 |
                 v
          FSM_Execution
 shared execution / lifecycle / outcomes
                 |
       host-supplied capabilities
                 |
                 v
              MyVR
 Android / OpenXR / Vulkan / device
```

- **Experience contracts** own Experience meaning, declared requirements, and canonical identity.
- **FSM_COS** resolves MicroBundle dependencies, validates composition, and assembles a `RuntimeAssembly`. It does not become the application host or own the device lifecycle.
- **The host** receives the assembled runtime, supplies environment-specific capabilities/adapters, and connects the execution result to its application environment.
- **FSM_Execution** is the shared execution substrate. It owns the execution lifecycle and orchestration of composed work through explicit contracts; it must not become a MyVR-specific engine.
- **MyVR** owns the VR host boundary and realizes the Experience through the headset's runtime, inputs, rendering, and presentation.

The typed `RuntimeAssembly` → FSM_Execution handoff is tracked by [FSM_Execution issue #23](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution/issues/23). The current FSM_Execution workflow coordinator does not yet consume `RuntimeAssembly`; MyVR must not claim that integration until the shared contract, adapter, and integration tests exist.

## Shared execution is not the OpenXR frame scheduler

The two responsibilities are complementary, not interchangeable.

**FSM_Execution** coordinates execution of the composed runtime: lifecycle, orchestration, cancellation, completion, and outcomes according to its supported contracts.

**MyVR** owns real-time VR device behavior: Android activity lifecycle, OpenXR instance/session lifecycle, frame timing, located stereo views, swapchain image ownership, frame submission, Vulkan presentation, tracking, controller/hand input, spatial interaction, haptics, and audio.

The host connects the two. A MicroBundle's composed behavior can participate in the shared execution model, while MyVR continues to drive the OpenXR frame loop and keep latency-critical pose response and presentation local. Do not move the XR frame scheduler into FSM_Execution, and do not reimplement shared runtime orchestration inside MyVR.

## Host capabilities and peer manifestations

AnyApp, WebApp, MyVR, ServerApp, and ConsoleApp are cooperating host manifestations of the same manifest-defined Experience. They consume shared identity, composition, and execution contracts while supplying different runtime adapters, presentation, and environment lifecycle. ServerApp and ConsoleApp are host roles in the same architecture, not alternate owners of Experience semantics.

- **AnyApp** supplies desktop-local services, persistence, artifact caching, authoring, and explicitly delegated workstation computation.
- **WebApp** supplies browser reach, discovery, distribution, collaboration, browser APIs, and browser-side capabilities.
- **MyVR** supplies immersive presentation, spatial interaction, tracking, and device capabilities.
- **ServerApp** supplies optional governed remote compute for bounded simulation, world generation, AI, and suitable GPU workloads.
- **ConsoleApp** supplies headless/operator-facing automation, diagnostics, batch execution, and command workflows.

An Experience may use one or several hosts according to creator-declared requirements. The manifest and composition layer determine required, preferred, optional, delegable, and frame-critical capabilities. There is no fixed capability ladder; MyVR remains independently useful without AnyApp or ServerApp.

## Responsibilities

MyVR owns:
- VR device/runtime discovery and capability reporting.
- Android/Quest application lifecycle and OpenXR session lifecycle.
- OpenXR frame timing, stereo view acquisition, swapchain ownership, and frame submission.
- Vulkan presentation/backend integration for the headset runtime.
- Device-specific controller/hand observations normalized into named, timestamped spatial frames with tracking confidence and explicit tracking-loss state; coordinate-frame conversion and per-effector timestamp ordering remain host-adapter responsibilities.
- Headset/controller/hand tracking acquisition and input mapping. Native Quest `XR_EXT_hand_tracking` tracker creation, predicted-time joint sampling, portable observation publication, and explicit tracking-loss handling are implemented and CI-validated; physical runtime acquisition and visible hand presentation remain unverified.
- VR spatial presentation, interaction, haptics, and spatial audio.
- Spatial selection, manipulation, world-space interaction surfaces, and delivery of semantic intents to the owning Experience for immersive inspection/creation workflows.
- Host adapters that connect the shared execution result to VR capabilities.
- Graceful recovery when device/runtime services become unavailable.

MyVR does not own:
- Experience semantics or canonical artifact identity.
- MicroBundle repository/storage or artifact authority.
- MicroBundle dependency arbitration and composition.
- A duplicate shared execution/orchestration kernel.
- Desktop process control or a mandatory AnyApp connection.
- A browser UI or a replacement GUI platform.
- OpenXR/Vulkan types in portable core contracts.

## Experience identity and capability

The canonical artifact identity is **BundleId + Version + ContentHash**. An immersive MyVR session has a separate session identity.

An Experience can require capabilities beyond the headset. That is a capability mismatch for that Experience, not a reason to redefine MyVR's role. Requirements may be satisfied locally or through explicitly permitted peer hosts, but frame-critical work must remain locally viable.

## Relationship to AnyApp

AnyApp is a separate desktop host and optional companion. It can provide local services or computation that are inappropriate for a headset. MyVR must start and present an eligible Experience without AnyApp. Any bridge is capability-driven, separately negotiated, bounded, and limited to non-frame-critical work.

## Relationship to Renderer and Visualize

Renderer owns observer-relative representation selection and platform-neutral draw intent. Visualize owns backend-neutral visualization/resource resolution and backend execution. MyVR owns the OpenXR/Vulkan device integration and presentation target. MyVR must consume these shared contracts rather than invent a parallel geometry/material registry or move device handles into portable packages.

The OpenXR host must use the Vulkan instance/device/queue negotiated for the OpenXR session. A backend that creates an unrelated Vulkan device cannot present into that session's swapchain. Borrowed host-owned Vulkan context, explicit ownership semantics, real resource upload/submission, and swapchain interop must be proven before claiming a working renderer.

## Evidence discipline

Keep these evidence levels distinct:
1. Source contracts and implementation.
2. Deterministic unit/integration tests.
3. Exact-commit CI build/test/package evidence.
4. Runtime integration evidence, including actual frame submission.
5. Physical Quest compatibility and visual confirmation.

A successful Android build or APK package is not proof of OpenXR rendering or physical-headset operation.

## Guiding principle

> **MyVR is a window into an Experience, not the Experience itself.**
