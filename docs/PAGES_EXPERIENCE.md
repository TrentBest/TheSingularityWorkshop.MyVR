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
- The evidence console labels the browser experience as a preview, not live headset telemetry. It now includes the host-side spatial observation boundary as a source-backed core contract, explicitly separated from live Quest tracking.
- Responsive layout supports narrow screens; all core content remains readable without animation.

## Five-beat sequence

1. **Threshold:** Experiences retain identity across manifestations.
2. **Identity:** Experience 0 — Workshop Moniker — is the intended first arrival; canonical identity must come from Experiences.
3. **Composition:** FSM_COS composes and returns RuntimeAssembly.
4. **Presentation:** FSM_Execution owns shared execution; MyVR owns the OpenXR frame/device boundary.
5. **Invitation:** Moniker threshold leads to the distinct Workshop Experience destination.

## Source and validation evidence

- The previously verified stereo-selection source [`7481a64`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/7481a64bee4c612bfcca7e246b0bbc4d809cb5dc) passed [MyVR CI #47987343877](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/47987343877) and [Quest 2 Android Host #47987343841](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/47987343841). The later documentation baseline [`c757f8b`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/c757f8b5425c2a79a3c7ced89988face2f11ead1) passed [MyVR CI #48010987375](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48010987375), [Quest 2 Android Host #48010987428](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48010987428), and [Sith Policy #48010987360](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48010987360).
- The new portable spatial observation implementation is [`5940ee4`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/5940ee4134d3a26d0b0ffddbea6fbfa4fef28eed), its tests are [`0575352`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/057535261a333d8769696929946a5dcb09e8b656), and the floating-point tolerance correction is [`0e50bb7`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/0e50bb75c16200e6937f7a960bb2c486a30bdcff). The first core test run compiled but failed one overly strict Vector3 equality assertion (89/90 passed); the corrected assertion uses a 1e-5 metre tolerance. Corrected core/Android validation [#48202353873](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48202353873) / [#48202353781](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48202353781) were queued, as were exact-head runs [#48202393226](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48202393226) / [#48202393109](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48202393109) for the later docs checkpoint. Do not claim the spatial slice is CI-green until corrected tests complete.
- The refreshed Arrival Bay source passed [MyVR Pages Preview #48202155544](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48202155544), uploading a 6,487-byte `myvr-pages-preview` artifact (SHA-256 `b3b519cd9e802c4ffb39771f41b5f47053183ff75d31827b4a63c830311826be`, expires 2026-12-23). The Pages artifact has not been deployed.
- [Sith Policy #48202155478](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48202155478) completed successfully, but the live branch inventory remains 16 rather than the required exact pair `development` + `master`. No branch was deleted or rewritten.

## Explicit non-claims

This browser preview does not connect to a headset, run FSM_COS or FSM_Execution, resolve canonical Experience artifacts, display live OpenXR telemetry, render live Renderer/Visualize output, submit a projection layer, or prove physical Quest compatibility.

The Android source executes runtime-paced OpenXR frames and locates primary-stereo views, but it still does not enumerate native view configurations/formats, create swapchains, acquire/wait/release swapchain images, or submit projection layers. The portable spatial observation core validates timestamped poses, coordinate-frame transforms, confidence and tracking-loss state, and per-effector ordering; live Android controller/hand acquisition remains pending. The portable selection contract is not yet wired to Android runtime enumeration. Frames still submit zero layers. The activity displays diagnostic status text; it is not yet the actual Moniker Experience.

## Upstream gates

- [Experiences #74](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/74): immutable published Experience identity.
- [FSM_Execution #23](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution/issues/23): typed RuntimeAssembly execution contract.
- [MyVR #42](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/issues/42): Experience 0 and Quest 2 execution pipeline.
- [MyVR #47](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/issues/47): spatial gesture-guidance host adapter.
- [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21): shared visitor journey and destination coordination.

## Validation and publication

`.github/workflows/pages-preview.yml` validates the static artifact and uploads it for review. It intentionally does not deploy GitHub Pages. StoryBuilder retains canonical destination ID/route authority; no destination ID or route is invented here.
