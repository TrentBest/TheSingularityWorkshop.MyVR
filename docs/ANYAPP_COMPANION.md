# AnyApp Companion Boundary

AnyApp can act as a desktop companion to MyVR.

```text
MyVR
immersive client
    |
bounded companion protocol
    |
AnyApp
 desktop services
```

A desktop can provide larger local storage, artifact caching, CPU-heavy computation, suitable desktop GPU workloads, persistence, authoring tools, and local-system connections.

## Not a remote shell

MyVR must not send arbitrary shell commands, filesystem paths, assemblies, process launches, or unrestricted reflection instructions. The companion contract exposes named, bounded capabilities.

## Availability

MyVR must remain meaningful without AnyApp. A disconnected companion causes capability loss, not semantic corruption.

## Bridge alignment

The existing WebApp <-> AnyApp bridge establishes useful vocabulary: protocol version, session identity, Experience identity, capabilities, lifecycle state, heartbeat, bounded events, and explicit errors. MyVR should reuse these concepts where appropriate while keeping transport replaceable.

## Relationship to ServerApp

AnyApp is an independent desktop host and optional local companion. It is not required for MyVR startup, is not a mandatory proxy for remote computation, and is not the default remote execution authority.

**ServerApp is the preferred optional remote-compute host** when an Experience needs governed desktop/server workloads beyond the device. The Experience declares which workloads are required, preferred, optional, delegable or frame-critical; the available hosts advertise capabilities and resource limits; the user authorizes any pairing, data transfer or paid resource use. ServerApp may host bounded simulation, world generation, AI/reasoning, content preparation and suitable GPU workloads when its concrete role adapter supports them.

MyVR retains device-local tracking/input, immediate interaction, OpenXR frame scheduling, swapchain/display submission, device audio/haptics, safety and required late pose correction/reprojection. Remote work must never block the headset's next frame. Eligible Experiences must remain usable without AnyApp or ServerApp; loss of a companion is a capability/degraded-mode event, not permission to corrupt authoritative Experience state.

This is an architectural placement preference, not a claim that ServerApp already provides MyVR pairing, a network workload protocol, GPU capability reservation or remote presentation streaming. Those capabilities require their own contracts, implementation and device/desktop acceptance evidence.