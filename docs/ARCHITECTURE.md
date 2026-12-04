# MyVR Architecture

## Purpose
![MyVR capability arrangement](assets/myvr-capability-arrangement.svg)

The visual emphasizes that VR is one manifestation in a capability arrangement, not a mandatory rung in a platform ladder.


**MyVR is the VR-device execution pipeline for The Singularity Workshop Experiences.**

It resolves and runs Experiences on the headset, owns immersive-session lifecycle and device-local input, and executes frame-critical presentation and interaction locally. It is not a second FSM_COS, a replacement for AnyApp, or the canonical owner of Experience identity or authoring state.

MyVR's startup journey begins in **Experience 0: The Workshop Moniker**. This is the first real Experience, not a renderer smoke scene or a temporary logo overlay. It is the arrival and identity threshold. From there, the visitor can enter the **Workshop Experience**, the destination workspace for discovering, loading, and working with Experiences. These are distinct Experience roles with separately resolved canonical identities; neither identity may be invented by MyVR. The Renderer-owned moniker asset informs the Moniker's visual manifestation, while each Experience contract remains authoritative for its own identity, content, and behavior.

## System position

```
             Experience 0 / other Experience
                         |
              canonical artifact identity
                         |
              MyVR execution pipeline
                 on the VR device
                         |
          +--------------+----------------+
          |                               |
   frame-critical work             optional bridge
   rendering / pose / input                |
                                   desktop AnyApp process
                                   delegated CPU/GPU work
```

WebApp remains an independent browser manifestation and discovery surface. AnyApp is a separate desktop process, not a component hosted by MyVR. Each Experience declares which capabilities are required, preferred, optional, or delegable.

## Responsibilities

MyVR owns VR-device discovery, capability reporting, immersive-session lifecycle, headset/controller/hand input, VR-specific spatial presentation, VR interaction, device pose/input state, bounded Experience interactions, permitted companion communication, and graceful degradation when services are unavailable.

MyVR does not own Experience composition, MicroBundle arbitration, authoritative artifact identity, arbitrary assembly loading, desktop process control, the repository, browser UI, a duplicate GUI platform abstraction, or Unity-specific infrastructure.

## Device capability is a constraint, not an Experience definition

An Experience can exceed the capabilities of the VR device.

That does not make MyVR a failed runtime. It means the Experience's declared requirements must be evaluated against the capabilities available across its manifestations.

For example, an Experience may require:

- MyVR for immersive presentation and immediate interaction;
- WebApp for browser computation or browser-native APIs;
- AnyApp for desktop CPU/GPU computation, storage, persistence, or artifact services;
- or all three simultaneously.

There is therefore no universal "VR -> WebApp -> AnyApp" upgrade ladder. The execution arrangement is selected from the creator's declared requirements and the capabilities actually available.

## Device-first, Experience-first

The client begins with device capability because VR hardware determines what can actually be presented. The Experience remains the semantic source.

```
device capability
      |
MyVR manifestation capability
      |
Experience requirements
      |
compatible execution arrangement
      |
Experience semantic surface
      |
VR representation
      |
user interaction
      |
bounded Experience event
```

A VR device should never need to understand FSM_COS or MicroBundleRepository implementation details.

## Relationship to AnyApp

AnyApp does **not** run inside MyVR and is not installed as a VR companion application. It is a separate desktop process that can act as a local compute/service host. MyVR may bridge to it when an Experience declares work that can be delegated to desktop CPU/GPU resources, storage, persistence, or artifact services.

The MyVR execution pipeline remains on the headset. It owns startup, the immersive session, frame scheduling, rendering, pose response, and immediate interaction. Frame-critical work must stay local and must not wait on the desktop bridge. Delegated requests need explicit capability contracts, bounded payloads, identity/session binding, timeout/cancellation, and a defined disconnected fallback.

AnyApp remains independently usable without MyVR. MyVR must launch Experience 0 and provide the transition into the Workshop Experience without requiring AnyApp. Desktop delegation is optional unless a selected Experience explicitly declares a required delegated capability.

## Relationship to WebApp

WebApp provides browser reach, discovery, distribution, browser APIs, and browser-side computation where available. MyVR provides direct VR-device interaction.

An Experience may use WebApp + MyVR when the browser supplies capabilities the VR device lacks, or it may use WebApp + AnyApp + MyVR when the Experience requires the full coordinated environment.

## Relationship to GUI

MyVR may consume semantic GUI/interaction concepts where useful, but GUI Core must not become a VR SDK. Platform-specific VR types belong behind MyVR's device boundary.

## Guiding principle

> **MyVR executes the Experience on the VR device; AnyApp may host delegated computation on a separate desktop.**

## Experience reader integration

The first reader slice consumes the Experiences repository's
`experiences/Lenny/CompositionManifest.json` schema version 1 through
`ExperienceCompositionManifestReader`.

The adapter projects only the reader-facing fields:

- title;
- dedication stable ID and exact text;
- ordered story-page number, stable ID, and exact text;
- closing-page stable ID and exact text.

It does not copy the manuscript into MyVR, interpret StoryBuilder authoring metadata,
or create a second composition/authoring schema. The Experiences manifest remains the
content source; StoryBuilder remains responsible for authoring, provenance, canon, and
review.

The parser requires an `ExperienceIdentity` supplied by the trusted artifact-resolution
boundary. The current Lenny composition manifest's schema version and source-manuscript
Git blob SHA are not a published artifact identity. The immutable Experience identity
contract is tracked upstream in
[Experiences issue #74](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/74).

`ExperienceReaderCoordinator` binds a reader session to a `MyVrSession`. It permits
reader start and navigation only while the device session is Ready or Immersive, rejects
a document whose immutable Experience identity does not match the device session, and
blocks presentation commands while the device session is suspended. Closing the reader
does not disconnect the device session.

This is a host-neutral presentation seam, not a spatial renderer. Swapchains, frame
submission, pose-driven layout, controller/hand input, and physical Quest validation
remain separate implementation gates.

## Reader presentation snapshot

`ExperienceReaderPresentation` projects the active reader position into an immutable,
host-neutral view model. It exposes the current content, ordinal/progress, bounded
navigation availability, and accessible labels for dedication, numbered story pages,
and closing content. A renderer can consume the same snapshot for a spatial panel or
a complete static reading surface without owning navigation or manuscript state.

The snapshot carries a motion preference (`Standard`, `Reduced`, or `Static`).
These preferences do not alter content or navigation; the eventual host renderer is
responsible for honoring them when choosing transitions. This is a presentation
contract, not a renderer or a claim that Quest frame submission exists.


## Startup journey — Moniker to Workshop

**Experience 0: The Workshop Moniker** is MyVR's initial arrival Experience. MyVR startup should resolve its canonical artifact and present the actual authored Moniker first. The visitor then has a clear transition into the **Workshop Experience**, the destination workspace for the parent ecosystem. The Workshop Experience is not a renamed Moniker screen or a generic launcher: it is the place where the visitor discovers and loads Experiences and enters the Workshop's authoring/publishing workflow.

The Workshop Experience is the sole authority allowed to admit content into the parent Workshop ecosystem. Child or parallel ecosystems may own their own users, hosting, authoring, modification, and publication, but only within their own namespaces. Cross-ecosystem admission into the parent requires an explicit Workshop-controlled review and authorization decision. MyVR presents and executes these Experiences; it does not grant publisher authority.

The first Quest acceptance gate remains: launch MyVR and see the actual Experience 0 manifestation—not a generic test panel or an Android host-status screen. The next journey gate is to enter the canonical Workshop Experience from the Moniker.

The existing Renderer asset at `docs/assets/moniker.svg` is the authored visual reference. Its animated typography, palette, glow, and orbital field should inform the VR manifestation, but SVG/CSS/SMIL behavior must be deliberately translated to the chosen rendering path; copying the SVG into a texture is not evidence that its living presentation has been reproduced. Do not invent the immutable Experience identity while the canonical artifact contract is unresolved.

The VR-device execution pipeline must be independently launchable. AnyApp is a separate desktop execution host reachable through an optional bridge for explicitly delegated non-frame-critical computation. It is never a process hosted inside MyVR.
