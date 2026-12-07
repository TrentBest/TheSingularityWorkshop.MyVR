![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg)

# TheSingularityWorkshop.MyVR

[![Sith Policy](assets/sith-policy.svg)](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/workflows/sith-policy.yml)

**MyVR is the VR-device manifestation of The Singularity Workshop.**

MyVR is a VR-capable client host. It presents and interacts with Experiences while preserving the separation between Experience meaning, runtime composition, shared execution, and device-specific presentation.

## Where MyVR fits

![MyVR capability arrangement](docs/assets/myvr-capability-arrangement.svg)

The shared runtime path is:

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

**FSM_COS assembles; FSM_Execution executes; the host makes that execution real in its environment.** MyVR is the host for the VR manifestation. It supplies the device/runtime boundary and presentation capabilities; it does not reproduce the composition kernel or invent a second shared executor.

The intended typed handoff from `RuntimeAssembly` into FSM_Execution is tracked by [FSM_Execution issue #23](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution/issues/23). That integration is not yet proven in MyVR source. A roadmap or architecture statement is not evidence that the adapter already exists.

## Peer manifestations

- **WebApp** — browser manifestation, discovery, distribution, and browser-native capabilities.
- **AnyApp** — desktop manifestation, local services, persistence, artifact caching, and explicitly delegated computation.
- **MyVR** — immersive VR presentation, spatial interaction, and device capabilities.

These hosts can participate in one Experience without duplicating its canonical identity or requiring identical renderers. AnyApp is a separate optional desktop process; it is not hosted inside MyVR and is not required for MyVR startup.

The canonical artifact identity is **BundleId + Version + ContentHash**. A MyVR immersive session has its own session identity.

## Execution versus the VR frame loop

FSM_Execution owns the shared execution lifecycle for composed runtime work. MyVR still owns the real-time device boundary: OpenXR session lifecycle, frame timing, stereo views, swapchain images, frame submission, tracking, input, and headset presentation. The OpenXR frame loop is not a replacement for FSM_Execution, and FSM_Execution is not a headset frame scheduler.

Frame-critical pose response, rendering, and immediate interaction must remain viable locally on the headset. Optional companion work must be explicitly negotiated, bounded, and non-frame-critical.

## Technology boundary

Keep Android, OpenXR, Vulkan, and device-specific types behind MyVR-owned adapters. Portable Experience contracts and shared execution contracts must not acquire Quest SDK dependencies.

## Guiding principle

> **MyVR is a window into an Experience, not the Experience itself.**

## Pages preview

The [MyVR Arrival Bay](site/index.html) is a silent, five-beat browser orientation followed by an evidence console. It introduces MyVR's host boundary and links to the canonical upstream implementation gates. It is an authored browser preview—not a headset session, live Renderer/Visualize output, or an executable Experience.

- [Pages experience contract and evidence limits](docs/PAGES_EXPERIENCE.md)
- [Pages preview validation workflow](.github/workflows/pages-preview.yml)

The workflow validates and uploads a review artifact only. It does **not** deploy GitHub Pages. StoryBuilder retains authority over the canonical destination ID and route.

## Theory and implementation status

- [Architecture](docs/ARCHITECTURE.md)
- [Experience Manifestation](docs/EXPERIENCE_MANIFESTATION.md)
- [VR Boundary](docs/VR_BOUNDARY.md)
- [AnyApp Companion](docs/ANYAPP_COMPANION.md)
- [Security Model](docs/SECURITY_MODEL.md)
- [Implementation Notes](docs/IMPLEMENTATION_NOTES.md)
- [Roadmap](docs/ROADMAP.md)

The Quest host and rendering work remain subject to the evidence gates in the roadmap and [MyVR issue #42](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/issues/42). Passing Android packaging does not prove an OpenXR frame was submitted or that a physical Quest rendered the Experience.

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
