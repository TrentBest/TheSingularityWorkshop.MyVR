# Implementation Notes

These notes separate intended architecture from source-proven behavior. A diagram or roadmap item is not evidence that an integration exists.

## Dependency and handoff direction

```text
Experience definition / manifest + configuration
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
             host capability adapters
                      |
                      v
                    MyVR
        Android / OpenXR / Vulkan / input
```

- FSM_COS owns composition and returns `RuntimeAssembly`.
- The host receives the assembly and supplies the environment-specific capabilities/adapters.
- FSM_Execution owns the shared execution lifecycle and orchestration of composed work through explicit supported contracts.
- MyVR owns the VR host, device lifecycle, OpenXR frame loop, presentation, and immediate device interaction.
- The typed `RuntimeAssembly` handoff is not yet implemented in FSM_Execution; track it through [FSM_Execution issue #23](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution/issues/23).

MyVR must not make upstream packages depend on Android, OpenXR, Vulkan, or a specific headset SDK.

## Execution and frame scheduling

Do not implement a second shared workflow runner in MyVR. Use FSM_Execution for supported composed-runtime execution and lifecycle once the typed handoff is available.

Do not move the OpenXR frame scheduler into FSM_Execution. MyVR owns `xrWaitFrame`, `xrBeginFrame`, view location, swapchain image acquire/wait/release, projection submission, and `xrEndFrame`. Shared execution must cooperate with this host-owned real-time boundary without blocking pose response or missing the frame budget.

## Rendering ownership

- Renderer owns observer-relative representation selection and platform-neutral `RenderFrame` / `RenderDrawCommand` intent.
- Visualize owns backend-neutral resource resolution, planning, and visualization execution.
- MyVR owns the OpenXR-negotiated Vulkan context, swapchain integration, device-specific resource lifetime, and presentation.
- Do not create a parallel geometry/material registry in MyVR.
- Do not assume copying Renderer resource IDs supplies geometry/material bytes or GPU resources.
- A Vulkan backend must be able to borrow the OpenXR host's negotiated instance/device/queue without destroying host-owned objects. It must implement real resource allocation/upload/command submission and integrate OpenXR swapchain images before MyVR can claim rendering works.

## First end-to-end Experience

The first visitor journey is two distinct canonical Experiences:
1. Experience 0 — Workshop Moniker, the initial arrival/identity threshold.
2. Workshop Experience — the distinct creative home and parent-ecosystem admission/publication authority.

Resolve both identities and immutable artifacts through Experiences contracts. Do not invent BundleId, version, content hash, or substitute a Git blob SHA. MyVR presents the Moniker first, then provides an explicit transition to the Workshop Experience. Running an Experience does not grant parent-ecosystem publication rights.

## Verification sequence

1. Host-independent tests for Experience identity validation, runtime handoff contract, lifecycle transitions, cancellation, stereo projection data, frame-state transitions, and swapchain image ownership.
2. Integration tests using the real FSM_COS RuntimeAssembly and the FSM_Execution contract once the typed handoff is implemented.
3. Android/OpenXR host tests for lifecycle, view configuration, swapchain selection, frame submission, and error-path cleanup.
4. Renderer → Visualize → borrowed Vulkan context/resource path tests, including real resource upload and presentation-target interop.
5. Shader/asset packaging checks for the Moniker Experience.
6. Desktop/headless harness exercising as much of the frame/render/delegation path as possible.
7. Physical Quest runtime compatibility and visual confirmation as the final gate.

Android APK build/package evidence is not proof of frame submission or physical-device compatibility.
