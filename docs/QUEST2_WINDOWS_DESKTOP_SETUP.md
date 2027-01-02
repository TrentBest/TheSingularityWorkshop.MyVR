# Windows desktop setup for Quest 2 (native OpenXR, no Unity)

This guide prepares a Windows development workstation to install, launch, and inspect the native MyVR Quest 2 Android application. Unity, Unity Hub, the Unity Editor, and Unity-specific packages are not dependencies of this path.

## What is already proven remotely

The MyVR repository has a .NET 10 Android target (\`net10.0-android\`, SDK pin \`10.0.100\` with latest-feature roll-forward), Android ARM64 runtime, a signed APK workflow, and an OpenXR/Vulkan host. CI has built and packaged the APK. That proves the repository build path, not that a particular Windows PC has the USB driver, ADB, JDK, Android SDK, or .NET Android workload configured.

## 1. Windows device driver

Install the official [Meta/Oculus ADB Driver](https://developers.meta.com/vr/downloads/package/oculus-adb-drivers/). Extract the download, right-click \`android_winusb.inf\`, and choose **Install**.

Meta's [device setup instructions](https://developers.meta.com/vr/documentation/native/android/mobile-device-setup/?device=QUEST) also require:
- A USB-C **data** cable (not charge-only).
- Developer Mode enabled for the paired Quest.
- On the headset, open Quick Settings → Settings → Developer and enable MTP notification.
- When prompted, accept **USB debugging** and choose **Always allow from this computer**.

The headset may need to be awake and unlocked to show the authorization prompt.

## 2. ADB / Android Platform-Tools

Install the latest [Android SDK Platform-Tools for Windows](https://developer.android.com/tools/releases/platform-tools). If Android Studio or Meta Quest Developer Hub is already installed, it may already provide ADB; do not install a second copy unnecessarily. Prefer one known ADB executable and avoid competing ADB servers.

Open a fresh PowerShell window and run:

\`\`\`powershell
Get-Command adb -ErrorAction SilentlyContinue
adb version
adb devices -l
\`\`\`

Expected device state is \`device\`. Interpret common states:
- \`unauthorized\`: put on the headset and accept the USB debugging prompt.
- Empty list: check cable/data mode, USB port, driver, and that the headset is awake.
- \`offline\`: reconnect USB, then run \`adb kill-server; adb start-server; adb devices -l\`.

Do not use \`fastboot\` or unlock the bootloader. Neither is needed for APK sideloading.

## 3. Native Android build toolchain

The project currently pins .NET SDK 10.0.100 (latest feature band roll-forward), targets \`net10.0-android\`, and builds \`android-arm64\`. The GitHub Android workflow uses Java 17 and installs the .NET Android workload.

Recommended Windows setup:
- Install the .NET 10 SDK.
- Install a JDK 17 distribution and ensure \`java.exe\` is on PATH.
- Install Android SDK command-line/build tools (Android Studio is optional; it is a convenient SDK manager).
- Install the .NET Android workload:

\`\`\`powershell
dotnet workload install android
\`\`\`

The Android SDK must include the Android platform/build tools needed by the project. The CI manifest currently verifies Android API 34 as target and API 29 as minimum. Use SDK Manager to install Android SDK Platform 34 and a compatible Android SDK Build-Tools package if they are not already present. Set \`ANDROID_SDK_ROOT\` (or \`ANDROID_HOME\`) to the SDK root if the installer has not done so.

Verify:

\`\`\`powershell
dotnet --list-sdks
dotnet --version
dotnet workload list
java -version
$env:ANDROID_SDK_ROOT
$env:ANDROID_HOME
\`\`\`

Run \`dotnet --version\` from \`src/MyVR.Quest2.Android\` so the repository's \`global.json\` SDK selection is applied.

## 4. Read-only workstation check

Run the repository helper from PowerShell:

\`\`\`powershell
Set-ExecutionPolicy -Scope Process Bypass
.\scripts\Check-Quest2Desktop.ps1
\`\`\`

It reports installed tool versions, SDK environment paths, and ADB device state. It does not install software, change environment variables, alter device settings, or modify the headset.

## 5. Install and launch the diagnostic APK

Once ADB reports the headset as \`device\`, download the signed \`myvr-quest2-android-arm64-apk\` artifact from the latest successful **Quest 2 Android Host** GitHub Actions run, then:

\`\`\`powershell
adb install -r .\MyVR-Quest2-ARM64-Signed.apk
adb logcat -c
# In this terminal, start the log stream before launching:
adb logcat -v time
# In a second PowerShell window, launch the app:
adb shell monkey -p org.thesingularityworkshop.myvr.quest2 1
\`\`\`

Keep the first terminal streaming logcat while you launch from the second terminal. Stop logcat with Ctrl+C. To capture only likely relevant lines after launch:

\`\`\`powershell
adb logcat -d -v time | Select-String -Pattern 'MyVR|OpenXR|Vulkan|AndroidRuntime|FATAL|XR_ERROR'
\`\`\`

To remove this diagnostic app later:

\`\`\`powershell
adb uninstall org.thesingularityworkshop.myvr.quest2
\`\`\`

The current APK is a diagnostic OpenXR/Vulkan stereo smoke build. It is not yet the ConstructorBots Worksite Experience. A successful install/launch is not by itself proof of rendering: the acceptance check is a visible triangle in both eyes that stays anchored in the room as the user's head turns. Physical Quest pixels have not yet been confirmed.

## 6. Unity cleanup boundary

Do not uninstall Unity as part of this setup. It is simply not needed for this native Android/OpenXR route. Leave any existing Unity installation untouched until the native path is independently proven; no Unity project, editor, package, or Unity build step is required by this repository workflow.

## References

- [Meta Quest device setup](https://developers.meta.com/vr/documentation/native/android/mobile-device-setup/?device=QUEST)
- [Meta ADB driver download](https://developers.meta.com/vr/downloads/package/oculus-adb-drivers/)
- [Android SDK Platform-Tools](https://developer.android.com/tools/releases/platform-tools)
- [.NET for Android installation](https://learn.microsoft.com/dotnet/android/getting-started/installation/net-android)
- [Quest Android host workflow](../.github/workflows/quest2-android.yml)
