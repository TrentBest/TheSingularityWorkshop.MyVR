# Experience Manifestation

An Experience is independent of its client. The same immutable Experience identity may be executed through MyVR on a VR device, with optional delegated desktop computation supplied by a separate AnyApp process. AnyApp is not installed or run inside MyVR.

```
Experience 0: The Workshop Moniker (default Experience)
                  |
        BundleId + Version + ContentHash
                  |
       creator-declared requirements
                  |
           MyVR execution pipeline
                  |
        +---------+----------+
        |                    |
   VR device            optional bridge
   local execution          |
   frame-critical      desktop AnyApp host
   presentation        delegated CPU/GPU work
```

## Identity

MyVR must never invent a second identity for an Experience. The canonical artifact identity is BundleId + Version + ContentHash. An immersive session has a separate session identity.

## Creator-owned requirements

The Experience creator defines what the Experience requires.

Requirements may include:

- **Required** capabilities needed for entry or a defined feature.
- **Preferred** capabilities or execution locations.
- **Optional** capabilities that improve the Experience when available.
- **Delegable** work that another manifestation may perform.
- **Frame-critical** work that must remain local to the manifestation responsible for immediate presentation or interaction.

A VR device can therefore be insufficient for a particular Experience without being insufficient for MyVR as a client.

## MyVR execution and AnyApp delegation

MyVR is the execution pipeline on the VR device. It resolves and starts the default Experience, owns the immersive session, schedules frame-critical work, presents the Experience, and routes device input. It is not merely a remote display and does not require AnyApp to launch.

AnyApp is a separate desktop application/process. When available, a MyVR-to-AnyApp bridge can discover the desktop host, negotiate capabilities, establish an authenticated local session, and delegate explicitly declared non-frame-critical work such as CPU/GPU computation, persistence, or artifact services. The desktop can host computation locally; it does not run the MyVR application or replace the VR execution loop.

The first boot target is **Experience 0: The Workshop Moniker**, the Workshop's default Experience. It is a real Experience with its own identity and authored presentation—not a temporary logo test or disposable smoke scene. Opening MyVR should resolve and enter this default Experience. The Renderer-owned moniker asset is a visual source, not a substitute for the Experience's canonical identity, behavior, and content contract.

The execution arrangement is capability-driven. MyVR alone must be sufficient for the default Experience's baseline immersive presentation. A desktop AnyApp host is optional unless a particular Experience declares a required delegated capability.

## Session

A MyVR session should distinguish Disconnected, Discovering, Connecting, Connected, Synchronizing, Ready, Immersive, and Suspended.

## Shared state

MyVR owns device-local pose/input state. AnyApp owns services explicitly delegated to it. WebApp owns browser-local state and APIs within its authority. Experience/runtime ownership is defined by contract.

Conflicts are resolved by protocol semantics, not by whichever client sends last.

## Simultaneous participation

MyVR remains the VR-device execution and presentation pipeline. A separate desktop AnyApp process may participate in the same Experience session by supplying explicitly delegated services. Browser/WebApp participation is another independent manifestation and is not required for MyVR startup.

The clients remain independent even while coordinated. Frame-critical rendering, pose response, and immediate interaction remain on the VR device; delegated desktop work must tolerate network/local-bridge latency and disconnection.

## Co-entanglement

**Co-entangled** is architectural shorthand for coordinated manifestations of the same Experience. It does not imply literal quantum entanglement.
