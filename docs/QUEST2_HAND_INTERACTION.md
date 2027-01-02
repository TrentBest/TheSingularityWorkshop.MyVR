# Quest 2 hand-first interaction and ConstructorBots vertical slice

**Status (2027-01-01):** native OpenXR hand-tracking acquisition and the Visualize-backed two-eye smoke projection path are source-integrated. Exact-head MyVR CI and signed ARM64 APK build pass. Physical Quest 2 runtime/pixel confirmation, live hand-joint acquisition, visible hand rendering, and semantic interaction remain unverified or incomplete.

## Product requirement

The first ConstructorBots MyVR build follows the cross-host playable slice in [ConstructorBots #40](https://github.com/TrentBest/ConstructorBots/issues/40): it is a native immersive app whose primary interaction is the player's tracked hands. A controller-only port of the browser game does not satisfy the target. The Quest 2 must show the player's hands in the world and let the player use them to approach, point at, inspect, and operate the actual ConstructorBots workcell.

The canonical Moniker remains the intended arrival identity. [Experiences #74](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/74) owns the unresolved immutable publication identity. Until that contract and the shared runtime path can resolve it, a clearly labelled development-only Foundry fixture may be used for engineering iteration. It must not invent an Experience ID, BundleId, version, or content hash.

## Ownership

- **MyVR Android host:** OpenXR hand-tracking capability negotiation, hand trackers, joint/location sampling at predicted display time, tracking validity/confidence/loss, coordinate conversion, local hand representation timing, and teardown/recreation.
- **MyVR portable core:** host-neutral hand observations and semantic interaction lifecycle; no OpenXR, Android, or vendor SDK types.
- **Gestures / FSM_UserIO:** shared spatial-affordance and semantic-input contracts, once dependency-policy and exact source contracts permit their use. Do not add a parallel gesture evaluator.
- **ConstructorBots:** owns the Worksite, station proximity/authorization, declared interaction capabilities, semantic intent validation, FSM_API agent lifecycle, Simulation delivery/dispatch/work/completion, and authoritative output.
- **Renderer / Visualize:** render the Worksite and tracked hand representations through the same scene/presentation pipeline; no MyVR-owned geometry/material registry.
- **Physics:** owns authoritative contact and collision when the relevant dynamic/character contracts are available.
- **AnyApp:** optional paired desktop-local service for bounded non-frame-critical work such as artifact caching/materialization, persistence, indexing, content preparation, and suitable heavy CPU/GPU computation. It is not required to launch or render MyVR.
- **ServerApp:** optional governed remote compute when a desktop-local peer is unavailable or the workload is intentionally remote.

## Quest 2 hand input path

1. During OpenXR instance setup, enumerate runtime extensions and enable hand tracking only when the Quest runtime advertises the required extension(s). Treat unsupported capability as an explicit diagnostic, not a silent fake hand.
2. Create left/right hand trackers for the active session; destroy/recreate them across session loss and runtime teardown in the required order.
3. Locate hand joints at the frame's predicted display time in the same application space used for head views. Preserve timestamps, coordinate-frame identity, confidence/validity, and explicit tracking-loss state.
4. Normalize joint data into portable MyVR spatial observations. Reject non-finite, stale, invalid, or out-of-order samples. Do not infer a hand pose when tracking is lost.
5. Drive visible hand representations from local headset data. Remote AnyApp/ServerApp work must never be in the pose-to-photon path.
6. Feed gestures through the shared spatial-affordance/semantic-input boundary. Keep point, inspect, grab/manipulate, and release as distinct intents. A gesture is a request, not authorization.
7. Require the existing ConstructorBots host authorization and in-range inspected workcell before dispatch. Use an explicit confirmation interaction for the irreversible dispatch action; the Experience still validates `workshop.construction.machine-dispatch.v1` and the exact project/workcell/vehicle state.
8. On tracking loss, focus loss, session pause, cancellation, or hand-tracker destruction, release held interactions and cancel incomplete manipulation. Never convert loss into a successful action.

The Android package declares the Quest hand-tracking permission and optional feature, and the host negotiates `XR_EXT_hand_tracking` only when the runtime advertises it. The source/build path is implemented and CI-validated; the extension/permission combination still needs confirmation on a physical Quest 2 runtime before claiming hardware operation. Do not assume controller tracking is equivalent to hand tracking.

## First playable loop

- Enter the Workshop Moniker when canonical identity and resolution are available; otherwise show a clearly marked development-only Foundry entry without impersonating a published Experience.
- See the actual ConstructorBots Worksite in stereo, with tracked hands visible.
- Approach the workcell using the selected host-neutral locomotion contract.
- Point/pinch to inspect it; the host performs the existing proximity and authorization checks.
- Use a deliberate hand interaction to confirm dispatch.
- Watch the existing delivery → dispatch → working → completed lifecycle and Simulation-owned output.
- Pick up, place, or manipulate a worksite object only where the owning Experience exposes an authorized semantic operation.

A controller-only interaction demo, diagnostic TextView, empty projection frame, or fabricated bot animation is not acceptance.

## AnyApp local companion boundary

When the user's desktop is paired, AnyApp is the preferred **local companion** for bounded heavy work that is a poor fit for the headset: artifact retrieval/materialization and caching, persistence, indexing, content preparation, large non-frame-critical simulation batches, and supported workstation CPU/GPU jobs.

The companion must be explicitly paired/authorized and expose named, bounded capabilities with request identity, cancellation, resource limits, deadlines, and explicit result/error states. Do not expose arbitrary shell, filesystem, process, or reflection operations. MyVR must remain independently launchable and must continue its next frame, hand tracking, immediate interaction, and presentation if AnyApp disconnects. No remote result may be required to complete the current XR frame.

ServerApp remains the optional governed remote-compute manifestation. AnyApp is the local desktop peer; it is not a mandatory proxy or replacement for ServerApp's remote-host role. The transport and workload contract must be reused from shared Workshop bridge/host contracts where available, not invented as a MyVR-only RPC framework.

## Current implementation checkpoint

The Android host source resolves the native `XR_EXT_hand_tracking` entry points, creates session-owned left/right trackers, samples the 26-joint set at the predicted display time in the same app space as the stereo views, and publishes SDK-neutral `HandJointObservation` / `SpatialPoseObservation` values. Runtime validity/tracked flags map to explicit `Tracked`, `NotTracked`, and `Lost` states; inactive or unavailable hands publish loss rather than stale poses. Trackers are torn down before their owning OpenXR session resources. OpenXR does not expose a numeric confidence value in this extension, so the host's confidence is a state mapping, not a measured probability.

The Visualize-backed stereo rendering path is now source-integrated: MyVR borrows the OpenXR-negotiated Vulkan device/queue, maintains per-eye image leases, renders a shared world-space smoke triangle into both runtime color images with Visualize-owned depth attachments, waits for both fences, releases the images, and submits a two-view projection layer. This is only a rendering smoke test; it is not the ConstructorBots Worksite or visible hand rendering.

Latest verified MyVR application-source checkpoint `f5a95b24` passed MyVR CI #53227203192 (**114/114** tests), Quest 2 Android Host #53227203083 (signed ARM64 APK; Quest/OpenXR manifest, OpenXR loader, and both Visualize shader assets verified), Sith Policy #53227203081, and Pages #53227203387. The APK is a source/build/package proof only. Visualize development head `d955165a` passed 318/318 tests, GUI/SVG integration, Vulkan software-transfer, Drone Construction frame, Observer-driven Renderer, and Capsule Clinic proofs. No physical Quest 2 runtime test has been recorded.

The remaining hand-first gates are physical confirmation that the runtime exposes the negotiated hand-tracking capability, live hand-joint acquisition, visible hand representation through Renderer/Visualize, shared Gestures/FSM_UserIO semantic interaction, and the actual ConstructorBots Worksite/dispatch loop. The portable observations are not yet connected to the shared semantic interaction boundary.

## Evidence gates

Keep separate evidence for: extension enumeration/build, deterministic portable tests, Android ARM64 packaging, runtime session/hand-joint acquisition, visible hand rendering, semantic interaction tests, and physical Quest 2 play. A successful APK build is not evidence of hand tracking or rendering. Record exact Quest runtime/device details only after a real headset test.
