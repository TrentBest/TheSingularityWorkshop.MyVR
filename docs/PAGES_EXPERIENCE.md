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

Last verified exact-head source/build checkpoint before the subsequent documentation-only alignment is [`7974cf7`](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/commit/7974cf7962c813b76bdab6c9af4bee5f166b4068). All three repository workflows ran against that commit:

- [MyVR CI #50462920758](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/50462920758) — passed.
- [Quest 2 Android Host #50462920731](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/50462920731) — passed, including ARM64 APK packaging, immersive manifest validation, and packaged OpenXR loader verification.
- [Sith Policy #50462920744](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/50462920744) executed its evaluator successfully, but 16 branches remain NON-COMPLIANT with the required `development` + `master` pair. No branch was deleted or rewritten.

The source correction fixes diagnostic wording only; the Quest renderer/projection-layer gate described below remains open.

The latest Pages review artifact is [Pages Preview #48469477094](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/actions/runs/48469477094), built from site revision `038a297`; the artifact was inspected. It is an artifact-only preview, not a Pages deployment.

## Explicit non-claims

This browser preview does not connect to a headset, run FSM_COS or FSM_Execution, resolve canonical Experience artifacts, display live OpenXR telemetry, render live Renderer/Visualize output, submit a projection layer, or prove physical Quest compatibility.

The Android source executes runtime-paced OpenXR frames and locates primary-stereo views. The current source also enumerates native view configurations and Vulkan formats, applies the portable selection contract, creates separate left/right swapchains, enumerates their Vulkan images, and acquires/waits/releases one image per eye on renderable frames. Exact-head Android build and APK packaging passed at `9e49ee1`. The portable frame guard now refuses projection preparation until both eye images are explicitly marked rendered after waiting and before release. The Android host does not yet have a renderer to satisfy that gate. Projection-layer submission and scene rendering remain unimplemented; frames still submit zero layers. The portable spatial observation core validates timestamped poses, coordinate-frame transforms, confidence and tracking-loss state, and per-effector ordering; live Android controller/hand acquisition remains pending. The activity displays diagnostic status text; it is not yet the actual Moniker Experience.

## Upstream gates

- [Experiences #74](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/74): immutable published Experience identity.
- [FSM_Execution #23](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution/issues/23): typed RuntimeAssembly execution contract.
- [MyVR #42](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/issues/42): Experience 0 and Quest 2 execution pipeline.
- [MyVR #47](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/issues/47): spatial gesture-guidance host adapter.
- [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21): shared visitor journey and destination coordination.

## Validation and publication

`.github/workflows/pages-preview.yml` validates the static artifact and uploads it for review. It intentionally does not deploy GitHub Pages. StoryBuilder retains canonical destination ID/route authority; no destination ID or route is invented here.
