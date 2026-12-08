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

The current `development` branch now contains:

- A portable .NET 8 core with immutable Experience identity values, separate MyVR session identity, a session lifecycle state machine, and a device-capability abstraction.
- Deterministic core tests for identity validation, capability snapshots, session transitions, and the portable lifecycle bridge.
- A separate .NET 10 Android ARM64 host candidate using Silk.NET OpenXR/Vulkan and the Khronos Android OpenXR loader.
- Android/OpenXR loader initialization, HMD system selection, runtime-negotiated Vulkan device/session creation, event processing, READY/resume gating, and ordered teardown.
- Separate CI workflows for core build/tests and Android host APK build/package verification.

This is a **session-bootstrap milestone**, not a rendered VR Experience. The Android activity still presents diagnostic status text. There is no stereo swapchain, OpenXR frame loop, projection-layer submission, Vulkan scene renderer, live tracking/input, canonical Experience resolver, or Moniker → Workshop transition. The portable `DeviceSessionLifecycleBridge` is now wired to Android resume/pause and OpenXR READY/running/stopping/loss events. Its `DeviceRuntimeSession` is independent of Experience identity, so device lifecycle can begin before the canonical Experience resolver exists. The host still records OpenXR-specific state for native API precondition checks.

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

The exact `development` revision `c2bcf987249a3648b3d2a71152002674b1de6eff` passes the portable core build/tests and the Android ARM64 signed-APK build/package workflow. This is software/package evidence, not physical-device certification: it does not prove that Quest runtime launches the application, submits an OpenXR frame, or visibly renders the Moniker.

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
