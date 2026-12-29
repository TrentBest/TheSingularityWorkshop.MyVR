# Host Mycelium: adaptive capability and affordance mapping

**Status:** partially implemented. The portable snapshot contract, deterministic freshness/availability checks, and first Quest Android discovery population are source-integrated and CI-validated. User-controlled export, full permission/revocation reporting, typed host constraints, and shared semantic calibration remain unimplemented.

## Product idea

The Workshop should behave like a living, adaptive ecosystem that establishes a useful relationship with the device hosting it. The fungus/mycelium analogy describes how the ecosystem discovers the host's available structures, maps their connections, learns which permitted interactions produce which outcomes, and adapts its own manifestation to the host.

The intended loop is:

1. **Discover** what the host and runtime actually expose.
2. **Map** capabilities to stable, semantic affordances.
3. **Ask / authorize** before using permissions or capabilities that require user approval.
4. **Observe** explicit user interactions and their outcomes.
5. **Learn** a bounded mapping: "when this user performs this input in this context, request this semantic action."
6. **Validate** the requested action with the owning Experience/domain.
7. **Adapt** presentation, interaction, and workload to the capabilities and constraints of this host.
8. **Reconcile** when capabilities disappear, permissions are revoked, tracking is lost, or the host changes.

This is symbiosis, not covert infection. No hidden control, permission bypass, input capture outside the app, privilege escalation, arbitrary host command execution, or autonomous experimentation against the user's device.

## The host map

The map is a versioned, inspectable snapshot of:

- **Host identity:** platform family, runtime identity/version, device class, and relevant hardware profile.
- **Capabilities:** what is available, unavailable, permission-gated, or temporarily degraded.
- **Inputs:** hands, controllers, gaze, keyboard, pointer, voice, touch, and other modalities only when the host/runtime explicitly exposes them.
- **Outputs:** stereo display, audio/haptics, spatial anchors, passthrough, and other explicitly granted presentation channels.
- **Constraints:** frame budget, display configuration, memory budget, thermal/power state, tracking quality, and lifecycle state.
- **Affordances:** semantic operations the current Experience makes available in the current context.
- **Evidence:** source of each observation, timestamp, validity, permission/consent state, and confidence where the source genuinely supplies it.

A discovered capability is not an entitlement. A device may report a feature while the user has not granted permission, the current Experience does not need it, or the current context is not authorized to use it.

## Learning interaction mappings

The learner must not become a second gesture engine or a second Experience authorization system.

- Gestures and FSM_UserIO remain the shared input/semantic interaction path, subject to their existing dependency and ownership gates.
- The host adapter normalizes raw device observations into shared input contracts.
- The mapping layer associates a user's explicit, confirmed input pattern with a semantic intent in a declared context.
- The Experience declares which intents are available and validates them.
- The owning domain remains authoritative for range, permissions, state transitions, and consequences.
- A learned mapping can propose or invoke only an allowlisted semantic intent. It cannot invent new powers for the host or Experience.
- Learning is transparent and reversible: show the mapping, allow correction/reset, and do not silently repurpose a gesture that already has an established meaning.
- Do not infer a mapping from an accidental movement or a failed/ambiguous outcome. Require explicit user confirmation during calibration.
- Track mapping provenance and confidence; confidence is not a substitute for authorization.

Example: a user deliberately pinches while pointing at a ConstructorBots workcell and confirms "inspect". MyVR records a contextual mapping from the user's selected hand interaction to the shared 'inspect' intent. ConstructorBots still decides whether that workcell can be inspected. A later explicit 'dispatch' operation remains a separate intent and requires its own confirmation and domain authorization.

## Quest 2 as the first organism-host experiment

Quest 2 is a first-class optimization target, not the universal architecture.

The initial map should report, where actually exposed:

- OpenXR runtime and extension availability.
- HMD identity, view configuration, eye dimensions, FOV and refresh configuration.
- Vulkan physical device, driver/API details, supported formats and queue configuration.
- Stereo swapchain lifecycle and frame timing.
- Hand-tracking availability, per-hand/joint validity and tracking loss.
- Controller/input profile availability and action state.
- Android lifecycle, focus/session transitions, thermal/power and memory observations available through supported APIs.
- Guardian / play-space boundaries only through documented runtime contracts and only for the purpose the user has authorized.

Never assume camera, microphone, eye tracking, room mesh, passthrough, or environment data is available merely because the hardware may contain it. Each requires explicit runtime support, permission, purpose, and user control.

## Host adaptation

Renderer selects observer-relative representation and work cadence. Visualize executes graphics work. MyVR owns runtime/device integration and maps runtime observations into shared contracts. Experiences own semantic affordances and world state. FSM_UserIO/Gestures own the shared semantic interaction vocabulary. AnyApp and ServerApp may provide explicitly negotiated non-frame-critical capabilities, but neither is required for local tracking, interaction, or presentation.

Adaptation can choose a different input modality, simplify visual detail, lower nonessential update frequency, or move an eligible background workload to an authorized companion. It must never silently move frame-critical work off-headset.

## Diagnostic record

Each host-map snapshot should be exportable as a structured diagnostic artifact containing:

- schema/version and capture timestamp;
- platform/device/runtime identity at the least detailed level needed;
- capability identifier, state, source, and permission status;
- active input profiles and semantic mappings (not raw personal movement history);
- display/graphics configuration and relevant frame/performance measurements;
- tracking validity/loss and lifecycle transitions;
- adaptation decisions and reasons;
- errors, unsupported capabilities, and fallback decisions.

Default to local storage and minimal collection. Export or share only through an explicit user action. Do not record raw hand-motion histories, room scans, microphone/camera data, or other sensitive observations by default.

## Delivery stages

1. **Portable host-map contract:** deterministic, SDK-neutral models for capabilities, provenance, state, constraints, and change/revocation.
2. **Quest discovery adapter:** populate the map from OpenXR, Vulkan, and supported Android observations; mark unobserved values unknown rather than guessing.
3. **Diagnostic surface/export:** readable in-headset status plus structured, user-exported report.
4. **Shared input bridge:** connect native hand/controller observations to approved Gestures/FSM_UserIO contracts; no duplicate evaluator.
5. **Explicit calibration:** user labels and confirms input-to-intent mappings; deterministic tests cover ambiguity, revocation, context, and reset.
6. **Experience-aware adaptation:** only declared intents and capabilities; owning Experience validates every consequential operation.
7. **Cross-host portability:** carry semantic mappings where appropriate, while revalidating host capabilities and asking before enabling a new host-specific mapping.

## Acceptance gates

- [ ] Portable tests prove unknown, available, permission-required, unavailable, degraded, revoked, and stale capability states.
- [ ] No host action is invoked merely because a capability is discovered.
- [ ] A mapping requires explicit user calibration/confirmation and is visible, editable, and resettable.
- [ ] Capability loss or permission revocation disables dependent mappings safely.
- [ ] Domain authorization remains authoritative for every consequential Experience action.
- [ ] Quest 2 diagnostics distinguish runtime-reported facts, app observations, and unavailable data.
- [ ] No broad Quest/hardware claim without physical-device evidence.
- [ ] No arbitrary OS command, shell, process, filesystem, or background input-monitoring surface is introduced.


## First Quest host population slice

The Quest Android host now constructs a fresh `HostCapabilityMap` from concrete lifecycle and initialization facts after OpenXR/Vulkan/session setup. Its diagnostic TextView displays each observation with state and source identifier. The first population slice covers:

- Android activity lifecycle presence;
- OpenXR instance and HMD system acquisition;
- OpenXR-negotiated Vulkan instance and device creation;
- primary-stereo left/right swapchain creation and image enumeration;
- `XR_EXT_hand_tracking` extension advertisement;
- left/right hand-tracker creation;
- first successful active-hand joint sample.

The map uses the runtime identifier `openxr.android`; it does not claim a headset model or OpenXR runtime vendor identity that the current host has not queried. Hand tracking is marked unavailable when the extension is not advertised, degraded when advertised but both trackers are not present, and available only when both trackers exist. Joint sampling remains unknown until an active sample is observed.

The adapter now retains the exact OpenXR instance-extension names advertised by the active runtime and the exact extension names requested at successful instance creation. The diagnostic surface distinguishes the advertised inventory from the enabled set and reports the hand-tracking extension's enabled state separately. This is runtime-derived inventory, not a claim that every advertised extension is usable by the current Experience.

This remains a diagnostic snapshot, not a live authorization service. It does not request permissions, invoke host actions, retain raw joint histories, or authorize Experiences. The Android status surface is diagnostic text, not an in-headset spatial UI, and there is no user-initiated structured export yet. Android permission grant state, thermal/performance metrics, controller action/profile state, typed resource constraints, and explicit runtime revocation events are not yet represented as observations. The host currently refreshes the map during initialization and when the first active hand sample is seen; continuous lifecycle/capability reconciliation is still required. Physical Quest behavior remains unverified.
