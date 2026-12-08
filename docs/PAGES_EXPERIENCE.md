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

- Last exact-head validated frame/view revision: [`5eba534`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/5eba53478e0a847a6b03d2ba445d483818b05f2f).
- Current `development` implementation also includes a host-independent primary-stereo swapchain-selection contract (runtime view-limit validation, supported-format preference, common per-eye dimensions/sample count) at [`7481a64`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/7481a64bee4c612bfcca7e246b0bbc4d809cb5dc). Exact-head MyVR CI and Quest 2 Android Host checks are queued; the prior successful runs below do not validate this newer revision.
- [MyVR CI #255](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/47968913840) and [Quest 2 Android Host #203](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/47968914026) passed at that exact development SHA.
- The Android workflow validated .NET/Android restore and build, ARM64 APK packaging, the immersive manifest, and packaged OpenXR loader. It did not run the APK on a headset or prove projection presentation.
- [MyVR Pages Preview #5](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/47968844630) passed static artifact validation for the earlier authored site source. The refreshed artifact also passed [run #47987533841](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/47987533841), uploading a 6,212-byte `myvr-pages-preview` artifact (SHA-256 `8d698e1d8adb5ffc8c8f4bed737b26c4d90ff25c2550561b6f1b9f0206347f52`, expires 2026-12-22). The Pages artifact has not been deployed.
- [Sith Policy #135](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/47968913835) completed successfully; branch inventory compliance remains a separate governance gate.

## Explicit non-claims

This browser preview does not connect to a headset, run FSM_COS or FSM_Execution, resolve canonical Experience artifacts, display live OpenXR telemetry, render live Renderer/Visualize output, submit a projection layer, or prove physical Quest compatibility.

The Android source executes runtime-paced OpenXR frames and locates primary-stereo views, but it still does not enumerate/create native swapchains or submit projection layers. The new portable selection contract is not yet wired to Android runtime enumeration. Frames still submit zero layers. The activity displays diagnostic status text; it is not yet the actual Moniker Experience.

## Upstream gates

- [Experiences #74](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/74): immutable published Experience identity.
- [FSM_Execution #23](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution/issues/23): typed RuntimeAssembly execution contract.
- [MyVR #42](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/issues/42): Experience 0 and Quest 2 execution pipeline.
- [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21): shared visitor journey and destination coordination.

## Validation and publication

`.github/workflows/pages-preview.yml` validates the static artifact and uploads it for review. It intentionally does not deploy GitHub Pages. StoryBuilder retains canonical destination ID/route authority; no destination ID or route is invented here.
