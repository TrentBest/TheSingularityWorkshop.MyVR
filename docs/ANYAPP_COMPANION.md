# AnyApp Companion Boundary

AnyApp can act as MyVR's **local desktop companion** when the user chooses to pair the desktop with the headset.

```text
Quest 2 / MyVR
immersive client
    |
explicit pairing + bounded capability protocol
    |
AnyApp
desktop-local services and compute
```

## What the desktop can do

When paired and authorized, AnyApp is the preferred local peer for work that is useful to the Experience but inappropriate for the headset's latency, memory, power, or thermal budget:

- Local artifact retrieval, verification, materialization, and caching.
- Persistence, indexing, search, and repository access.
- Content preparation and larger non-frame-critical simulation batches.
- Suitable desktop CPU/GPU computation and authoring tools.
- Local-system connections exposed through named, permissioned capabilities.

This is an opportunity to make the Quest 2 the immersive client while the desktop does the heavier lifting. It is not a requirement for the first headset launch, first visible frame, hand tracking, or immediate interaction.

## Not a remote shell

MyVR must not send arbitrary shell commands, filesystem paths, assemblies, process launches, or unrestricted reflection instructions. The companion contract exposes named, bounded capabilities with explicit request identity, resource limits, deadlines, cancellation, and result/error states. Pairing and data transfer require user authorization.

## Availability and frame isolation

MyVR must remain meaningful without AnyApp. A disconnected companion causes capability loss or a documented degraded mode, not semantic corruption. The headset owns OpenXR frame scheduling, tracking, hand pose, immediate interaction, local visual updates, audio/haptics, and presentation. A companion round trip must never block the next frame or authorize an interaction by itself.

## Relationship to ServerApp

AnyApp is the **local desktop peer**. ServerApp is the optional governed remote-compute manifestation when work is intentionally hosted remotely or a paired desktop is unavailable. ServerApp may host bounded simulation, world generation, AI/reasoning, content preparation, and suitable GPU workloads when its concrete role adapter supports them.

These roles are complementary. AnyApp is not a mandatory proxy for ServerApp, and ServerApp is not required for local desktop offload. The Experience declares which capabilities are required, preferred, optional, or delegable; available hosts advertise concrete capabilities and limits; the user authorizes pairing, data transfer, and paid resource use.

This document describes the intended placement and safety boundary. It does not claim that MyVR↔AnyApp pairing, a Quest transport, workload reservation, GPU delegation, or remote presentation streaming is already implemented. Reuse shared Workshop bridge/host contracts where available; do not create a MyVR-only RPC or remote-shell protocol.
