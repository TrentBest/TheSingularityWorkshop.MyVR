# The Floor Is Lava — Colocated VR Experience

> A shared room. One virtual lava floor. A handful of safe islands. Everyone plays together.

Tracking issue: [#44 — Build The Floor Is Lava](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/issues/44)

## Experience pitch

Players wearing VR headsets in the same physical room enter one shared spatial game. The real floor becomes a slowly moving, glowing lava field. Large safe islands and stepping stones appear across it. Each player sees the same islands, hazards, round timer, and the other players' tracked avatars.

The fun comes from coordination, timing, and choosing a safe next step—not from frantic movement or artificial locomotion.

## Non-negotiable product constraints

- This is a Workshop Experience manifested by MyVR, not a new runtime or engine.
- The virtual lava is a visual treatment of the floor, never a claim that the physical room is safe or obstacle-free.
- Preserve the runtime guardian/play-area boundary and passthrough or equivalent real-world awareness where supported.
- Do not reward jumping, sprinting, climbing, blind turns, or movement outside the verified play area.
- On tracking, boundary, or shared-alignment uncertainty, pause hazards and make the state obvious.
- A player can opt for a stationary spectator/comfort mode.
- A solo round remains available without a network peer.

## Shared-space model

A LAN connection does not establish spatial colocation. Each headset must transform its local tracking space into one agreed session space.

The shared-space contract must expose:
- session-space identity and coordinate convention;
- local-to-session transform and its revision;
- alignment method and confidence/status;
- floor plane and bounded playable polygon;
- calibration, drift, loss, and recalibration events.

Use a platform shared spatial anchor when available behind an adapter. Keep a deliberate calibration fallback, such as a common visual marker and explicit user confirmation. Never assume independently detected room origins coincide. Do not begin a shared round until every active player confirms acceptable alignment.

## Multiplayer model

Use a host-authoritative round state and monotonic round tick. Participants send bounded, timestamped pose/input samples; the host publishes snapshots and discrete game events. Render remote poses with interpolation, expire stale samples, and never extrapolate indefinitely.

The protocol needs explicit join, leave, ready, start, pause, disconnect, reconnect, host-loss, and close behavior. Frame-critical rendering and tracking must never block on network I/O. Start with deterministic fake peers and an in-process transport, then a two-process LAN harness.

## First playable scene

1. A bounded rectangular play area and a confirmed floor plane.
2. A continuous animated lava surface aligned to the floor.
3. A few large, high-contrast safe islands with generous spacing.
4. A short countdown and shared round timer.
5. Two or more tracked player proxies, with clear identity.
6. A simple stepping challenge that never requires jumping or running.
7. Shared pause on tracking/boundary/alignment uncertainty.

Visual direction: deep basalt, bright molten channels, slow convection beneath a translucent heat shimmer, bright island rims, and readable player silhouettes. Keep motion mostly in the material, not in the camera or horizon.

## Ownership boundaries

| Concern | Owner |
|---|---|
| Headset tracking, OpenXR lifecycle, guardian awareness, local frame loop | MyVR |
| Rules, round configuration, hazards, scoring, player-facing semantics | Experience |
| Lava material, islands, avatars, spatial rendering | Visualize / Renderer |
| Session membership, shared clock, pose/event transport, coordinate alignment | Colocation/session adapter |

OpenXR, Vulkan, and vendor-specific spatial-anchor types remain behind MyVR adapters. Do not add them to platform-neutral Experience contracts.

## Delivery gates

- **A — Contracts:** coordinate alignment, multiplayer messages, round state machine, and safety states are testable without a headset.
- **B — Simulation:** deterministic host plus multiple fake clients; test latency, reordering, stale poses, disconnect/reconnect, host loss, and pause.
- **C — One headset:** floor alignment, lava surface, islands, guardian-aware pause, and solo round.
- **D — Colocated pair:** two physical headsets share one room frame, see matching geometry and one another, and remain synchronized over local Wi-Fi.

Issue #42's Experience 0 / Quest frame pipeline remains the prerequisite for physical headset integration. Desktop simulation is useful evidence, but it is not proof of headset runtime compatibility.
