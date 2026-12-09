![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg)

# TheSingularityWorkshop.MyVR

[![Sith Policy](assets/sith-policy.svg)](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/workflows/sith-policy.yml)

**MyVR is the VR-device manifestation of The Singularity Workshop.** It is a client host for presenting and interacting with canonical Experiences through VR-capable devices.

## Where MyVR fits

![MyVR capability arrangement](docs/assets/myvr-capability-arrangement.svg)

```text
Experience manifest + configuration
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
       host-provided capabilities
                 |
                 v
              MyVR
     OpenXR / Vulkan / input / display
```

**FSM_COS assembles; FSM_Execution executes; the host makes that execution real in its environment.** MyVR owns the VR device/session boundary and presentation. It does not reproduce the composition kernel or invent a second shared executor.

The typed handoff from `RuntimeAssembly` into FSM_Execution is tracked by [FSM_Execution issue #23](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution/issues/23). It is not yet proven in MyVR source.

## Implemented software baseline

The current `development` branch contains:

- A portable .NET 8 core with immutable Experience identity values, separate MyVR session identity, a session lifecycle state machine, device-capability abstractions, validated stereo view/FOV values, runtime-reported primary-stereo view-configuration validation, API-neutral swapchain format/dimension/sample selection, and a portable per-frame image-lifecycle guard.
- Deterministic core tests for identity validation, capability snapshots, session transitions, stereo pose/FOV validation, runtime swapchain selection, frame sequencing, image ownership ordering, spatial pose normalization, coordinate-frame conversion, tracking-loss preservation, and per-effector timestamp ordering.
- A separate .NET 10 Android ARM64 host using Silk.NET OpenXR/Vulkan and the Khronos Android OpenXR loader.
- Android/OpenXR loader initialization, HMD system selection, runtime-negotiated Vulkan device/session creation, LOCAL reference space, READY/resume gating, lifecycle event handling, and ordered teardown.
- A runtime-paced OpenXR frame cadence (`xrWaitFrame` → `xrBeginFrame` → `xrEndFrame`) and primary-stereo `xrLocateViews` on renderable frames. The host preserves both runtime eye poses and asymmetric FOV values in the portable core.
- A device-independent spatial observation boundary carrying timestamped source/effector poses, named coordinate frames, tracking confidence and loss state, plus validated frame conversion and per-effector ordering. This is not yet connected to live Android controller/hand acquisition.
- Separate CI workflows for core build/tests and Android host APK build/package verification.

This is a **frame-and-stereo-view milestone**, not a rendered VR Experience. The Android activity still presents diagnostic status text. The portable core now validates runtime-reported stereo view limits and selects a common format/dimension/sample configuration for separate left/right swapchains. The Android host has not yet connected that selector to native OpenXR view/format enumeration or created swapchains. No native swapchain image lifecycle, projection-layer submission, Vulkan scene renderer, live controller/hand acquisition, canonical Experience resolver, or Moniker → Workshop transition is implemented. The new spatial observation contract is portable core code, not live tracking or gesture evaluation. The current native frame loop intentionally submits empty frames with zero layers.

See [the Quest 2 host implementation record](docs/QUEST2_ANDROID_HOST.md) for the precise implemented surface and remaining gates.

## Peer manifestations

- **WebApp** — browser manifestation, discovery, distribution, and browser-native capabilities.
- **AnyApp** — separate desktop manifestation, local services, persistence, artifact caching, and explicitly delegated computation.
- **MyVR** — immersive VR presentation, spatial interaction, and device capabilities.

These hosts can participate in one Experience without duplicating its canonical identity or requiring identical renderers. AnyApp is optional and is not hosted inside MyVR or required for MyVR startup.

The canonical Experience artifact identity is **BundleId + Version + ContentHash**. A MyVR immersive session has a separate session identity. MyVR must obtain canonical artifact identity from Experiences; a Git blob SHA or local display identifier is not a substitute.

## Execution versus the VR frame loop

FSM_Execution owns shared execution lifecycle for composed runtime work through its supported contracts. MyVR owns the real-time device boundary: OpenXR session lifecycle, frame timing, stereo views, swapchain images, frame submission, tracking, input, and headset presentation. The OpenXR frame loop is not a replacement for FSM_Execution, and FSM_Execution is not a headset frame scheduler.

Frame-critical pose response, rendering, and immediate interaction must remain viable locally on the headset. Optional companion work must be explicitly negotiated, bounded, and non-frame-critical.

## Pages preview

The [MyVR Arrival Bay](site/index.html) is a silent, five-beat browser orientation followed by an evidence console. It introduces MyVR's host boundary and links to canonical upstream implementation gates. It is an authored browser preview—not a headset session, live Renderer/Visualize output, or an executable Experience.

- [Pages experience contract and evidence limits](docs/PAGES_EXPERIENCE.md)
- [Pages preview validation workflow](.github/workflows/pages-preview.yml)

The workflow validates and uploads a review artifact only. It does **not** deploy GitHub Pages. StoryBuilder retains authority over the canonical destination ID and route.

## Theory and implementation

- [Architecture](docs/ARCHITECTURE.md)
- [Experience Manifestation](docs/EXPERIENCE_MANIFESTATION.md)
- [VR Boundary](docs/VR_BOUNDARY.md)
- [AnyApp Companion](docs/ANYAPP_COMPANION.md)
- [Security Model](docs/SECURITY_MODEL.md)
- [Quest 2 host implementation](docs/QUEST2_ANDROID_HOST.md)
- [Implementation Notes](docs/IMPLEMENTATION_NOTES.md)
- [Roadmap](docs/ROADMAP.md)

Previously verified documentation checkpoint: [`f085087`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/f08508745d0f1baccf7641ea898becad29173cf5). The portable stereo-selection contract at [`7481a64`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/7481a64bee4c612bfcca7e246b0bbc4d809cb5dc) passed exact-head [MyVR CI #47987343877](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/47987343877), [Quest 2 Android Host #47987343841](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/47987343841), and [Sith Policy #47987343830](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/47987343830). The current documentation-only head `f085087` also passed [MyVR CI #47987794371](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/47987794371), [Quest 2 Android Host #47987794292](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/47987794292), and [Sith Policy #47987794317](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/47987794317). These are software build/test/package and workflow results only—not physical Quest compatibility or visual presentation. The 16-branch inventory still exceeds the required `development` + `master` pair; successful workflow execution does not authorize or perform branch cleanup. [Pages Preview #48202155544](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48202155544) validated and uploaded the refreshed 6,487-byte Arrival Bay review artifact (SHA-256 `b3b519cd9e802c4ffb39771f41b5f47053183ff75d31827b4a63c830311826be`); Pages has not been deployed. The spatial-observation increment and current Arrival Bay refresh are under exact-head validation at development revision `be9fd5a`; see [MyVR CI #48202155581](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48202155581), [Quest 2 Android Host #48202155485](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48202155485), [Pages Preview #48202155544](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48202155544), and [Sith Policy #48202155478](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48202155478).

---
<p align="center">
  <a href="https://github.com/TrentBest/TheSingularityWorkshop" aria-label="The Singularity Workshop living avatar">
    <img src="https://raw.githubusercontent.com/TrentBest/WebPage/development/TheSingularityWorkshop/wwwroot/Images/TheSingularityWorkshopLivingAvatar.svg" alt="The Singularity Workshop living avatar — a digital vortex converging on its central eye" width="112" />
  </a>
  <br />
  <strong>The Singularity Workshop</strong><br />
  <em>If a picture is worth a thousand words, what is a living picture worth?</em><br />
  <a href="https://github.com/TrentBest">GitHub</a> · <a href="https://www.patreon.com/TheSingularityWorkshop">Support the Workshop</a>
</p>
