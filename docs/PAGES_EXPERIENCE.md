# MyVR Pages Experience

**Status:** authored browser preview; deployment not performed  
**Owner:** MyVR (device-host truth and implementation); StoryBuilder (shared visitor journey and narrative continuity)

## Visitor premise

MyVR is the Workshop's immersive host: the same canonical Experience can be presented spatially without MyVR becoming the owner of Experience identity, story, composition, or shared execution.

The page is an **arrival bay / evidence console**, not a simulated headset. It uses a silent five-beat introduction (threshold, identity, composition, presentation, invitation), followed by an explorable evidence console. The external Moniker SVG is illustrative visual source material, not live Renderer/Visualize output.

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

## Source and validation evidence

- Current source-integrated revision: [`c2bcf987`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/c2bcf987249a3648b3d2a71152002674b1de6eff).
- [MyVR CI #47954186917](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/47954186917) passed the portable .NET 8 core build/tests at that exact development SHA.
- [Quest 2 Android Host #47954186896](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/47954186896) passed at that exact development SHA: Android restore/build, signed ARM64 APK publication, OpenXR loader package verification, and artifact upload.
- APK artifact: `myvr-quest2-android-arm64-apk`, 5,612,002 bytes; SHA-256 `a3836a713a0fc334b5225f375b0a258fb17c8b04c1c10555fb60d6a2b4c97d40`; expires 2026-12-15.
- [MyVR Pages Preview #47953078552](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/47953078552) passed static artifact validation at the prior revision containing the same site source. The Pages artifact has not been deployed.
- The Sith Policy branch inventory remains a separate governance gate; a warning-only development run is not a compliant result.

## Explicit non-claims

This browser preview does not connect to a headset, run FSM_COS or FSM_Execution, resolve canonical Experience artifacts, submit OpenXR frames, render through the OpenXR-owned Vulkan device, or prove physical Quest compatibility. The source-integrated Android host is still a diagnostic loader/session bootstrap; it is not yet the actual Moniker Experience.

## Upstream gates

- [Experiences #74](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/74): immutable published Experience identity.
- [FSM_Execution #23](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution/issues/23): typed RuntimeAssembly execution contract.
- [MyVR #42](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/issues/42): Experience 0 and Quest 2 execution pipeline.
- [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21): shared visitor journey and destination coordination.

## Validation and publication

`.github/workflows/pages-preview.yml` validates the static artifact and uploads it for review. It intentionally does not deploy GitHub Pages. StoryBuilder retains canonical destination ID/route authority; no destination ID or route is invented here.
