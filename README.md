![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/4411486dd32fb28b04703274d659644d3c7a99f0/docs/assets/moniker.svg)

# TheSingularityWorkshop.MyVR

[![Sith Policy](assets/sith-policy.svg)](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/workflows/sith-policy.yml)

**MyVR is the VR-device manifestation of The Singularity Workshop.** It is a spatial host for presenting, inspecting, and participating in canonical Experiences through VR-capable devices—including immersive authoring, design, construction, configuration, and operation workflows when the owning Experience exposes them. MyVR owns device interaction and presentation; the owning domain retains operation semantics and authoritative state.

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

- A portable .NET 10 core with immutable Experience identity values, separate MyVR session identity, a session lifecycle state machine, device-capability abstractions, validated stereo view/FOV values, runtime-reported primary-stereo view-configuration validation, API-neutral swapchain format/dimension/sample selection, and a portable per-frame image-lifecycle/projection-readiness guard that requires both eye images to be marked rendered before projection preparation.
- An SDK-neutral host capability map with source-attributed observations, explicit unknown/available/permission-required/unavailable/degraded/revoked states, immutable snapshots, and freshness-aware fail-closed availability checks. This is a portable contract and deterministic test surface; the Quest host adapter has not yet populated it.
- Deterministic core tests for identity validation, capability snapshots, session transitions, stereo pose/FOV validation, runtime swapchain selection, frame sequencing, image ownership ordering, rendered-eye projection gating, spatial pose normalization, coordinate-frame conversion, tracking-loss preservation, and per-effector timestamp ordering.
- A separate .NET 10 Android ARM64 host using Silk.NET OpenXR/Vulkan and the Khronos Android OpenXR loader.
- Android/OpenXR loader initialization, HMD system selection, runtime-negotiated Vulkan device/session creation, LOCAL reference space, READY/resume gating, lifecycle event handling, and ordered teardown.
- A runtime-paced OpenXR frame cadence (`xrWaitFrame` → `xrBeginFrame` → `xrEndFrame`) and primary-stereo `xrLocateViews` on renderable frames. The host preserves both runtime eye poses and asymmetric FOV values in the portable core.
- A native stereo-swapchain integration that enumerates runtime view descriptors and Vulkan formats, applies the portable selection contract, creates separate left/right OpenXR swapchains, enumerates their Vulkan images, and acquires/waits/releases both eye images on renderable frames. Exact-head Android build and ARM64 APK packaging passed at the latest documentation checkpoint in Quest 2 Android Host #48469682195.
- A device-independent spatial observation boundary carrying timestamped source/effector poses, named coordinate frames, tracking confidence and loss state, plus validated frame conversion and per-effector ordering. This is not yet connected to live Android controller/hand acquisition.
- Separate CI workflows for core build/tests and Android host APK build/package verification.

This is a **native swapchain foundation candidate**, not a rendered VR Experience. The Android activity still presents diagnostic status text. The current source enumerates primary-stereo view limits and Vulkan formats, applies the portable selector, creates separate left/right OpenXR swapchains, enumerates runtime-owned Vulkan images, and performs acquire/wait/release for both eye images on renderable frames. The portable frame guard additionally requires both eye images to be explicitly marked rendered before a projection layer can be prepared. The Android host does not call that render-completion gate yet because no Vulkan draw path exists. The native Android build and APK packaging also passed at the later documentation checkpoint [`9e49ee1`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/9e49ee1d48e51d3eab1282d5c82f9295c21d1fda) in [Quest 2 Android Host #48469682195](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48469682195). No Vulkan draw or projection layer is submitted. A Vulkan scene renderer, live controller/hand acquisition, canonical Experience resolver, and Moniker → Workshop transition remain unimplemented. The portable spatial observation contract is not live tracking or gesture evaluation. The native frame loop still submits zero layers.

See [the Quest 2 host implementation record](docs/QUEST2_ANDROID_HOST.md) for the precise implemented surface and remaining gates.

## Manifest-first, multi-host convergence

One Experience manifest defines canonical identity and capability requirements; FSM_COS resolves and composes it; FSM_Execution owns shared runtime work; independent hosts supply their environment-specific capabilities.

- **AnyApp** — desktop manifestation: local services, persistence, artifact caching, authoring, and delegated workstation capabilities.
- **WebApp** — browser manifestation: discovery, distribution, collaboration, and browser-native capabilities.
- **MyVR** — immersive manifestation: OpenXR lifecycle, stereo presentation, tracking, spatial interaction, inspection, and creation.
- **ServerApp** — optional governed remote-compute manifestation for bounded simulation, world generation, AI, and suitable GPU workloads.
- **ConsoleApp** — headless/operator manifestation for automation, diagnostics, batch execution, and command workflows.

These hosts are cooperating manifestations, not five copies of the domain. The target architecture is being integrated incrementally; this list does not claim a complete shared-manifest runtime across all five today. AnyApp and ServerApp are optional to MyVR startup. Frame-critical tracking, interaction, and presentation remain local to the headset.

The canonical Experience artifact identity is **BundleId + Version + ContentHash**. A MyVR immersive session has a separate session identity. MyVR must obtain canonical artifact identity from Experiences; a Git blob SHA or local display identifier is not a substitute.

The optional `WorkshopUseRepositorySources=true` build path consumes the authoritative Experiences schema-v1 parser and snapshots all artifact roots and capability ranges. MyVR CI checks this path against the sibling Experiences `development` source. This does not yet retrieve artifact bytes, compose a RuntimeAssembly, or execute an Experience; it adds no NuGet dependency.

MyVR's portable spatial-observation contract is aligned with the host-input fields used by Gestures' spatial-affordance evaluator. A direct evaluator adapter is deliberately gated on CiAi #21's exact-commit dependency-policy approval; MyVR does not add a Gestures or FSM_UserIO dependency ahead of that gate.

## Execution versus the VR frame loop

FSM_Execution owns shared execution lifecycle for composed runtime work through its supported contracts. MyVR owns the real-time device boundary: OpenXR session lifecycle, frame timing, stereo views, swapchain images, frame submission, tracking, input, and headset presentation. The OpenXR frame loop is not a replacement for FSM_Execution, and FSM_Execution is not a headset frame scheduler.

Frame-critical pose response, rendering, and immediate interaction must remain viable locally on the headset. Optional companion work must be explicitly negotiated, bounded, and non-frame-critical.

## Pages experience and deployment

The [MyVR Arrival Bay](site/index.html) is a silent, five-beat browser arrival followed by a keyboard-accessible convergence map and systems walkthrough. It explains the manifest → FSM_COS → FSM_Execution → five-host capability path. It is an authored browser orientation—not a headset session, live Renderer/Visualize output, or executable Experience.

- [Pages experience contract and evidence limits](docs/PAGES_EXPERIENCE.md)
- [GitHub Pages deployment workflow](.github/workflows/pages-preview.yml)

Every push to `development` validates and deploys `site/` to GitHub Pages; pull requests validate without publishing. The Pages lane checks the browser artifact independently of Android/application CI and branch cleanup so a source or headset workstream cannot hide the latest browser preview. A successful deployment run and its URL are the publication evidence; a validation pass alone is not. StoryBuilder retains authority over canonical destination IDs and visitor routes.

## Theory and implementation

- [Architecture](docs/ARCHITECTURE.md)
- [Experience Manifestation](docs/EXPERIENCE_MANIFESTATION.md)
- [VR Boundary](docs/VR_BOUNDARY.md)
- [AnyApp Companion](docs/ANYAPP_COMPANION.md)
- [Security Model](docs/SECURITY_MODEL.md)
- [Quest 2 host implementation](docs/QUEST2_ANDROID_HOST.md)
- [Quest 2 hand-first interaction and ConstructorBots slice](docs/QUEST2_HAND_INTERACTION.md)
- [Host Mycelium: adaptive capability and affordance mapping](docs/HOST_MYCELIUM_ADAPTIVE_CAPABILITY_MAP.md)
- [Implementation Notes](docs/IMPLEMENTATION_NOTES.md)
- [Roadmap](docs/ROADMAP.md)

Latest exact-head source/build checkpoint: [`ea7d551`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/ea7d551a1f1222d172e9fbac0f1585ce36f1410b). [MyVR CI #52184807366](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/52184807366) passed core build/tests and the Experiences source-contract test. [Quest 2 Android Host #52184807365](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/52184807365) passed the Android ARM64 build and packaged OpenXR-loader verification. [MyVR GitHub Pages #52184807988](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/52184807988) passed validation, artifact packaging, and deployment from this exact head; the live Arrival Bay is [here](https://trentbest.github.io/TheSingularityWorkshop.MyVR/). The source change at `ea7d551` corrects Vulkan physical-device name buffer access; it does not add rendering.

[Sith Policy #52184807368](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/52184807368) completed its development-branch evaluator with a warning: the live inventory has 16 branches rather than exactly `development` and `master`. The workflow succeeds on a development push because enforcement is intentionally blocking on the default `master` branch. No branches were deleted, merged, or rewritten.

The native swapchain path remains a foundation candidate, not a rendered VR Experience. MyVR still submits zero projection layers and performs no Vulkan draw. The native OpenXR hand-tracking acquisition path is source-integrated and CI-validated, but live physical Quest tracking and visible hand rendering are unverified. Canonical Experience resolution, the Moniker → Workshop transition, and the Renderer → Visualize borrowed-image render path remain incomplete. Android build/package and Pages deployment success do not prove physical Quest compatibility or visible headset output.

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
