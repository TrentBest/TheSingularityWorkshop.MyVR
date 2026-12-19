# MyVR Pages Experience

**Status:** live deployment lane configured on `development`; first deployment is pending workflow evidence  
**Owner:** MyVR (device-host truth and implementation); StoryBuilder (shared visitor journey and narrative continuity)

## Visitor premise

MyVR is the Workshop's VR-device host. The same canonical Experience can be manifested spatially without MyVR becoming the owner of Experience identity, story, composition, or shared execution.

The Arrival Bay is a browser-native orientation and evidence console, not a simulated headset. It introduces the shared Experience model, then exposes the five cooperating manifestations: AnyApp, WebApp, MyVR, ServerApp, and ConsoleApp.

## Manifest-first convergence

The target flow is:

```text
Experience manifest + requirements
              |
              v
           FSM_COS
   resolve / validate / compose
              |
              v
       RuntimeAssembly
              |
              v
       FSM_Execution
    shared runtime lifecycle
              |
              v
       Host capabilities
   +------+------+------+------+
   |      |      |      |      |
 AnyApp WebApp  MyVR Server Console
 desktop browser headset remote  CLI
```

The manifest describes the Experience, its canonical identity, required/preferred/optional capabilities, and which work is frame-critical or delegable. Domain repositories own their semantics and authoritative state. Host applications advertise and supply environment-specific capabilities; they do not fork the Experience's meaning.

- **AnyApp:** desktop-local services, persistence, artifact cache, authoring and workstation capabilities.
- **WebApp:** browser-native interaction, discovery, collaboration and distribution.
- **MyVR:** OpenXR lifecycle, stereo presentation, tracking, spatial input and immediate interaction.
- **ServerApp:** optional governed remote compute for bounded workloads.
- **ConsoleApp:** headless/operator-facing automation, diagnostics and command workflows.

This is the architecture being converged, not a claim that every host currently loads and executes one shared manifest end-to-end. MyVR must remain useful without AnyApp or ServerApp; remote work must never block the next headset frame.

## Browser arrival sequence

The page uses a silent five-beat introduction (threshold, identity, composition, presentation, invitation), followed by an explorable convergence diagram and source-linked evidence console. The external Moniker SVG is illustrative visual source material, not live Renderer/Visualize output.

## Interaction and accessibility

- Begin, Skip, Replay, Back, and Continue controls are visible and keyboard reachable.
- Left/right arrows navigate beats; Escape skips to the evidence console.
- The sequence is silent; no audio playback or media permission is requested.
- Reduced-motion preference disables automatic progression and animated transitions; the visitor uses the manual controls.
- The evidence console is a keyboard-accessible vertical systems walkthrough with source-owned engineering links.
- Responsive layout supports narrow screens; core content remains readable without animation.

## Deployment contract

`.github/workflows/pages-preview.yml` validates the browser experience on pull requests and deploys `site/` to GitHub Pages on every push to `development` (or a manual dispatch explicitly targeting `development`). It enables Pages if needed and uses a serialized `myvr-pages` deployment group. The static site validation is the publication gate; Android/application CI and the separate Sith branch-count policy continue independently.

A successful workflow run and its deployment URL are the evidence that a particular revision is published. A successful validation job alone is not deployment evidence. The first deployment after enabling this workflow is still pending.

StoryBuilder retains authority over canonical destination IDs, route/place/scene/beat identities, and visitor continuity. This page does not invent those identifiers; the current five-beat sequence remains MyVR-authored orientation until StoryBuilder supplies the canonical route contract.

## Explicit non-claims

This browser experience does not connect to a headset, run FSM_COS or FSM_Execution, resolve canonical Experience artifacts, display live OpenXR telemetry, render live Renderer/Visualize output, submit a projection layer, or prove physical Quest compatibility.

The Android source executes runtime-paced OpenXR frames and locates primary-stereo views. It creates separate left/right swapchains, enumerates their Vulkan images, and acquires/waits/releases images on renderable frames. The portable frame guard requires both eye images to be explicitly marked rendered before projection preparation. The Android host still has no renderer to satisfy that gate; frames submit zero layers. The portable spatial observation core is not live Android controller/hand acquisition. The activity remains diagnostic rather than the actual Moniker Experience.

## Upstream gates

- [Experiences #74](https://github.com/TrentBest/TheSingularityWorkshop.Experiences/issues/74): immutable published Experience identity and artifact contract.
- [FSM_Execution #23](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution/issues/23): typed RuntimeAssembly execution contract.
- [MyVR #42](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/issues/42): Experience 0 and Quest 2 execution pipeline.
- [MyVR #47](https://github.com/TrentBest/TheSingularityWorkshop.MyVR/issues/47): spatial gesture-guidance host adapter.
- [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21): shared visitor journey and destination coordination.
- [Visualize #39](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/39): borrowed OpenXR Vulkan context and runtime-owned swapchain rendering contract.


The Pages workflow validates the static browser preview and then deploys from `development` on every development push. It enables GitHub Pages if needed. Pull requests validate without publishing. Application/Quest CI and the separate Sith branch-count policy do not block browser previews; neither branch cleanup nor NuGet publication is part of this workflow.


## Shared deployment path

The validated development preview is deployed through the Workshop's pinned CiAi reusable Pages workflow. This keeps Pages setup, artifact handoff, and deployment behavior consistent with sibling repositories; the local workflow owns only MyVR-specific visitor-experience validation and artifact assembly.
