![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg)

# TheSingularityWorkshop.MyVR

[![Sith Policy](assets/sith-policy.svg)](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/workflows/sith-policy.yml)\n[![Build and test](https://img.shields.io/github/actions/workflow/status/TrentBest/TheSingularityWorkshop.MyVR/ci.yml?branch=development&style=flat-square&logo=github)](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

## 01 What

**MyVR is the VR-device execution pipeline for The Singularity Workshop Experiences.**

MyVR resolves and executes Experiences on VR-capable devices, owns the immersive session and device-local input, and keeps frame-critical presentation local. Experience identity, authored meaning, and publication authority remain in their canonical Workshop contracts.

## 02 Why

An Experience should keep its identity and meaning when its presentation changes. MyVR gives an Experience an immersive manifestation without turning the headset, renderer, or device runtime into the owner of Experience semantics or composition.

## 03 How

![MyVR capability arrangement](docs/assets/myvr-capability-arrangement.svg)

MyVR executes the selected Experience on the headset. WebApp remains an independent browser manifestation; AnyApp is a separate desktop process that may provide explicitly delegated non-frame-critical computation or services.

### Manifestations and identity

The Workshop separates Experience identity from manifestation:

- **WebApp** — browser reach, discovery, distribution, and browser APIs
- **AnyApp** — desktop execution, local services, persistence, artifact caching, and delegated computation
- **MyVR** — immersive VR presentation, spatial interaction, and device capabilities

All three may participate in the same Experience without sharing the same renderer or runtime implementation.

The canonical artifact identity is **BundleId + Version + ContentHash**. A VR session has its own session identity.

### Companion model

MyVR can operate without AnyApp. When a companion is available, MyVR may delegate explicitly bounded, non-frame-critical work to it. The companion boundary is not a remote shell.

### Technology boundary

The architecture is intentionally engine-neutral. WebXR, native VR APIs, OpenXR, or device-specific adapters may be used behind the MyVR boundary as implementation choices.

### Startup journey: Moniker → Workshop

MyVR first opens **Experience 0: The Workshop Moniker**, the visitor's arrival and identity threshold. From there, the visitor can enter the distinct **Workshop Experience**, the destination workspace for discovering and loading Experiences and participating in the Workshop ecosystem.

The Workshop Experience is the sole authority allowed to admit content into the parent Workshop ecosystem. Child or parallel ecosystems may own their own users, hosting, authoring, modification, and publication, but only within their own namespaces. Importing into the parent requires explicit Workshop-controlled review and authorization. MyVR executes and presents the journey; it does not grant publication authority.

### Guiding principle

> **MyVR runs the Experience; the Experience owns its meaning; Workshop owns parent admission.**

### Implementation status

The first executable slice is a **headless, engine-neutral .NET 8 core**:

- implemented: immutable Experience identity, a separate MyVR session identity, immutable capability snapshots, a device/runtime adapter boundary, and validated session lifecycle transitions;\n- implemented: typed tactical command contracts, a bounded command workflow, and a host adapter seam; the host remains responsible for authorization and real-world effects;
- simulated: capability reporting through a deterministic fake adapter in the test suite;
- implemented but not yet verified on physical hardware: a standalone Quest 2 Android/OpenXR host bootstrap, including loader initialization, HMD discovery, runtime-selected Vulkan device creation, OpenXR session creation, and Android/OpenXR lifecycle handling;
- not yet implemented: swapchain creation, frame submission, spatial rendering, live tracking, or controller/hand input;
- not yet verified: runtime initialization and lifecycle behavior on a physical Quest headset.

The core has no FSM_COS, FSM_UserIO, GUI, AnyApp, or VR SDK dependency. Composition and publication policy remain outside MyVR; its host resolves the selected canonical Experience and executes the device-side presentation.

## 04 See it in a minute

Install the .NET 8 SDK, then run the deterministic, hardware-free tests:

```bash
dotnet test tests/MyVR.Core.Tests/MyVR.Core.Tests.csproj --configuration Release
```

This verifies the portable lifecycle and adapter contract; it does not verify a headset or VR runtime.

## 05 Documentation and theory

- [Architecture](docs/ARCHITECTURE.md)
- [Quest 2 Android host bootstrap and first-device test](docs/QUEST2_ANDROID_HOST_BOOTSTRAP.md)\n- [Quest 2 OpenXR host feasibility](docs/QUEST2_OPENXR_HOST_FEASIBILITY.md)
- [Experience Manifestation](docs/EXPERIENCE_MANIFESTATION.md)
- [VR Boundary](docs/VR_BOUNDARY.md)
- [AnyApp Companion](docs/ANYAPP_COMPANION.md)
- [Security Model](docs/SECURITY_MODEL.md)
- [Roadmap](docs/ROADMAP.md)
- [Implementation Notes](docs/IMPLEMENTATION_NOTES.md)

The implementation follows the boundaries above. See [the roadmap](docs/ROADMAP.md) for the implemented core and remaining device work.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
