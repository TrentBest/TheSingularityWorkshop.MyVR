# Roadmap

## Phase 0 — Architecture and domain boundaries

Define MyVR as the VR manifestation/host and align its contracts with Experiences, FSM_COS, FSM_Execution, Renderer, Visualize, AnyApp, WebApp, and the Quest runtime.

The execution path is:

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

FSM_COS composes; FSM_Execution executes composed work; the host connects it to its environment. The typed RuntimeAssembly handoff is tracked in [FSM_Execution #23](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution/issues/23) and is not yet proven in MyVR.

## Phase 1 — Device and host skeleton

Establish the client project, detect VR/runtime capabilities, expose a minimal capability model, create a testable session state machine, and establish a semantic-to-VR boundary. Keep Android/OpenXR/Vulkan APIs behind MyVR-owned adapters.

## Phase 2 — Shared runtime handoff

Consume the canonical RuntimeAssembly contract from FSM_COS and the typed execution contract from FSM_Execution through a MyVR host adapter. Verify that the host can provide required capabilities, start/observe/cancel execution, and report terminal outcomes without taking ownership of the shared execution engine.

This phase must be implemented and tested, not represented by documentation alone.

## Phase 3 — Canonical Experience selection

Resolve Experience 0 (Workshop Moniker) and the distinct Workshop Experience through the Experiences publication/resolution contract. Validate immutable identity and declared capability requirements. Do not invent IDs, versions, or content hashes.

## Phase 4 — First immersive Experience

Open Experience 0 by default, render the actual authored Moniker Experience, and provide an explicit transition into the distinct Workshop Experience. The Moniker is not a disposable splash screen or generic placeholder.

## Phase 5 — Quest runtime and rendering

Implement runtime-selected stereo view configuration, swapchain creation, lifecycle-correct OpenXR frame loop, Vulkan rendering, projection submission, error-path resource cleanup, and Android pause/resume/session-loss recovery.

Integrate Renderer draw intent with Visualize resource resolution and an OpenXR-compatible borrowed Vulkan context. Add shader/asset packaging checks.

## Phase 6 — Companion

Connect MyVR to AnyApp only when the Experience requires or benefits from desktop capabilities. Negotiate explicit capabilities, bind requests to Experience/session identity, bound payloads/timeouts/cancellation, and provide deterministic disconnected fallback.

AnyApp remains a separate optional desktop process. Frame-critical work remains local.

## Phase 7 — Shared Experience and spatial depth

Demonstrate the same canonical Experience across WebApp, AnyApp, and MyVR. Expand observer/camera model, spatial layout, detail horizon, interaction horizon, controller/hand interaction, and appropriate audio/haptic affordances.

## Phase 8 — Device expansion

Add additional runtimes and device-specific optimization behind adapters. Preserve the shared Experience identity and execution contracts.

## Non-goals

MyVR is not Unity infrastructure, a second desktop host, a second composition OS, a duplicate shared executor, a repository server, a remote-control shell, a replacement for WebApp, or a requirement for every Experience.
