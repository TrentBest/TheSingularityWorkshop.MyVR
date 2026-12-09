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

- The current `development` head is [`f085087`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/f08508745d0f1baccf7641ea898becad29173cf5). The portable primary-stereo swapchain-selection contract at [`7481a64`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/7481a64bee4c612bfcca7e246b0bbc4d809cb5dc) passed exact-head [MyVR CI #47987343877](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/47987343877) and [Quest 2 Android Host #47987343841](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/47987343841).
- The documentation-only `f085087` head also passed [MyVR CI #47987794371](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/47987794371) and [Quest 2 Android Host #47987794292](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/47987794292). These validate source build/test/package gates only, not physical Quest operation.
- The Android workflow validated .NET/Android restore and build, ARM64 APK packaging, the immersive manifest, and packaged OpenXR loader. It did not run the APK on a headset or prove projection presentation.
- [MyVR Pages Preview #5](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/47968844630) passed static artifact validation for the earlier authored site source. The refreshed artifact also passed [run #47987533841](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/47987533841), uploading a 6,212-byte `myvr-pages-preview` artifact (SHA-256 `8d698e1d8adb5ffc8c8f4bed737b26c4d90ff25c2550561b6f1b9f0206347f52`, expires 2026-12-22). The Pages artifact has not been deployed. The latest spatial-observation Arrival Bay revision also passed [Pages Preview #48202155544](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48202155544), uploading a 6,487-byte artifact (SHA-256 `b3b519cd9e802c4ffb39771f41b5f47053183ff75d31827b4a63c830311826be`, expires 2026-12-23). This remains a review artifact only; no Pages deployment occurred.
- [Sith Policy #47987343830](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/47987343830) and current-head [Sith Policy #47987794317](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/47987794317) completed successfully as workflows. The live inventory remains 16 branches; the exact-two-branches policy is not satisfied.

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
