# Experience Manifestation

An Experience is independent of its client. The same immutable Experience identity may be manifested through AnyApp, WebApp, MyVR, ServerApp, and ConsoleApp. Each host supplies a different environment and capability set; none becomes the canonical owner of Experience meaning.

## Composition, execution, and manifestation

```text
Experience definition / manifest + configuration
                      |
                      v
                   FSM_COS
        dependency resolution / validation
                      |
                      v
                RuntimeAssembly
                      |
              host receives assembly
                      |
                      v
                FSM_Execution
       shared execution lifecycle / outcomes
                      |
             host capability adapters
                      |
       +------+------+------+------+------+
       |      |      |      |      |      |
     AnyApp WebApp  MyVR Server Console
     desktop browser headset remote headless
                       OpenXR compute operator
```

**FSM_COS composes the runtime. FSM_Execution executes composed work. The host connects that execution to its environment.** MyVR is one such host; it owns the VR device/session boundary, not the shared composition or execution kernel.

The typed handoff from `RuntimeAssembly` to FSM_Execution is an upstream integration contract tracked in [FSM_Execution issue #23](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution/issues/23). It is not yet proven in MyVR source. Do not describe the complete path as implemented until the contract and a host integration test demonstrate it.

## Identity

MyVR must never invent a second identity for an Experience. The canonical artifact identity is BundleId + Version + ContentHash. An immersive session has a separate session identity.

The Experience definition/publication authority owns canonical identity and immutable content. MyVR resolves and validates the supplied identity; it does not substitute Git blob provenance or a local display identifier.

## Creator-owned requirements

The Experience creator defines what the Experience requires.

Requirements may include:
- **Required** capabilities needed for entry or a defined feature.
- **Preferred** capabilities or execution locations.
- **Optional** capabilities that improve the Experience when available.
- **Delegable** work that another manifestation may perform.
- **Frame-critical** work that must remain local to the manifestation responsible for immediate presentation or interaction.

A VR device can therefore be insufficient for a particular Experience without being insufficient for MyVR as a client.

## Host responsibilities

The host receives the composed runtime and supplies adapters/capabilities for its environment. For MyVR, those include device/runtime discovery, Android activity lifecycle, OpenXR session lifecycle, frame timing, stereo views, swapchain management, input, spatial presentation, and device recovery.

FSM_Execution owns shared execution lifecycle/orchestration for composed work through its supported contracts. MyVR invokes and integrates that shared execution through a host adapter; it does not create a duplicate executor.

## Immersive interaction, inspection, and creation

MyVR is not limited to passive viewing. It is a spatial host for Experiences that let a participant inspect, navigate, manipulate, design, build, configure, operate, and collaborate inside Workshop content. The headset's tracked view, hands/controllers, spatial pointing, world-space interfaces, audio, and haptics can make those workflows immersive rather than flattening them into a conventional screen.

The ownership boundary remains explicit:

- MyVR owns device observations, spatial input normalization, focus/selection/pointer mechanics, interaction lifecycle, host-side presentation, and delivery of validated semantic intents to the relevant Experience capability.
- The owning Experience/domain owns the meaning of an operation, authorization, validation, authoritative state changes, persistence, and resulting evidence.
- Renderer owns observer-relative representation and draw intent; Visualize owns resource resolution and backend execution.
- StoryBuilder owns authored visitor passage and canonical scene/beat identities, not MyVR.
- FSM_UserIO and other shared contracts may supply input observations and semantic interaction vocabulary; MyVR must adapt them rather than create competing domain rules.

A creation workflow may therefore be fully immersive while its project model, construction rules, and publication authority remain in their owning domains. AnyApp and ServerApp may assist with explicitly delegated non-frame-critical work, but they are optional and cannot be required for headset responsiveness.

## Real-time boundary

The OpenXR frame loop remains MyVR-owned. Waiting for the runtime frame, beginning/ending the frame, locating views, acquiring/releasing swapchain images, and submitting projection layers are device-runtime responsibilities. They are not replaced by a generic workflow runner.

FSM_Execution and the MyVR frame loop cooperate at a deliberate boundary: shared runtime work is executed through the shared execution contract, while pose response, frame scheduling, immediate input, and headset presentation remain local and latency-bounded.

## Capability combinations

Valid Experience arrangements may include any useful combination of AnyApp, WebApp, MyVR, ServerApp, and ConsoleApp. The manifest declares requirements and delegation boundaries; composition and execution resolve the shared runtime; each participating host supplies its own capabilities. These are cooperating manifestations, not five copies of Experience semantics.

The five-host convergence is an architectural target under incremental implementation. Do not claim every host currently loads and executes the same manifest end-to-end until each host adapter and the shared contracts are demonstrated by source and integration evidence.

## Session and state ownership

A MyVR session should distinguish Disconnected, Discovering, Connecting, Connected, Synchronizing, Ready, Immersive, and Suspended.

MyVR owns device-local pose/input state. AnyApp owns services explicitly delegated to it. WebApp owns browser-local state and APIs within its authority. Shared Experience/runtime state follows the canonical Experience and execution contracts.

Conflicts are resolved by protocol semantics, not by whichever client sends last.

## Simultaneous participation

All manifestations may participate in one Experience at the same time. MyVR may provide frame-critical immersive interaction, WebApp browser-native capabilities, AnyApp desktop computation/persistence, ServerApp bounded remote compute, and ConsoleApp operator or batch workflows. Each remains an independent host even while coordinated.

## Co-entanglement

**Co-entangled** is architectural shorthand for coordinated manifestations of the same Experience. It does not imply literal quantum entanglement.
