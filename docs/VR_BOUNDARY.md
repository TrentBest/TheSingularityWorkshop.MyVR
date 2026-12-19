# VR Boundary

MyVR translates between Workshop semantics and VR-device capabilities.

```text
Experience semantics
        |
MyVR semantic adapter
        |
scene / spatial layout / interaction / audio / haptics
        |
VR runtime and device APIs
```

The lower boundary is platform-specific; the upper boundary remains platform-neutral.

## Observer

```text
Observer
 |-- position
 |-- orientation
 |-- viewport
 |-- visible extent
 |-- detail horizon
 `-- interaction horizon
```

MyVR maps this semantic observer onto headset tracking. Detail and interaction horizons remain semantic concepts rather than vendor-specific rendering APIs.

## Interaction and creation boundary

MyVR supports more than observation. The device boundary includes spatial selection, pointing, manipulation, world-space controls, navigation, and the delivery of semantic interaction intents to the owning Experience. Those mechanisms can support immersive inspection, authoring, design, construction, configuration, and operation.

MyVR does not become the authority for what a button means or what a construction/authoring operation changes. The owning domain validates the intent, applies its rules, commits authoritative state, and returns an acknowledgement/result. MyVR presents the result and preserves interaction identity/lifecycle. A lost or stale observation must not be treated as a successful action.

## Frame boundary

Frame-critical work includes tracking, view transforms, pose, immediate interaction, and local visual updates. Delegable work includes repository queries, artifact downloads, indexing, non-frame-critical computation, persistence, analytics, and content preparation.

Delegation must never make basic immersive presentation depend on a round trip to AnyApp.

## Runtime choices

WebXR is a possible manifestation route where a browser is available. MyVR is not defined as a WebXR application. The architecture leaves room for WebXR, native clients, device-specific adapters, and future OpenXR implementations.