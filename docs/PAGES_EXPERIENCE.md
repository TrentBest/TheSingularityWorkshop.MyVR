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
- The evidence console is a keyboard-accessible vertical systems walkthrough: five expandable stations follow identity → composition → execution → immersive manifestation → spatial observation. It replaces generic feature cards with a source-linked inspection path. The browser experience is labelled as a preview, not live headset telemetry, and explicitly separates the portable spatial observation contract from live Quest tracking.
- Responsive layout supports narrow screens; all core content remains readable without animation.

## Five-beat sequence

1. **Threshold:** Experiences retain identity across manifestations.
2. **Identity:** Experience 0 — Workshop Moniker — is the intended first arrival; canonical identity must come from Experiences.
3. **Composition:** FSM_COS composes and returns RuntimeAssembly.
4. **Presentation:** FSM_Execution owns shared execution; MyVR owns the OpenXR frame/device boundary.
5. **Invitation:** Moniker threshold leads to the distinct Workshop Experience destination.

## Source and validation evidence

Current development source is [`24fb724`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/24fb724adc55341d980c91a2e51c3a18e392b20b). Its exact-head workflows all succeeded:

- [MyVR CI #48237288607](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48237288607).
- [Quest 2 Android Host #48237288679](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48237288679).
- [Sith Policy #48237288611](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48237288611).

The live branch inventory is 16, above the required `development` + `master` pair. No branch was deleted or rewritten; cleanup remains owner-controlled. The whitespace-normalized spatial-observation lookup regression is included in this exact-head validation.

The last completed Pages review artifact is [Pages Preview #48202155544](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48202155544), which validated and uploaded the 6,487-byte Arrival Bay artifact (SHA-256 `b3b519cd9e802c4ffb39771f41b5f47053183ff75d31827b4a63c830311826be`). That artifact predates the five-station walkthrough. The current checkpoint [15441aa](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/15441aa7aefe8712027da647c1421a523ffd0d47) has Pages Preview [#48452703919](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48452703919) queued, with MyVR CI [#48452703980](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48452703980), Quest 2 Android Host [#48452703913](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48452703913), and Sith Policy [#48452703928](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48452703928) also queued/pending. These have not yet completed. The workflow only validates/uploads an artifact; it does not deploy GitHub Pages.

## Explicit non-claims

This browser preview does not connect to a headset, run FSM_COS or FSM_Execution, resolve canonical Experience artifacts, display live OpenXR telemetry, render live Renderer/Visualize output, submit a projection layer, or prove physical Quest compatibility.

The Android source executes runtime-paced OpenXR frames and locates primary-stereo views. The current source candidate also enumerates native view configurations and Vulkan formats, applies the portable selection contract, creates separate left/right swapchains, enumerates their Vulkan images, and acquires/waits/releases one image per eye on renderable frames. Exact-head build verification is pending. The portable frame guard now refuses projection preparation until both eye images are explicitly marked rendered after waiting and before release. The Android host does not yet have a renderer to satisfy that gate. Projection-layer submission and scene rendering remain unimplemented; frames still submit zero layers. The portable spatial observation core validates timestamped poses, coordinate-frame transforms, confidence and tracking-loss state, and per-effector ordering; live Android controller/hand acquisition remains pending. The activity displays diagnostic status text; it is not yet the actual Moniker Experience.

## Upstream gates

- [Experiences #74](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/74): immutable published Experience identity.
- [FSM_Execution #23](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution/issues/23): typed RuntimeAssembly execution contract.
- [MyVR #42](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/issues/42): Experience 0 and Quest 2 execution pipeline.
- [MyVR #47](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/issues/47): spatial gesture-guidance host adapter.
- [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21): shared visitor journey and destination coordination.

## Validation and publication

`.github/workflows/pages-preview.yml` validates the static artifact and uploads it for review. It intentionally does not deploy GitHub Pages. StoryBuilder retains canonical destination ID/route authority; no destination ID or route is invented here.
