# Roadmap

## Phase 0 — Architecture and domain boundaries

**Status: architecture documented; upstream execution handoff remains open.**

The intended application path is:

```text
Experience manifest -> FSM_COS -> RuntimeAssembly
                                    |
                              host receives
                                    |
                              FSM_Execution
                                    |
                              host adapters
                                    |
                                   MyVR
```

FSM_COS composes; FSM_Execution executes composed work through its supported contract; the host connects it to its environment. The typed RuntimeAssembly handoff is tracked in [FSM_Execution #23](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution/issues/23) and is not yet proven in MyVR.

## Phase 1 — Portable core and device-session bootstrap

**Status: implemented foundation.**

- [x] Portable .NET 10 core project and deterministic .NET 10 test project.
- [x] Immutable Experience identity value contract, separate from MyVR session identity.
- [x] Explicit host-independent session lifecycle and invalid-transition rejection.
- [x] Device capability snapshot and runtime-adapter seam.
- [x] Tested DeviceSessionLifecycleBridge wired to Android/OpenXR lifecycle events through a DeviceRuntimeSession independent of Experience selection.
- [x] Separate .NET 10 Android ARM64 Quest host.
- [x] Khronos Android OpenXR loader initialization, HMD system selection, runtime-selected Vulkan device, OpenXR session, and LOCAL reference-space creation.
- [x] Android/OpenXR lifecycle event pump, READY/resume gating, STOPPING handling, and ordered teardown.
- [x] Runtime-paced `xrWaitFrame` / `xrBeginFrame` / `xrEndFrame` cadence with empty (zero-layer) frame submission.
- [x] Primary-stereo `xrLocateViews` for renderable frames, validating two eye poses and preserving asymmetric FOV in portable SDK-neutral values.
- [x] Portable stereo frame/image lifecycle guard and deterministic tests.
- [x] Host-independent primary-stereo view-configuration validation and common swapchain format/dimension/sample selection contract.
- [x] Portable spatial observation values with source/effector identity, monotonic timestamps, named coordinate frames, tracking confidence/loss state, rigid frame conversion, and per-effector ordering tests; source/effector lookup applies the same identity normalization as observation creation, with a regression test.
- [x] Device-neutral observation contract aligned at the field boundary with Gestures' deterministic spatial evaluator (effector, monotonic timestamp, named frame, metre position, confidence, tracking state); MyVR retains source identity/orientation for host responsibilities.
- [ ] Add the typed MyVR-to-Gestures evaluator adapter only after CiAi #21's exact-commit dependency-policy gate is implemented and the proposed source/package edge is explicitly approved.
- [x] Enumerate native primary-stereo view configurations and Vulkan formats, apply the portable selection contract, create separate left/right swapchains, and enumerate runtime-owned Vulkan images.
- [x] Core CI and Android APK build/package workflows.

Still required in this phase:

- [ ] Production device capability reporting and runtime-loss/reconnect integration coverage.
- [ ] Acquire live OpenXR controller/hand observations, calibrate coordinate-frame conversion, and map runtime clock timestamps into the portable observation contract.
- [ ] Verify the Android host against the actual target runtime before calling the bootstrap physically compatible.

The Android activity still displays diagnostic text. The frame loop currently submits no projection layer; no rendered Experience is claimed.

## Phase 2 — Shared runtime handoff

Consume the canonical RuntimeAssembly contract from FSM_COS and the typed execution contract from FSM_Execution through a MyVR host adapter. Verify that the host can provide required capabilities, start/observe/cancel execution, and report terminal outcomes without taking ownership of the shared execution engine.

This phase must be implemented and tested, not represented by documentation alone. See [FSM_Execution #23](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution/issues/23).

## Phase 3 — Canonical Experience selection

Resolve Experience 0 (Workshop Moniker) and the distinct Workshop Experience through the Experiences publication/resolution contract. Validate immutable identity and declared capability requirements. Do not invent IDs, versions, or content hashes. See [Experiences #74](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/74).

## Phase 4 — First immersive Experience

Open Experience 0 by default, render the actual authored Moniker Experience, and provide an explicit transition into the distinct Workshop Experience. The Moniker is not a disposable splash screen or generic placeholder.

## Phase 5 — Quest rendering pipeline

**Current sub-gate:** runtime-paced frames, primary-stereo view location, native stereo swapchain/image enumeration, and a two-eye acquire/wait window before release are source-integrated at `d32505c`. The window is ready for Renderer/Visualize insertion, but no Vulkan drawing or projection presentation is implemented; exact-head CI is pending.

- [x] Enumerate runtime-supported primary-stereo view descriptors and swapchain formats; apply the portable selector.
- [x] Create separate left/right swapchains and enumerate runtime-owned Vulkan images.
- [x] Implement per-renderable-frame acquisition/wait of both eye images before either release, guarded by `ImmersiveFrameSubmission` (source-integrated at `d32505c`; included in the exact-head Android build/package pass at `ea7d551`).
- [x] Require both eye images to be marked rendered after wait and before release before the portable guard permits projection-layer preparation.
- [ ] Build projection views from runtime-located poses/FOV and acquired image subresources.
- [ ] Submit the projection layer through `xrEndFrame`.
- [ ] Implement Vulkan rendering into OpenXR-owned swapchain images using the negotiated device.
- [ ] Integrate Renderer draw intent with Visualize resource resolution and a borrowed host-owned Vulkan context.
- [ ] Add shader/asset packaging checks and desktop/headless rendering harness.
- [ ] Prove pause/resume, STOPPING, loss, and teardown do not leak acquired images or submit frames outside a running session.

## Phase 6 — Companion

Connect MyVR to AnyApp only when the Experience requires or benefits from desktop capabilities. Negotiate explicit capabilities, bind requests to Experience/session identity, bound payloads/timeouts/cancellation, and provide deterministic disconnected fallback.

AnyApp remains a separate optional desktop process. Frame-critical work remains local.

## Phase 7 — Immersive participation and creation

Demonstrate the same canonical Experience across WebApp, AnyApp, and MyVR while preserving each host's authority boundary. Expand observer/camera model, spatial layout, detail horizon, and interaction horizon. Implement controller/hand input, world-space GUI, spatial selection/manipulation, and semantic intent delivery so MyVR can host immersive inspection, authoring, design, construction, configuration, and operation workflows. The owning Experience/domain remains authoritative for validation, state mutation, persistence, and outcomes. Add appropriate audio/haptic affordances.

## Phase 8 — Workshop domain destinations

After the canonical Moniker → Workshop transition, add domain-owned destinations without moving their simulation or construction authority into MyVR.

- **SingularityBunnies — Living Field Station:** consume the Experiences-owned definition and Bunnies-owned deterministic simulation snapshots/telemetry. Start with a bounded population and verify simulation cost separately from Renderer/Visualize presentation cost. The production path is native domain state → Renderer observation/frame → Visualize borrowed-context Vulkan execution → MyVR stereo presentation; a browser/Three.js exhibit is not a substitute.
- **ConstructorBots — Construction Foundry:** consume ConstructorBots-owned Simulation entities and worksite/station semantics. Complete one first-person work loop with validated input, Physics contact/grounding, authoritative Simulation updates, Renderer/Visualize presentation, and acknowledged station interaction before expanding vehicles, formations, or large-scale scenes.
- **Narrative continuity:** consume StoryBuilder-owned destination, scene/revision, authored-beat, route, and atlas identities read-only. Descriptive labels in MyVR are not canonical narrative IDs.
- **Artifact authority:** Experiences #82 tracks the authored destination definitions; Experiences #74 remains the immutable published artifact/package-byte identity gate. Do not launch a destination whose required immutable identity or resource closure is unavailable.

The first target is a small, fully authoritative and visibly rendered experience—not maximum population or an impressive but non-interactive cinematic.

## Phase 9 — Device expansion

Add additional runtimes and device-specific optimization behind adapters. Preserve the shared Experience identity and execution contracts.

## Non-goals

MyVR is not Unity infrastructure, a second desktop host, a second composition OS, a duplicate shared executor, a repository server, a remote-control shell, a replacement for WebApp, or a requirement for every Experience.
