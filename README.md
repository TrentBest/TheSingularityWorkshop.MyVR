![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/4411486dd32fb28b04703274d659644d3c7a99f0/docs/assets/moniker.svg)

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

- A portable .NET 8 core with immutable Experience identity values, separate MyVR session identity, a session lifecycle state machine, device-capability abstractions, validated stereo view/FOV values, runtime-reported primary-stereo view-configuration validation, API-neutral swapchain format/dimension/sample selection, and a portable per-frame image-lifecycle/projection-readiness guard that requires both eye images to be marked rendered before projection preparation.
- Deterministic core tests for identity validation, capability snapshots, session transitions, stereo pose/FOV validation, runtime swapchain selection, frame sequencing, image ownership ordering, rendered-eye projection gating, spatial pose normalization, coordinate-frame conversion, tracking-loss preservation, and per-effector timestamp ordering.
- A separate .NET 10 Android ARM64 host using Silk.NET OpenXR/Vulkan and the Khronos Android OpenXR loader.
- Android/OpenXR loader initialization, HMD system selection, runtime-negotiated Vulkan device/session creation, LOCAL reference space, READY/resume gating, lifecycle event handling, and ordered teardown.
- A runtime-paced OpenXR frame cadence (`xrWaitFrame` → `xrBeginFrame` → `xrEndFrame`) and primary-stereo `xrLocateViews` on renderable frames. The host preserves both runtime eye poses and asymmetric FOV values in the portable core.
- A native stereo-swapchain integration that enumerates runtime view descriptors and Vulkan formats, applies the portable selection contract, creates separate left/right OpenXR swapchains, enumerates their Vulkan images, and acquires/waits/releases both eye images on renderable frames. Exact-head Android build and ARM64 APK packaging passed in Quest 2 Android Host #48468953388.
- A device-independent spatial observation boundary carrying timestamped source/effector poses, named coordinate frames, tracking confidence and loss state, plus validated frame conversion and per-effector ordering. This is not yet connected to live Android controller/hand acquisition.
- Separate CI workflows for core build/tests and Android host APK build/package verification.

This is a **native swapchain foundation candidate**, not a rendered VR Experience. The Android activity still presents diagnostic status text. The current source enumerates primary-stereo view limits and Vulkan formats, applies the portable selector, creates separate left/right OpenXR swapchains, enumerates runtime-owned Vulkan images, and performs acquire/wait/release for both eye images on renderable frames. The portable frame guard additionally requires both eye images to be explicitly marked rendered before a projection layer can be prepared. The Android host does not call that render-completion gate yet because no Vulkan draw path exists. The exact-head Android build and APK packaging were verified at [`9953c87`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/9953c87c65819073af1b01858bc4781ca6ac6b11) by [Quest 2 Android Host #48468953388](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48468953388). No Vulkan draw or projection layer is submitted. A Vulkan scene renderer, live controller/hand acquisition, canonical Experience resolver, and Moniker → Workshop transition remain unimplemented. The portable spatial observation contract is not live tracking or gesture evaluation. The native frame loop still submits zero layers.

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

The [MyVR Arrival Bay](site/index.html) is a silent, five-beat browser arrival followed by a keyboard-accessible, expandable systems walkthrough. Visitors inspect the identity → composition → execution → immersive manifestation → spatial-observation path, with links to the owning contracts. It is an authored browser preview—not a headset session, live Renderer/Visualize output, or an executable Experience.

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

Latest verified source checkpoint: [`9953c87`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/9953c87c65819073af1b01858bc4781ca6ac6b11). Exact-head [MyVR CI #48468953393](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48468953393) and [Quest 2 Android Host #48468953388](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48468953388) passed; the Android workflow built and packaged the ARM64 APK and verified its immersive manifest and packaged OpenXR loader. [Sith Policy #48468953413](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48468953413) completed evaluation, but the repository remains NON-COMPLIANT: 16 branches exist instead of the required `development` + `master` pair. No branches have been deleted or rewritten.

The current verified development source is [`9953c87`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/9953c87c65819073af1b01858bc4781ca6ac6b11). Exact-head [MyVR CI #48468953393](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48468953393) and [Quest 2 Android Host #48468953388](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48468953388) passed; the Android workflow built and packaged the ARM64 APK and verified its immersive manifest and packaged OpenXR loader. [Sith Policy #48468953413](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48468953413) completed its evaluation, but the repository remains NON-COMPLIANT: 16 branches exist instead of the required `development` + `master` pair. No branches have been deleted or rewritten. The five deprecated Silk.NET OpenXR enum names found by the preceding Android build were replaced with current names in `9953c87`; no warning suppression was added. Pages Preview [#48469477094](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48469477094) passed at `038a297` and its artifact was inspected. It is a preview artifact only; no Pages deployment has occurred.

The previous Pages preview [#48202155544](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48202155544) predates the five-station walkthrough. The new preview workflow checks the station structure, native accessible controls, reduced-motion/focus affordances, source-owned issue links, and absence of generic feature-grid markup. The workflow uploads a review artifact only; it does **not** deploy GitHub Pages. None of the available CI/artifact checks proves physical Quest compatibility or visible Moniker presentation.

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
