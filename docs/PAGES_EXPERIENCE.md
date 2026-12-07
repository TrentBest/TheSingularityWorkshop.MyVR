# MyVR Pages Experience

**Status:** authored browser preview; deployment not performed  
**Owner:** MyVR (device-host truth and implementation); StoryBuilder (shared visitor journey and narrative continuity)

## Visitor premise

MyVR is the Workshop's immersive host: the same canonical Experience can be presented spatially without MyVR becoming the owner of Experience identity, story, composition, or shared execution.

The page is an **arrival bay / evidence console**, not a simulated headset. It uses a silent five-beat introduction (threshold, identity, composition, presentation, invitation), followed by an explorable evidence console. This is a deliberate domain-specific instrument-panel model rather than generic FPS/RPG movement. The external Moniker SVG is illustrative visual source material, not live Renderer/Visualize output.

## Interaction and accessibility

- Begin, Skip, Replay, Back, and Continue controls are visible and keyboard reachable.
- Left/right arrows navigate beats; Escape skips to the evidence console.
- The sequence is silent; no audio playback or media permission is requested.
- Reduced-motion preference disables automatic progression and animated transitions; the visitor uses the manual controls.
- The evidence console labels the browser experience as a preview, not live headset telemetry.
- Responsive layout supports narrow screens; all core content remains readable without animation.

## Five-beat sequence

1. **Threshold:** Experiences retain identity across manifestations.
2. **Identity:** Experience 0 — Workshop Moniker — is the intended first arrival; canonical identity must come from Experiences.
3. **Composition:** FSM_COS composes and returns RuntimeAssembly.
4. **Presentation:** FSM_Execution owns shared execution; MyVR owns the OpenXR frame/device boundary.
5. **Invitation:** Moniker threshold leads to the distinct Workshop Experience destination.

## Evidence shown

- MyVR development baseline: `7807a33cb328f40a2d2392daff76e0bbe2e96dcd` (documentation-only).
- PR #39 exact-head MyVR CI: [run 223](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/47268685721), passed.
- PR #39 exact-head Quest 2 Android Host: [run 172](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/47268685724), passed. This is build/package evidence, not physical Quest rendering.
- Development Sith Policy: [run 97](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/47690986899), passed at the development SHA.

## Explicit non-claims

This browser preview does not connect to a headset, run FSM_COS or FSM_Execution, resolve canonical Experience artifacts, submit OpenXR frames, render through the OpenXR-owned Vulkan device, or prove physical Quest compatibility. It is not a replacement for the actual Moniker Experience.

## Upstream gates

- [Experiences #74](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/74): immutable published Experience identity.
- [FSM_Execution #23](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution/issues/23): typed RuntimeAssembly execution contract.
- [MyVR #42](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/issues/42): Experience 0 and Quest 2 execution pipeline.
- [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21): shared visitor journey and destination coordination.

## Validation and publication

`.github/workflows/pages-preview.yml` validates the static artifact and uploads it for review. It intentionally does not deploy GitHub Pages. StoryBuilder retains canonical destination ID/route authority; no destination ID or route is invented here.
