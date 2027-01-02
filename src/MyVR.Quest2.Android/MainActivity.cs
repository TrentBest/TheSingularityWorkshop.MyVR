using System.Runtime.InteropServices;
using System.Buffers.Binary;
using System.Numerics;
using System.Collections.Concurrent;
using System.Text;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.OS;
using Android.Util;
using Android.Widget;
using Java.Interop;
using Silk.NET.Core;
using Silk.NET.Core.Contexts;
using Silk.NET.OpenXR;
using XrSpace = Silk.NET.OpenXR.Space;
using Silk.NET.OpenXR.Extensions.KHR;
using XrResult = Silk.NET.OpenXR.Result;
using XrApplicationInfo = Silk.NET.OpenXR.ApplicationInfo;
using VkApi = Silk.NET.Vulkan.Vk;
using VkApplicationInfo = Silk.NET.Vulkan.ApplicationInfo;
using VkDevice = Silk.NET.Vulkan.Device;
using VkDeviceCreateInfo = Silk.NET.Vulkan.DeviceCreateInfo;
using VkDeviceQueueCreateInfo = Silk.NET.Vulkan.DeviceQueueCreateInfo;
using VkInstance = Silk.NET.Vulkan.Instance;
using VkInstanceCreateInfo = Silk.NET.Vulkan.InstanceCreateInfo;
using VkPhysicalDevice = Silk.NET.Vulkan.PhysicalDevice;
using VkPhysicalDeviceProperties = Silk.NET.Vulkan.PhysicalDeviceProperties;
using VkPhysicalDeviceFeatures = Silk.NET.Vulkan.PhysicalDeviceFeatures;
using VkQueue = Silk.NET.Vulkan.Queue;
using VkQueueFamilyProperties = Silk.NET.Vulkan.QueueFamilyProperties;
using VkQueueFlags = Silk.NET.Vulkan.QueueFlags;
using VkResult = Silk.NET.Vulkan.Result;
using VkFormat = Silk.NET.Vulkan.Format;
using TheSingularityWorkshop.MyVR;
using TheSingularityWorkshop.Visualize;
using TheSingularityWorkshop.Visualize.GPU;
using TheSingularityWorkshop.Visualize.GPU.Vulkan;
using VkImage = Silk.NET.Vulkan.Image;
using VkExtent2D = Silk.NET.Vulkan.Extent2D;
using VkImageAspectFlags = Silk.NET.Vulkan.ImageAspectFlags;
using VkImageUsageFlags = Silk.NET.Vulkan.ImageUsageFlags;
using VkImageLayout = Silk.NET.Vulkan.ImageLayout;

namespace MyVR.Quest2.Android;

[Activity(
    Label = "MyVR Quest 2 Host",
    MainLauncher = false,
    Exported = true,
    LaunchMode = LaunchMode.SingleTask,
    ScreenOrientation = ScreenOrientation.Landscape,
    Theme = "@android:style/Theme.Black.NoTitleBar.Fullscreen",
    ExcludeFromRecents = true,
    ResizeableActivity = false,
    Immersive = true,
    ConfigurationChanges =
        ConfigChanges.Density |
        ConfigChanges.Keyboard |
        ConfigChanges.KeyboardHidden |
        ConfigChanges.Navigation |
        ConfigChanges.Orientation |
        ConfigChanges.ScreenLayout |
        ConfigChanges.ScreenSize |
        ConfigChanges.UiMode)]
[IntentFilter(
    new[] { Intent.ActionMain },
    Categories = new[]
    {
        Intent.CategoryLauncher,
        "com.oculus.intent.category.VR",
        "org.khronos.openxr.intent.category.IMMERSIVE_HMD"
    })]
[MetaData("com.oculus.vr.focusaware", Value = "true")]
public sealed class MainActivity : Activity
{
    private const string LogTag = "MyVR.Quest2";
    private const string AndroidCreateInstanceExtension = "XR_KHR_android_create_instance";
    private const string VulkanEnable2Extension = "XR_KHR_vulkan_enable2";
    private const string HandTrackingExtension = "XR_EXT_hand_tracking";
    private TextView? _status;
    private XR? _openXr;
    private KhrLoaderInit? _loaderInit;
    private KhrVulkanEnable2? _vulkanEnable2;
    private VkApi? _vulkan;
    private nint _vulkanLibrary;
    private VkInstance _vulkanInstance;
    private VkPhysicalDevice _vulkanPhysicalDevice;
    private string? _vulkanDeviceName;
    private uint? _vulkanVendorId;
    private uint? _vulkanDeviceId;
    private uint? _vulkanDeviceType;
    private uint? _vulkanApiVersion;
    private uint? _vulkanDriverVersion;
    private VkDevice _vulkanDevice;
    private VkQueue _graphicsQueue;
    private VulkanGpuDevice? _visualizeGpu;
    private readonly object _vulkanQueueSynchronization = new();
    private byte[] _visualizeVertexShader = Array.Empty<byte>();
    private byte[] _visualizeFragmentShader = Array.Empty<byte>();
    private VisualizerWorkloadBytes? _questSmokeWorkload;
    private Session _session;
    private XrSpace _appSpace;
    private Swapchain _leftEyeSwapchain;
    private Swapchain _rightEyeSwapchain;
    private bool _hasLeftEyeSwapchain;
    private bool _hasRightEyeSwapchain;
    private bool _swapchainImageLifecycleObserved;
    private bool _projectionLayerObserved;
    private SwapchainImageVulkan2KHR[] _leftEyeSwapchainImages = Array.Empty<SwapchainImageVulkan2KHR>();
    private SwapchainImageVulkan2KHR[] _rightEyeSwapchainImages = Array.Empty<SwapchainImageVulkan2KHR>();
    private object? _leftSwapchainGeneration;
    private object? _rightSwapchainGeneration;
    private OpenXrImageLease[] _leftImageLeases = [];
    private OpenXrImageLease[] _rightImageLeases = [];
    private VulkanBorrowedImageView?[] _leftVisualizeImageViews = [];
    private VulkanBorrowedImageView?[] _rightVisualizeImageViews = [];
    private VulkanBorrowedDepthAttachment?[] _leftVisualizeDepthAttachments = [];
    private VulkanBorrowedDepthAttachment?[] _rightVisualizeDepthAttachments = [];
    private ImmersiveSwapchainSelection _swapchainSelection;
    private uint _queueFamilyIndex;
    private bool _hasAppSpace;
    private bool _stereoViewsLocated;
    private bool _hasVulkanInstance;
    private bool _hasVulkanDevice;
    private bool _supportsHandTracking;
    private string[] _advertisedOpenXrExtensions = Array.Empty<string>();
    private string[] _enabledOpenXrExtensions = Array.Empty<string>();
    private ulong _leftHandTracker;
    private ulong _rightHandTracker;
    private bool _hasLeftHandTracker;
    private bool _hasRightHandTracker;
    private bool _handJointsObserved;
    private readonly SpatialObservationSequence _handObservationSequence = new();
    private CreateHandTrackerDelegate? _createHandTracker;
    private DestroyHandTrackerDelegate? _destroyHandTracker;
    private LocateHandJointsDelegate? _locateHandJoints;
    private bool _hasSession;
    private nint _openXrLibrary;
    private nint _javaVm;
    private Instance _instance;
    private ulong _systemId;
    private ulong _vulkanMinApiVersion;
    private ulong _vulkanMaxApiVersion;
    private bool _hasInstance;
    private HandlerThread? _eventThread;
    private Handler? _eventHandler;
    private Java.Lang.Runnable? _eventPump;
    private readonly ConcurrentQueue<HostLifecycleSignal> _lifecycleSignals = new();
    private bool _isSessionRunning;
    private volatile bool _isResumed;
    private SessionState? _sessionState;
    private volatile bool _stopEventPump;
    private bool _nativeResourcesReleased;
    private bool _framePacingStarted;
    private volatile bool _isDestroyed;
    private DeviceSessionLifecycleBridge? _sessionLifecycle;
    private HostCapabilityMap? _hostCapabilityMap;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        _status = new TextView(this)
        {
            TextSize = 18,
            Text = "MyVR Quest 2 host bootstrap\nInitializing the OpenXR loader…"
        };
        _status.SetPadding(32, 32, 32, 32);
        SetContentView(_status);

        try
        {
            InitializeOpenXrLoader();
            CreateOpenXrInstanceAndFindHeadset();
            CreateVulkanDeviceAndOpenXrSession();
            InitializeVisualizeVulkanAdapter();
            CreateOpenXrReferenceSpace();
            CreatePrimaryStereoSwapchains();
            _sessionLifecycle = new DeviceSessionLifecycleBridge(new DeviceRuntimeSession());
            _sessionLifecycle.RuntimeConnected();
            StartOpenXrEventPump();
            RefreshHostCapabilityMap();
            SetStatus(
                $"OpenXR session created for HMD system 0x{_systemId:x}.\n" +
                $"Vulkan API range: 0x{_vulkanMinApiVersion:x}–0x{_vulkanMaxApiVersion:x}.\n" +
                $"Graphics queue family: {_queueFamilyIndex}.\n\n" +
                "OpenXR event processing and device-session lifecycle tracking are active.\n" +
                "The runtime frame loop starts after READY and Android resume; stereo views are located on renderable frames.\n" +
                $"Primary-stereo swapchains and { _leftEyeSwapchainImages.Length + _rightEyeSwapchainImages.Length } runtime-owned Vulkan images are enumerated.\n" +
                "Visualize now borrows this runtime-selected Vulkan device and renders a stereo smoke scene into acquired eye images before projection submission. " +
                $"Runtime hand-tracking extension: {(_supportsHandTracking ? "advertised and enabled; left/right trackers created and 26 joints sampled at predicted display time" : "not advertised")}. " +
                "Physical Quest pixel confirmation, visible hand rendering, shared semantic interaction, canonical Experience resolution, " +
                "and Workshop Moniker presentation remain pending.\n\n" +
                FormatHostCapabilityMap());
            Log.Info(
                LogTag,
                $"OpenXR session created. Vulkan graphics queue family: {_queueFamilyIndex}.");
        }
        catch (Exception exception)
        {
            SetStatus(
                "Android host launched, but OpenXR initialization failed.\n\n" +
                exception);
            Log.Error(LogTag, $"OpenXR initialization failed: {exception}");
            _sessionLifecycle?.RuntimeLost();
            ReleaseOpenXr();
        }
    }

    protected override void OnResume()
    {
        base.OnResume();
        _isResumed = true;
        _lifecycleSignals.Enqueue(HostLifecycleSignal.Resumed);
        Log.Info(LogTag, "Android activity resumed.");
    }

    protected override void OnPause()
    {
        // The runtime is responsible for transitioning the OpenXR session to
        // STOPPING. End the session only when that event is received.
        _isResumed = false;
        _lifecycleSignals.Enqueue(HostLifecycleSignal.Paused);
        Log.Info(LogTag, "Android activity paused; awaiting the runtime STOPPING event.");
        base.OnPause();
    }

    protected override void OnDestroy()
    {
        _isDestroyed = true;
        _isResumed = false;
        var eventThreadStopped = StopOpenXrEventPump();
        if (eventThreadStopped && !_nativeResourcesReleased)
        {
            ReleaseOpenXr();
        }
        Log.Info(LogTag, "Android activity destroyed.");
        base.OnDestroy();
    }

    private unsafe void InitializeOpenXrLoader()
    {
        // Use the exact AAR library name. Silk.NET's default Android search name
        // includes a .so.1 suffix, while the Khronos AAR packages libopenxr_loader.so.
        _openXrLibrary = NativeLibrary.Load("libopenxr_loader.so");
        _openXr = new XR(new LamdaNativeContext(
            procedure => NativeLibrary.GetExport(_openXrLibrary, procedure)));

        JniEnvironment.References.GetJavaVM(out var javaVm);
        _javaVm = javaVm;
        var androidInfo = new LoaderInitInfoAndroidKHR(
            applicationVM: (void*)_javaVm,
            applicationContext: (void*)Handle);

        // xrInitializeLoaderKHR must be resolved with a null instance and called
        // before extension enumeration or any other OpenXR operation.
        _loaderInit = new KhrLoaderInit(new LamdaNativeContext(procedure =>
        {
            PfnVoidFunction function = default;
            var result = _openXr.GetInstanceProcAddr(default, procedure, ref function);
            return result == XrResult.Success ? (nint)function : 0;
        }));

        var initializeResult = _loaderInit.InitializeLoader(
            (LoaderInitInfoBaseHeaderKHR*)&androidInfo);

        if (initializeResult != XrResult.Success)
        {
            throw new InvalidOperationException(
                $"xrInitializeLoaderKHR returned {initializeResult}.");
        }
    }

    private unsafe void CreateOpenXrInstanceAndFindHeadset()
    {
        if (_openXr is null || _javaVm == 0)
        {
            throw new InvalidOperationException("The OpenXR loader has not been initialized.");
        }

        uint extensionCount = 0;
        var result = _openXr.EnumerateInstanceExtensionProperties(
            (byte*)null, 0, ref extensionCount, null);
        EnsureSuccess(result, "xrEnumerateInstanceExtensionProperties(count)");

        var extensions = new ExtensionProperties[extensionCount];
        for (var index = 0; index < extensions.Length; index++)
        {
            extensions[index] = new ExtensionProperties();
        }

        fixed (ExtensionProperties* extensionPointer = extensions)
        {
            result = _openXr.EnumerateInstanceExtensionProperties(
                (byte*)null, extensionCount, ref extensionCount, extensionPointer);
        }
        EnsureSuccess(result, "xrEnumerateInstanceExtensionProperties(values)");

        var hasAndroidCreateInstance = false;
        var hasVulkanEnable2 = false;
        _supportsHandTracking = false;
        var advertisedExtensions = new List<string>(extensions.Length);
        for (var index = 0; index < extensions.Length; index++)
        {
            fixed (byte* extensionName = extensions[index].ExtensionName)
            {
                var name = Marshal.PtrToStringAnsi((nint)extensionName);
                if (!string.IsNullOrWhiteSpace(name))
                {
                    advertisedExtensions.Add(name);
                }
                hasAndroidCreateInstance |= name == AndroidCreateInstanceExtension;
                hasVulkanEnable2 |= name == VulkanEnable2Extension;
                _supportsHandTracking |= name == HandTrackingExtension;
            }
        }
        _advertisedOpenXrExtensions = advertisedExtensions
            .Distinct(StringComparer.Ordinal)
            .OrderBy(name => name, StringComparer.Ordinal)
            .ToArray();

        if (!hasAndroidCreateInstance)
        {
            throw new NotSupportedException(
                $"The active OpenXR runtime does not advertise {AndroidCreateInstanceExtension}.");
        }

        if (!hasVulkanEnable2)
        {
            throw new NotSupportedException(
                $"The active OpenXR runtime does not advertise {VulkanEnable2Extension}.");
        }

        var applicationInfo = new XrApplicationInfo(
            applicationVersion: 1,
            engineVersion: 1,
            apiVersion: 1UL << 48);

        byte* applicationName = applicationInfo.ApplicationName;
        Encoding.UTF8.GetBytes("MyVR Quest 2 Host")
            .CopyTo(new Span<byte>(applicationName, 128));

        byte* engineName = applicationInfo.EngineName;
        Encoding.UTF8.GetBytes("The Singularity Workshop")
            .CopyTo(new Span<byte>(engineName, 128));

        var androidCreateInfo = new InstanceCreateInfoAndroidKHR(
            applicationVM: (void*)_javaVm,
            applicationActivity: (void*)Handle);

        var androidExtensionBytes = Encoding.UTF8.GetBytes(AndroidCreateInstanceExtension + "\0");
        var vulkanExtensionBytes = Encoding.UTF8.GetBytes(VulkanEnable2Extension + "\0");
        var handTrackingExtensionBytes = Encoding.UTF8.GetBytes(HandTrackingExtension + "\0");
        fixed (byte* androidExtensionName = androidExtensionBytes)
        fixed (byte* vulkanExtensionName = vulkanExtensionBytes)
        fixed (byte* handTrackingExtensionName = handTrackingExtensionBytes)
        {
            var enabledExtensionCount = _supportsHandTracking ? 3u : 2u;
            byte** enabledExtensions = stackalloc byte*[(int)enabledExtensionCount];
            enabledExtensions[0] = androidExtensionName;
            enabledExtensions[1] = vulkanExtensionName;
            if (_supportsHandTracking)
            {
                enabledExtensions[2] = handTrackingExtensionName;
            }

            var createInfo = new InstanceCreateInfo(
                next: &androidCreateInfo,
                applicationInfo: applicationInfo,
                enabledExtensionCount: enabledExtensionCount,
                enabledExtensionNames: enabledExtensions);

            result = _openXr.CreateInstance(&createInfo, ref _instance);
        }
        EnsureSuccess(result, "xrCreateInstance");
        _hasInstance = true;
        _enabledOpenXrExtensions = _supportsHandTracking
            ? new[] { AndroidCreateInstanceExtension, VulkanEnable2Extension, HandTrackingExtension }
            : new[] { AndroidCreateInstanceExtension, VulkanEnable2Extension };

        var systemGetInfo = new SystemGetInfo(formFactor: FormFactor.HeadMountedDisplay);
        result = _openXr.GetSystem(_instance, ref systemGetInfo, ref _systemId);
        EnsureSuccess(result, "xrGetSystem(HMD)");

        _vulkanEnable2 = new KhrVulkanEnable2(new LamdaNativeContext(procedure =>
        {
            PfnVoidFunction function = default;
            var procResult = _openXr.GetInstanceProcAddr(_instance, procedure, ref function);
            return procResult == XrResult.Success ? (nint)function : 0;
        }));

        var graphicsRequirements = new GraphicsRequirementsVulkanKHR();
        result = _vulkanEnable2.GetVulkanGraphicsRequirements2(
            _instance,
            _systemId,
            ref graphicsRequirements);
        EnsureSuccess(result, "xrGetVulkanGraphicsRequirements2KHR");

        _vulkanMinApiVersion = graphicsRequirements.MinApiVersionSupported;
        _vulkanMaxApiVersion = graphicsRequirements.MaxApiVersionSupported;
    }

    private unsafe void CreateVulkanDeviceAndOpenXrSession()
    {
        if (_openXr is null || _vulkanEnable2 is null || !_hasInstance)
        {
            throw new InvalidOperationException("The OpenXR instance and Vulkan extension are not ready.");
        }

        _vulkanLibrary = NativeLibrary.Load("libvulkan.so");
        _vulkan = new VkApi(new LamdaNativeContext(
            procedure => NativeLibrary.GetExport(_vulkanLibrary, procedure)));

        var getInstanceProcAddr = _vulkan.GetInstanceProcAddr(default, "vkGetInstanceProcAddr");
        if ((nint)getInstanceProcAddr == 0)
        {
            throw new InvalidOperationException("vkGetInstanceProcAddr could not be resolved.");
        }

        var appNameBytes = Encoding.UTF8.GetBytes("MyVR Quest 2 Host\0");
        var engineNameBytes = Encoding.UTF8.GetBytes("The Singularity Workshop\0");
        fixed (byte* appName = appNameBytes)
        fixed (byte* engineName = engineNameBytes)
        {
            var applicationInfo = new VkApplicationInfo(
                pApplicationName: appName,
                applicationVersion: 1,
                pEngineName: engineName,
                engineVersion: 1,
                apiVersion: ToVulkanApiVersion(_vulkanMinApiVersion));
            var instanceCreateInfo = new VkInstanceCreateInfo(
                pApplicationInfo: &applicationInfo);

            var xrInstanceCreateInfo = new VulkanInstanceCreateInfoKHR(
                systemId: _systemId,
                pfnGetInstanceProcAddr: getInstanceProcAddr,
                vulkanCreateInfo: &instanceCreateInfo);

            var vkInstanceHandle = default(Silk.NET.Core.Native.VkHandle);
            uint vulkanResult = 0;
            var xrResult = _vulkanEnable2.CreateVulkanInstance(
                _instance,
                ref xrInstanceCreateInfo,
                ref vkInstanceHandle,
                ref vulkanResult);
            EnsureSuccess(xrResult, "xrCreateVulkanInstanceKHR");
            EnsureVulkanSuccess(vulkanResult, "vkCreateInstance");
            _vulkanInstance = new VkInstance(vkInstanceHandle.Handle);
            _hasVulkanInstance = true;

            var graphicsDeviceInfo = new VulkanGraphicsDeviceGetInfoKHR(
                systemId: _systemId,
                vulkanInstance: vkInstanceHandle);
            var physicalDeviceHandle = default(Silk.NET.Core.Native.VkHandle);
            xrResult = _vulkanEnable2.GetVulkanGraphicsDevice2(
                _instance,
                ref graphicsDeviceInfo,
                ref physicalDeviceHandle);
            EnsureSuccess(xrResult, "xrGetVulkanGraphicsDevice2KHR");
            _vulkanPhysicalDevice = new VkPhysicalDevice(physicalDeviceHandle.Handle);

            // Query the exact physical device selected by the active OpenXR runtime.
            // Preserve raw Vulkan version values; driver-version packing is vendor-specific.
            _vulkan.GetPhysicalDeviceProperties(_vulkanPhysicalDevice, out VkPhysicalDeviceProperties physicalDeviceProperties);
            _vulkanVendorId = physicalDeviceProperties.VendorID;
            _vulkanDeviceId = physicalDeviceProperties.DeviceID;
            _vulkanDeviceType = (uint)physicalDeviceProperties.DeviceType;
            _vulkanApiVersion = physicalDeviceProperties.ApiVersion;
            _vulkanDriverVersion = physicalDeviceProperties.DriverVersion;
            byte* deviceName = physicalDeviceProperties.DeviceName;
            _vulkanDeviceName = Marshal.PtrToStringAnsi((nint)deviceName)?.TrimEnd((char)0);

            uint queueFamilyCount = 0;
            _vulkan.GetPhysicalDeviceQueueFamilyProperties(
                _vulkanPhysicalDevice,
                &queueFamilyCount,
                null);
            if (queueFamilyCount == 0)
            {
                throw new NotSupportedException("The runtime-selected Vulkan device exposes no queue families.");
            }

            var queueFamilies = new VkQueueFamilyProperties[(int)queueFamilyCount];
            fixed (VkQueueFamilyProperties* queueFamilyPointer = queueFamilies)
            {
                _vulkan.GetPhysicalDeviceQueueFamilyProperties(
                    _vulkanPhysicalDevice,
                    &queueFamilyCount,
                    queueFamilyPointer);
            }

            var foundGraphicsQueue = false;
            for (uint index = 0; index < queueFamilyCount; index++)
            {
                var queueFamily = queueFamilies[index];
                if (queueFamily.QueueCount > 0 && (queueFamily.QueueFlags & VkQueueFlags.GraphicsBit) != 0)
                {
                    _queueFamilyIndex = index;
                    foundGraphicsQueue = true;
                    break;
                }
            }

            if (!foundGraphicsQueue)
            {
                throw new NotSupportedException("The runtime-selected Vulkan device exposes no graphics queue.");
            }

            var queuePriority = 1.0f;
            var queueCreateInfo = new VkDeviceQueueCreateInfo(
                queueFamilyIndex: _queueFamilyIndex,
                queueCount: 1,
                pQueuePriorities: &queuePriority);
            var enabledFeatures = new VkPhysicalDeviceFeatures();
            var deviceCreateInfo = new VkDeviceCreateInfo(
                queueCreateInfoCount: 1,
                pQueueCreateInfos: &queueCreateInfo,
                pEnabledFeatures: &enabledFeatures);
            var xrDeviceCreateInfo = new VulkanDeviceCreateInfoKHR(
                systemId: _systemId,
                pfnGetInstanceProcAddr: getInstanceProcAddr,
                vulkanPhysicalDevice: physicalDeviceHandle,
                vulkanCreateInfo: &deviceCreateInfo);

            var vkDeviceHandle = default(Silk.NET.Core.Native.VkHandle);
            vulkanResult = 0;
            xrResult = _vulkanEnable2.CreateVulkanDevice(
                _instance,
                ref xrDeviceCreateInfo,
                ref vkDeviceHandle,
                ref vulkanResult);
            EnsureSuccess(xrResult, "xrCreateVulkanDeviceKHR");
            EnsureVulkanSuccess(vulkanResult, "vkCreateDevice");
            _vulkanDevice = new VkDevice(vkDeviceHandle.Handle);
            _hasVulkanDevice = true;

            _vulkan.GetDeviceQueue(_vulkanDevice, _queueFamilyIndex, 0, out _graphicsQueue);

            var graphicsBinding = new GraphicsBindingVulkan2KHR(
                instance: vkInstanceHandle,
                physicalDevice: physicalDeviceHandle,
                device: vkDeviceHandle,
                queueFamilyIndex: _queueFamilyIndex,
                queueIndex: 0);
            var sessionCreateInfo = new SessionCreateInfo(
                next: &graphicsBinding,
                systemId: _systemId);
            xrResult = _openXr.CreateSession(_instance, &sessionCreateInfo, ref _session);
            EnsureSuccess(xrResult, "xrCreateSession(Vulkan)");
            _hasSession = true;
            CreateOpenXrHandTrackers();
        }
    }

    private void InitializeVisualizeVulkanAdapter()
    {
        if (_vulkan is null || !_hasVulkanInstance || !_hasVulkanDevice)
        {
            throw new InvalidOperationException("The OpenXR-negotiated Vulkan device is unavailable for Visualize.");
        }

        var context = new VulkanBorrowedDeviceContext(
            _vulkan,
            _vulkanInstance,
            _vulkanPhysicalDevice,
            _vulkanDevice,
            _graphicsQueue,
            _queueFamilyIndex,
            _vulkanQueueSynchronization,
            QueueIndex: 0);
        _visualizeGpu = VulkanGpuDevice.CreateBorrowedAsync(context).GetAwaiter().GetResult();
        _visualizeVertexShader = ReadAndroidAsset("triangle.vert.spv");
        _visualizeFragmentShader = ReadAndroidAsset("triangle.frag.spv");

        Log.Info(
            LogTag,
            $"Visualize borrowed the OpenXR Vulkan device '{_vulkanDeviceName}' on queue family {_queueFamilyIndex}; host retains Vulkan device and queue ownership.");
    }

    private byte[] ReadAndroidAsset(string assetName)
    {
        var assetManager = Assets ?? throw new InvalidOperationException("Android assets are unavailable before activity creation.");
        using var stream = assetManager.Open(assetName);
        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        return memory.ToArray();
    }

    private static VisualizerView CreateVisualizerView(ImmersiveView eye)
    {
        var inverseOrientation = Quaternion.Conjugate(eye.Orientation);
        var view = Matrix4x4.CreateTranslation(-eye.Position) *
                   Matrix4x4.CreateFromQuaternion(inverseOrientation);

        const float nearPlane = 0.05f;
        const float farPlane = 100f;
        var fieldOfView = eye.FieldOfView;
        var projection = Matrix4x4.CreatePerspectiveOffCenter(
            MathF.Tan(fieldOfView.AngleLeft) * nearPlane,
            MathF.Tan(fieldOfView.AngleRight) * nearPlane,
            MathF.Tan(fieldOfView.AngleDown) * nearPlane,
            MathF.Tan(fieldOfView.AngleUp) * nearPlane,
            nearPlane,
            farPlane);
        // OpenXR/Vulkan swapchain images use a top-left origin and positive Y down.
        projection.M22 = -projection.M22;

        return new VisualizerView(eye.Position, view, projection);
    }

    private static VisualizerWorkloadBytes CreateQuestSmokeWorkload(ImmersiveView leftEye, ImmersiveView rightEye)
    {
        var vertices = new byte[3 * VisualizerWorkloadEncoder.VertexStrideBytes];
        WriteSingle(vertices, 0, -0.42f);
        WriteSingle(vertices, 4, -0.34f);
        WriteSingle(vertices, 8, 0f);
        WriteSingle(vertices, 12, 0.42f);
        WriteSingle(vertices, 16, -0.34f);
        WriteSingle(vertices, 20, 0f);
        WriteSingle(vertices, 24, 0f);
        WriteSingle(vertices, 28, 0.42f);
        WriteSingle(vertices, 32, 0f);

        var indices = new byte[3 * sizeof(uint)];
        BinaryPrimitives.WriteUInt32LittleEndian(indices.AsSpan(0, 4), 0);
        BinaryPrimitives.WriteUInt32LittleEndian(indices.AsSpan(4, 4), 1);
        BinaryPrimitives.WriteUInt32LittleEndian(indices.AsSpan(8, 4), 2);

        var instances = new byte[VisualizerWorkloadEncoder.InstanceStrideBytes];
        // Anchor one shared object in app space from the first located stereo pose.
        // Both eyes consume the same world transform, so the headset sees real stereo disparity.
        var centerPosition = (leftEye.Position + rightEye.Position) * 0.5f;
        var centerOrientation = Quaternion.Slerp(leftEye.Orientation, rightEye.Orientation, 0.5f);
        var pointInFrontOfEyes = centerPosition + Vector3.Transform(new Vector3(0f, 0f, -2f), centerOrientation);
        var world = Matrix4x4.CreateFromQuaternion(centerOrientation) *
                    Matrix4x4.CreateTranslation(pointInFrontOfEyes);
        var components = new[]
        {
            world.M11, world.M12, world.M13, world.M14,
            world.M21, world.M22, world.M23, world.M24,
            world.M31, world.M32, world.M33, world.M34,
            world.M41, world.M42, world.M43, world.M44,
            0.08f, 0.82f, 1f, 1f
        };
        for (var i = 0; i < components.Length; i++)
        {
            WriteSingle(instances, i * sizeof(float), components[i]);
        }

        return new VisualizerWorkloadBytes(vertices, indices, instances);
    }

    private static void WriteSingle(byte[] destination, int offset, float value) =>
        BinaryPrimitives.WriteInt32LittleEndian(
            destination.AsSpan(offset, sizeof(float)),
            BitConverter.SingleToInt32Bits(value));

    private void DisposeVisualizeVulkanAdapter()
    {
        var visualizeGpu = _visualizeGpu;
        _visualizeGpu = null;
        if (visualizeGpu is null)
        {
            return;
        }

        visualizeGpu.DisposeAsync().GetAwaiter().GetResult();
        Log.Info(LogTag, "Visualize Vulkan child resources and command pool were retired before host Vulkan device destruction.");
    }

    private unsafe void CreateOpenXrReferenceSpace()
    {
        if (_openXr is null || !_hasSession)
        {
            throw new InvalidOperationException("The OpenXR session must exist before creating its reference space.");
        }

        var createInfo = new ReferenceSpaceCreateInfo
        {
            Type = StructureType.ReferenceSpaceCreateInfo,
            ReferenceSpaceType = ReferenceSpaceType.Local,
            PoseInReferenceSpace = new Posef
            {
                Orientation = new Quaternionf(0f, 0f, 0f, 1f)
            }
        };

        var appSpace = default(XrSpace);
        EnsureSuccess(
            _openXr.CreateReferenceSpace(_session, &createInfo, &appSpace),
            "xrCreateReferenceSpace(LOCAL)");
        _appSpace = appSpace;
        _hasAppSpace = true;
    }

    private unsafe void CreatePrimaryStereoSwapchains()
    {
        if (_openXr is null || !_hasInstance || !_hasSession)
        {
            throw new InvalidOperationException("The OpenXR instance and session must exist before swapchain creation.");
        }

        uint viewCount = 0;
        EnsureSuccess(
            _openXr.EnumerateViewConfigurationView(
                _instance,
                _systemId,
                ViewConfigurationType.PrimaryStereo,
                0,
                &viewCount,
                null),
            "xrEnumerateViewConfigurationViews(count)");

        if (viewCount != 2)
        {
            throw new NotSupportedException(
                $"Primary stereo requires exactly two runtime views; the runtime reported {viewCount}.");
        }

        var nativeViews = new ViewConfigurationView[checked((int)viewCount)];
        for (var index = 0; index < nativeViews.Length; index++)
        {
            nativeViews[index] = new ViewConfigurationView(
                type: StructureType.ViewConfigurationView);
        }

        fixed (ViewConfigurationView* viewPointer = nativeViews)
        {
            EnsureSuccess(
                _openXr.EnumerateViewConfigurationView(
                    _instance,
                    _systemId,
                    ViewConfigurationType.PrimaryStereo,
                    viewCount,
                    &viewCount,
                    viewPointer),
                "xrEnumerateViewConfigurationViews(values)");
        }

        var portableViews = new ImmersiveViewConfiguration[2];
        for (var index = 0; index < portableViews.Length; index++)
        {
            var nativeView = nativeViews[index];
            portableViews[index] = new ImmersiveViewConfiguration(
                index,
                nativeView.RecommendedImageRectWidth,
                nativeView.MaxImageRectWidth,
                nativeView.RecommendedImageRectHeight,
                nativeView.MaxImageRectHeight,
                nativeView.RecommendedSwapchainSampleCount,
                nativeView.MaxSwapchainSampleCount);
        }

        uint formatCount = 0;
        EnsureSuccess(
            _openXr.EnumerateSwapchainFormats(_session, 0, &formatCount, null),
            "xrEnumerateSwapchainFormats(count)");

        if (formatCount == 0)
        {
            throw new NotSupportedException("The OpenXR runtime reported no Vulkan swapchain formats.");
        }

        var supportedFormats = new long[checked((int)formatCount)];
        fixed (long* formatPointer = supportedFormats)
        {
            EnsureSuccess(
                _openXr.EnumerateSwapchainFormats(
                    _session,
                    formatCount,
                    &formatCount,
                    formatPointer),
                "xrEnumerateSwapchainFormats(values)");
        }

        // Prefer an sRGB color-attachment format when the runtime exposes it.
        // Otherwise preserve the runtime's own highest-preference format order.
        _swapchainSelection = ImmersiveSwapchainSelection.SelectPrimaryStereo(
            portableViews,
            supportedFormats,
            new[] { (long)VkFormat.R8G8B8A8Srgb });

        CreateEyeSwapchain(0, _swapchainSelection);
        CreateEyeSwapchain(1, _swapchainSelection);

        Log.Info(
            LogTag,
            $"Created primary-stereo swapchains at {_swapchainSelection.Width}x{_swapchainSelection.Height}, " +
            $"format {_swapchainSelection.FormatId}, sample count {_swapchainSelection.SampleCount}; " +
            $"left images: {_leftEyeSwapchainImages.Length}, right images: {_rightEyeSwapchainImages.Length}.");
    }

    private unsafe void CreateEyeSwapchain(int eyeIndex, ImmersiveSwapchainSelection selection)
    {
        if (_openXr is null || !_hasSession)
        {
            throw new InvalidOperationException("The OpenXR session is unavailable.");
        }

        if (eyeIndex is not (0 or 1))
        {
            throw new ArgumentOutOfRangeException(nameof(eyeIndex));
        }

        var createInfo = new SwapchainCreateInfo(
            usageFlags: SwapchainUsageFlags.ColorAttachmentBit,
            format: selection.FormatId,
            sampleCount: selection.SampleCount,
            width: selection.Width,
            height: selection.Height,
            faceCount: 1,
            arraySize: 1,
            mipCount: 1);
        var swapchain = default(Swapchain);
        EnsureSuccess(
            _openXr.CreateSwapchain(_session, &createInfo, ref swapchain),
            $"xrCreateSwapchain(eye {eyeIndex})");

        // Record ownership immediately so ordered teardown can retire a swapchain
        // even if subsequent image enumeration fails.
        if (eyeIndex == 0)
        {
            _leftEyeSwapchain = swapchain;
            _hasLeftEyeSwapchain = true;
        }
        else
        {
            _rightEyeSwapchain = swapchain;
            _hasRightEyeSwapchain = true;
        }

        uint imageCount = 0;
        EnsureSuccess(
            _openXr.EnumerateSwapchainImages(swapchain, 0, &imageCount, null),
            $"xrEnumerateSwapchainImages(eye {eyeIndex}, count)");

        if (imageCount == 0)
        {
            throw new NotSupportedException($"The runtime created eye {eyeIndex}'s swapchain without any images.");
        }

        var images = new SwapchainImageVulkan2KHR[checked((int)imageCount)];
        for (var index = 0; index < images.Length; index++)
        {
            images[index] = new SwapchainImageVulkan2KHR(
                type: StructureType.SwapchainImageVulkanKhr);
        }

        fixed (SwapchainImageVulkan2KHR* imagePointer = images)
        {
            EnsureSuccess(
                _openXr.EnumerateSwapchainImages(
                    swapchain,
                    imageCount,
                    &imageCount,
                    (SwapchainImageBaseHeader*)imagePointer),
                $"xrEnumerateSwapchainImages(eye {eyeIndex}, values)");
        }

        if (imageCount != images.Length)
        {
            throw new InvalidOperationException(
                $"The runtime changed eye {eyeIndex}'s swapchain image count during enumeration.");
        }

        var generation = new object();
        var leases = Enumerable.Range(0, images.Length)
            .Select(index => new OpenXrImageLease(generation, checked((uint)index)))
            .ToArray();
        if (eyeIndex == 0)
        {
            _leftEyeSwapchainImages = images;
            _leftSwapchainGeneration = generation;
            _leftImageLeases = leases;
            _leftVisualizeImageViews = new VulkanBorrowedImageView?[images.Length];
            _leftVisualizeDepthAttachments = new VulkanBorrowedDepthAttachment?[images.Length];
        }
        else
        {
            _rightEyeSwapchainImages = images;
            _rightSwapchainGeneration = generation;
            _rightImageLeases = leases;
            _rightVisualizeImageViews = new VulkanBorrowedImageView?[images.Length];
            _rightVisualizeDepthAttachments = new VulkanBorrowedDepthAttachment?[images.Length];
        }
    }

    private unsafe void CreateOpenXrHandTrackers()
    {
        if (!_supportsHandTracking || !_hasSession || _openXr is null || !_hasInstance)
        {
            return;
        }

        PfnVoidFunction createFunction = default;
        EnsureSuccess(
            _openXr.GetInstanceProcAddr(_instance, "xrCreateHandTrackerEXT", ref createFunction),
            "xrGetInstanceProcAddr(xrCreateHandTrackerEXT)");
        PfnVoidFunction destroyFunction = default;
        EnsureSuccess(
            _openXr.GetInstanceProcAddr(_instance, "xrDestroyHandTrackerEXT", ref destroyFunction),
            "xrGetInstanceProcAddr(xrDestroyHandTrackerEXT)");
        PfnVoidFunction locateFunction = default;
        EnsureSuccess(
            _openXr.GetInstanceProcAddr(_instance, "xrLocateHandJointsEXT", ref locateFunction),
            "xrGetInstanceProcAddr(xrLocateHandJointsEXT)");

        if ((nint)createFunction == 0 || (nint)destroyFunction == 0 || (nint)locateFunction == 0)
        {
            throw new NotSupportedException(
                "XR_EXT_hand_tracking was advertised, but one or more required hand-tracking entry points are unavailable.");
        }

        _createHandTracker = Marshal.GetDelegateForFunctionPointer<CreateHandTrackerDelegate>((nint)createFunction);
        _destroyHandTracker = Marshal.GetDelegateForFunctionPointer<DestroyHandTrackerDelegate>((nint)destroyFunction);
        _locateHandJoints = Marshal.GetDelegateForFunctionPointer<LocateHandJointsDelegate>((nint)locateFunction);

        var leftInfo = new HandTrackerCreateInfoExt
        {
            Type = HandTrackerCreateInfoType,
            Hand = HandLeft,
            HandJointSet = 0
        };
        EnsureSuccess(
            _createHandTracker(_session.Handle, &leftInfo, out _leftHandTracker),
            "xrCreateHandTrackerEXT(left)");
        _hasLeftHandTracker = true;

        var rightInfo = new HandTrackerCreateInfoExt
        {
            Type = HandTrackerCreateInfoType,
            Hand = HandRight,
            HandJointSet = 0
        };
        EnsureSuccess(
            _createHandTracker(_session.Handle, &rightInfo, out _rightHandTracker),
            "xrCreateHandTrackerEXT(right)");
        _hasRightHandTracker = true;

        Log.Info(LogTag, "XR_EXT_hand_tracking trackers created for both hands.");
    }

    private unsafe bool SampleHandJoints(long predictedDisplayTime)
    {
        if (_locateHandJoints is null || !_hasLeftHandTracker || !_hasRightHandTracker || !_hasAppSpace)
        {
            return false;
        }

        var activeHands = 0;
        var validJointCount = 0;
        var sessionLossPending = false;

        SampleHand(_leftHandTracker, 0, predictedDisplayTime, ref activeHands, ref validJointCount, ref sessionLossPending);
        if (!sessionLossPending)
        {
            SampleHand(_rightHandTracker, 1, predictedDisplayTime, ref activeHands, ref validJointCount, ref sessionLossPending);
        }

        if (activeHands > 0 && !_handJointsObserved)
        {
            _handJointsObserved = true;
            SetStatus(
                $"Native OpenXR hand tracking is active: {activeHands} hand(s), {validJointCount} valid joints sampled at predicted display time. " +
                "Visible hand rendering and semantic interaction remain pending; the stereo projection path is validated independently.");
            RefreshHostCapabilityMap();
            SetStatus(FormatHostCapabilityMap());
            Log.Info(
                LogTag,
                $"OpenXR hand joints first observed: {activeHands} active hand(s), {validJointCount} valid joints.");
        }

        return sessionLossPending;
    }

    private unsafe void SampleHand(
        ulong tracker,
        int handIndex,
        long predictedDisplayTime,
        ref int activeHands,
        ref int validJointCount,
        ref bool sessionLossPending)
    {
        const int jointCount = 26;
        const ulong positionValid = 1UL << 0;
        const ulong orientationValid = 1UL << 1;

        var joints = stackalloc HandJointLocationExt[jointCount];
        var locations = new HandJointLocationsExt
        {
            Type = HandJointLocationsType,
            IsActive = 0,
            JointCount = jointCount,
            JointLocations = joints
        };
        var locateInfo = new HandJointsLocateInfoExt
        {
            Type = HandJointsLocateInfoType,
            DisplayTime = predictedDisplayTime,
            BaseSpace = _appSpace.Handle
        };

        var side = handIndex == 0 ? TrackedHandSide.Left : TrackedHandSide.Right;
        var result = _locateHandJoints!(tracker, &locateInfo, &locations);
        if (result == XrResult.SessionLossPending)
        {
            PublishHandTrackingLoss(side, predictedDisplayTime);
            sessionLossPending = true;
            return;
        }

        if (result == XrResult.ErrorSessionNotRunning)
        {
            PublishHandTrackingLoss(side, predictedDisplayTime);
            return;
        }

        EnsureSuccess(result, $"xrLocateHandJointsEXT(hand {handIndex})");
        if (locations.IsActive == 0)
        {
            PublishHandTrackingLoss(side, predictedDisplayTime);
            return;
        }

        activeHands++;
        const ulong positionTracked = 1UL << 2;
        const ulong orientationTracked = 1UL << 3;
        for (var index = 0; index < jointCount; index++)
        {
            var flags = joints[index].LocationFlags;
            var hasValidPose = (flags & positionValid) != 0 &&
                               (flags & orientationValid) != 0;
            var position = hasValidPose
                ? new System.Numerics.Vector3(
                    joints[index].Pose.Position.X,
                    joints[index].Pose.Position.Y,
                    joints[index].Pose.Position.Z)
                : System.Numerics.Vector3.Zero;
            var orientation = hasValidPose
                ? new System.Numerics.Quaternion(
                    joints[index].Pose.Orientation.X,
                    joints[index].Pose.Orientation.Y,
                    joints[index].Pose.Orientation.Z,
                    joints[index].Pose.Orientation.W)
                : System.Numerics.Quaternion.Identity;

            var finitePose = float.IsFinite(position.X) &&
                             float.IsFinite(position.Y) &&
                             float.IsFinite(position.Z) &&
                             float.IsFinite(orientation.X) &&
                             float.IsFinite(orientation.Y) &&
                             float.IsFinite(orientation.Z) &&
                             float.IsFinite(orientation.W) &&
                             orientation.LengthSquared() > 1e-8f;
            var trackingState = !hasValidPose || !finitePose
                ? SpatialTrackingState.Lost
                : (flags & positionTracked) != 0 && (flags & orientationTracked) != 0
                    ? SpatialTrackingState.Tracked
                    : SpatialTrackingState.NotTracked;

            if (trackingState == SpatialTrackingState.Lost)
            {
                position = System.Numerics.Vector3.Zero;
                orientation = System.Numerics.Quaternion.Identity;
            }

            var confidence = trackingState switch
            {
                // XR_EXT_hand_tracking exposes tracked flags, not a numeric
                // confidence value; do not invent one for valid-but-untracked poses.
                SpatialTrackingState.Tracked => 1f,
                _ => 0f
            };
            var pose = new SpatialPoseObservation(
                "openxr.ext-hand-tracking",
                HandJointObservation.GetEffectorId(side, (TrackedHandJoint)index),
                "openxr.local",
                predictedDisplayTime,
                position,
                orientation,
                confidence,
                trackingState);
            var observation = new HandJointObservation(side, (TrackedHandJoint)index, pose);
            _handObservationSequence.TryAccept(observation.Pose);

            if (trackingState != SpatialTrackingState.Lost)
            {
                validJointCount++;
            }
        }
    }

    private void PublishHandTrackingLoss(TrackedHandSide side, long predictedDisplayTime)
    {
        for (var index = 0; index < 26; index++)
        {
            var joint = (TrackedHandJoint)index;
            var pose = new SpatialPoseObservation(
                "openxr.ext-hand-tracking",
                HandJointObservation.GetEffectorId(side, joint),
                "openxr.local",
                predictedDisplayTime,
                System.Numerics.Vector3.Zero,
                System.Numerics.Quaternion.Identity,
                0f,
                SpatialTrackingState.Lost);
            _handObservationSequence.TryAccept(new HandJointObservation(side, joint, pose).Pose);
        }
    }

    private bool ReleaseOpenXrHandTrackers()
    {
        if (_destroyHandTracker is null)
        {
            return !_hasLeftHandTracker && !_hasRightHandTracker;
        }

        // Trackers are session children. Retire them before the reference space,
        // swapchains, and session so no extension handle outlives its parent.
        if (_hasRightHandTracker)
        {
            var result = _destroyHandTracker(_rightHandTracker);
            if (result != XrResult.Success)
            {
                Log.Error(LogTag, $"xrDestroyHandTrackerEXT(right) returned {result}; session resources will be retained.");
                return false;
            }

            _rightHandTracker = 0;
            _hasRightHandTracker = false;
        }

        if (_hasLeftHandTracker)
        {
            var result = _destroyHandTracker(_leftHandTracker);
            if (result != XrResult.Success)
            {
                Log.Error(LogTag, $"xrDestroyHandTrackerEXT(left) returned {result}; session resources will be retained.");
                return false;
            }

            _leftHandTracker = 0;
            _hasLeftHandTracker = false;
        }

        _createHandTracker = null;
        _destroyHandTracker = null;
        _locateHandJoints = null;
        return true;
    }

    private bool ReleaseOpenXrReferenceSpace()
    {
        if (!_hasAppSpace || _openXr is null)
        {
            return true;
        }

        var result = _openXr.DestroySpace(_appSpace);
        if (result != XrResult.Success)
        {
            Log.Error(LogTag, $"xrDestroySpace(LOCAL) returned {result}; the session will be retained.");
            return false;
        }

        _appSpace = default;
        _hasAppSpace = false;
        return true;
    }

    private bool ReleaseOpenXrSwapchains()
    {
        if (_openXr is null)
        {
            return !_hasLeftEyeSwapchain && !_hasRightEyeSwapchain;
        }

        // Retire Visualize-owned views and depth allocations before their
        // OpenXR swapchain generations are destroyed. RenderBorrowedAsync is
        // fence-complete on return, and the XR event pump is stopped on teardown.
        if (_hasRightEyeSwapchain)
        {
            RetireVisualizeSwapchainGeneration(1);
        }
        if (_hasLeftEyeSwapchain)
        {
            RetireVisualizeSwapchainGeneration(0);
        }

        // Swapchains are session children and must be destroyed before the
        // session. Retire right then left, retaining all remaining handles if
        // the runtime rejects either destruction.
        if (_hasRightEyeSwapchain)
        {
            var result = _openXr.DestroySwapchain(_rightEyeSwapchain);
            if (result != XrResult.Success)
            {
                Log.Error(LogTag, $"xrDestroySwapchain(right eye) returned {result}; session resources will be retained.");
                return false;
            }

            _rightEyeSwapchain = default;
            _hasRightEyeSwapchain = false;
            _rightEyeSwapchainImages = Array.Empty<SwapchainImageVulkan2KHR>();
        }

        if (_hasLeftEyeSwapchain)
        {
            var result = _openXr.DestroySwapchain(_leftEyeSwapchain);
            if (result != XrResult.Success)
            {
                Log.Error(LogTag, $"xrDestroySwapchain(left eye) returned {result}; session resources will be retained.");
                return false;
            }

            _leftEyeSwapchain = default;
            _hasLeftEyeSwapchain = false;
            _leftEyeSwapchainImages = Array.Empty<SwapchainImageVulkan2KHR>();
        }

        _swapchainSelection = default;
        return true;
    }

    private void StartOpenXrEventPump()
    {
        // OpenXR event polling and frame pacing must not block Android's UI thread.
        // Activity lifecycle callbacks are serialized onto this same XR looper.
        _eventThread = new HandlerThread("MyVR.OpenXR");
        _eventThread.Start();
        _eventHandler = new Handler(_eventThread.Looper!);
        _eventPump = new Java.Lang.Runnable(PollOpenXrEvents);
        _eventHandler.Post(_eventPump);
    }

    private bool StopOpenXrEventPump()
    {
        _stopEventPump = true;

        if (_eventHandler is not null && _eventPump is not null)
        {
            _eventHandler.RemoveCallbacks(_eventPump);
        }

        _eventThread?.QuitSafely();
        if (_eventThread is not null)
        {
            _eventThread.Join(5000);
            if (_eventThread.IsAlive)
            {
                Log.Error(LogTag, "OpenXR worker did not stop within five seconds; native handles will not be destroyed while it may still be in use.");
                return false;
            }
        }

        _eventPump?.Dispose();
        _eventPump = null;
        _eventHandler?.Dispose();
        _eventHandler = null;
        _eventThread?.Dispose();
        _eventThread = null;
        return true;
    }

    private void DrainLifecycleSignals()
    {
        while (_lifecycleSignals.TryDequeue(out var signal))
        {
            if (signal == HostLifecycleSignal.Resumed)
            {
                _sessionLifecycle?.HostResumed();
                // READY may have arrived before the first Activity resume.
                TryBeginSession();
            }
            else
            {
                _sessionLifecycle?.HostPaused();
            }
        }
    }

    private enum HostLifecycleSignal
    {
        Resumed,
        Paused
    }

    private unsafe void PollOpenXrEvents()
    {
        if (_isDestroyed || _stopEventPump || _openXr is null || !_hasInstance || !_hasSession)
        {
            if (_isDestroyed && !_nativeResourcesReleased)
            {
                ReleaseOpenXr();
            }

            return;
        }

        try
        {
            DrainLifecycleSignals();

            while (true)
            {
                var eventData = new EventDataBuffer();
                var result = _openXr.PollEvent(_instance, ref eventData);
                if (result == XrResult.EventUnavailable)
                {
                    break;
                }

                EnsureSuccess(result, "xrPollEvent");

                if (eventData.Type == StructureType.EventDataSessionStateChanged)
                {
                    var stateChanged = (EventDataSessionStateChanged*)&eventData;
                    HandleSessionStateChanged(stateChanged->State);
                }
                else if (eventData.Type == StructureType.EventDataInstanceLossPending)
                {
                    HandleInstanceLossPending();
                }

                if (_stopEventPump)
                {
                    if (_isDestroyed && !_nativeResourcesReleased)
                    {
                        ReleaseOpenXr();
                    }

                    return;
                }
            }
        }
        catch (Exception exception)
        {
            Log.Error(LogTag, $"OpenXR event processing failed: {exception}");
            SetStatus($"OpenXR event processing failed.\n\n{exception}");

            // A failed event poll or lifecycle operation leaves native XR
            // state uncertain. Stop this worker and let Activity teardown join
            // it before destroying any OpenXR/Vulkan handles.
            _stopEventPump = true;
            RunOnUiThread(() => Finish());
            return;
        }

        if (_isDestroyed)
        {
            if (!_nativeResourcesReleased)
            {
                ReleaseOpenXr();
            }

            return;
        }

        if (_stopEventPump)
        {
            return;
        }

        if (_isSessionRunning)
        {
            SubmitDiagnosticFrame();
        }

        if (_eventHandler is not null && _eventPump is not null)
        {
            // xrWaitFrame paces a running session; poll again immediately after
            // xrEndFrame. When not running, use a modest event-poll interval.
            if (_isSessionRunning)
            {
                _eventHandler.Post(_eventPump);
            }
            else
            {
                _eventHandler.PostDelayed(_eventPump, 16);
            }
        }
    }

    private void HandleInstanceLossPending()
    {
        // Instance loss is terminal for this OpenXR instance. Stop polling and
        // leave the Activity so OnDestroy can perform the normal ordered teardown.
        _stopEventPump = true;
        _sessionLifecycle?.RuntimeLost();
        SetStatus("The OpenXR runtime reported instance loss. Closing the Quest host.");
        Log.Warn(LogTag, "OpenXR instance loss is pending; finishing the Activity.");
        RunOnUiThread(() => Finish());
    }

    private unsafe void HandleSessionStateChanged(SessionState state)
    {
        _sessionState = state;
        Log.Info(LogTag, $"OpenXR session state changed: {state}.");

        switch (state)
        {
            case SessionState.Ready:
                _sessionLifecycle?.RuntimeReady();
                TryBeginSession();
                break;

            case SessionState.Stopping:
                if (_isSessionRunning && _openXr is not null)
                {
                    EnsureSuccess(_openXr.EndSession(_session), "xrEndSession");
                    _isSessionRunning = false;
                    SetStatus("OpenXR session stopped by the runtime.");
                }
                _sessionLifecycle?.RuntimeStopping();
                break;

            case SessionState.Focused:
                SetStatus("OpenXR session focused. Frame pacing, Visualize stereo rendering, and projection-layer submission are active; physical Quest pixel confirmation remains pending.");
                break;

            case SessionState.Visible:
                SetStatus("OpenXR session visible. Frame pacing, Visualize stereo rendering, and projection-layer submission are active; physical Quest pixel confirmation remains pending.");
                break;

            case SessionState.LossPending:
                HandleSessionLossPending();
                break;

            case SessionState.Exiting:
                RetireSession("EXITING", "The OpenXR runtime requested that this experience exit.");
                break;
        }
    }

    private unsafe void TryBeginSession()
    {
        if (_isDestroyed ||
            !_isResumed ||
            _sessionState != SessionState.Ready ||
            _isSessionRunning ||
            !_hasSession ||
            _openXr is null)
        {
            return;
        }

        var beginInfo = new SessionBeginInfo(
            primaryViewConfigurationType: ViewConfigurationType.PrimaryStereo);
        EnsureSuccess(
            _openXr.BeginSession(_session, ref beginInfo),
            "xrBeginSession");
        _isSessionRunning = true;
        _sessionLifecycle?.RuntimeRunning();
        SetStatus("OpenXR session running. Starting OpenXR frame pacing; no projection layer is submitted yet.");
        Log.Info(LogTag, "OpenXR session began while the Android Activity was resumed.");
    }

    private unsafe void SubmitDiagnosticFrame()
    {
        if (_openXr is null || !_hasSession || !_isSessionRunning)
        {
            return;
        }

        var waitInfo = new FrameWaitInfo { Type = StructureType.FrameWaitInfo };
        var frameState = new FrameState { Type = StructureType.FrameState };
        var waitResult = _openXr.WaitFrame(_session, &waitInfo, &frameState);
        if (waitResult == XrResult.ErrorSessionNotRunning)
        {
            _isSessionRunning = false;
            _sessionLifecycle?.RuntimeStopping();
            return;
        }

        var waitDiscarded = waitResult == XrResult.FrameDiscarded;
        var sessionLossPending = waitResult == XrResult.SessionLossPending;
        if (!waitDiscarded && !sessionLossPending)
        {
            EnsureSuccess(waitResult, "xrWaitFrame");
        }

        var beginInfo = new FrameBeginInfo { Type = StructureType.FrameBeginInfo };
        var beginResult = _openXr.BeginFrame(_session, &beginInfo);
        if (beginResult == XrResult.ErrorSessionNotRunning)
        {
            _isSessionRunning = false;
            _sessionLifecycle?.RuntimeStopping();
            return;
        }

        var beginDiscarded = beginResult == XrResult.FrameDiscarded;
        sessionLossPending |= beginResult == XrResult.SessionLossPending;
        if (!beginDiscarded && beginResult != XrResult.SessionLossPending)
        {
            EnsureSuccess(beginResult, "xrBeginFrame");
        }

        var shouldRender = !waitDiscarded &&
                           !beginDiscarded &&
                           !sessionLossPending &&
                           frameState.ShouldRender != 0;
        var frame = new ImmersiveFrameSubmission(
            frameState.PredictedDisplayTime,
            shouldRender);
        frame.Begin();
        var projectionLayerPrepared = false;

        try
        {
            if (shouldRender)
            {
                var viewsLocated = TryLocateStereoViews(
                    frame.PredictedDisplayTime,
                    out var leftView,
                    out var rightView,
                    out var locateSessionLossPending,
                    out var locateSessionNotRunning);
                sessionLossPending |= locateSessionLossPending;

                if (locateSessionNotRunning)
                {
                    _isSessionRunning = false;
                    _sessionLifecycle?.RuntimeStopping();
                }

                if (viewsLocated)
                {
                    frame.LocateStereoViews(leftView, rightView);
                    if (!_stereoViewsLocated)
                    {
                        _stereoViewsLocated = true;
                        SetStatus("OpenXR stereo view tracking is active. Native per-eye swapchain images are enumerated; acquire/wait/release is the active frame milestone.");
                        Log.Info(LogTag, "The runtime supplied two valid primary-stereo eye poses and asymmetric FOV values.");
                    }

                    // Keep both runtime-owned images acquired and waited together.
                    // This is the renderer insertion window: Visualize must finish
                    // both eye draws before either image is released. Until that
                    // backend exists, release both without marking them rendered.
                    if (!sessionLossPending && _supportsHandTracking)
                    {
                        sessionLossPending |= SampleHandJoints(frame.PredictedDisplayTime);
                    }

                    if (!sessionLossPending && _hasLeftEyeSwapchain && _hasRightEyeSwapchain)
                    {
                        var leftImageAcquired = false;
                        var rightImageAcquired = false;
                        uint leftImageIndex = 0;
                        uint rightImageIndex = 0;

                        try
                        {
                            leftImageIndex = AcquireWaitSwapchainImage(
                                ref frame,
                                0,
                                _leftEyeSwapchain,
                                _leftEyeSwapchainImages.Length,
                                out var leftSessionLossPending);
                            leftImageAcquired = true;
                            sessionLossPending |= leftSessionLossPending;

                            if (!sessionLossPending)
                            {
                                rightImageIndex = AcquireWaitSwapchainImage(
                                    ref frame,
                                    1,
                                    _rightEyeSwapchain,
                                    _rightEyeSwapchainImages.Length,
                                    out var rightSessionLossPending);
                                rightImageAcquired = true;
                                sessionLossPending |= rightSessionLossPending;
                            }

                            if (!sessionLossPending && leftImageAcquired && rightImageAcquired)
                            {
                                var smokeWorkload = _questSmokeWorkload ??= CreateQuestSmokeWorkload(leftView, rightView);
                                var leftTarget = GetOrCreateVisualizeTarget(0, leftImageIndex);
                                var leftCompletion = _visualizeGpu!.RenderBorrowedAsync(
                                    leftTarget.Color,
                                    leftTarget.Depth,
                                    smokeWorkload,
                                    _visualizeVertexShader,
                                    _visualizeFragmentShader,
                                    CreateVisualizerView(leftView)).GetAwaiter().GetResult();
                                if (!ReferenceEquals(leftCompletion.SwapchainGeneration, _leftSwapchainGeneration) ||
                                    leftCompletion.ImageIndex != leftImageIndex)
                                {
                                    throw new InvalidOperationException("Visualize completed a different left-eye swapchain image than the host acquired.");
                                }
                                frame.MarkSwapchainImageRendered(0);

                                var rightTarget = GetOrCreateVisualizeTarget(1, rightImageIndex);
                                var rightCompletion = _visualizeGpu.RenderBorrowedAsync(
                                    rightTarget.Color,
                                    rightTarget.Depth,
                                    smokeWorkload,
                                    _visualizeVertexShader,
                                    _visualizeFragmentShader,
                                    CreateVisualizerView(rightView)).GetAwaiter().GetResult();
                                if (!ReferenceEquals(rightCompletion.SwapchainGeneration, _rightSwapchainGeneration) ||
                                    rightCompletion.ImageIndex != rightImageIndex)
                                {
                                    throw new InvalidOperationException("Visualize completed a different right-eye swapchain image than the host acquired.");
                                }
                                frame.MarkSwapchainImageRendered(1);
                            }
                        }
                        finally
                        {
                            // Release in reverse acquisition order, and always
                            // release the left image even if right-eye release fails.
                            try
                            {
                                if (rightImageAcquired)
                                {
                                    sessionLossPending |= ReleaseSwapchainImage(ref frame, 1, _rightEyeSwapchain);
                                }
                            }
                            finally
                            {
                                if (leftImageAcquired)
                                {
                                    sessionLossPending |= ReleaseSwapchainImage(ref frame, 0, _leftEyeSwapchain);
                                }
                            }
                        }

                        if (!sessionLossPending &&
                            leftImageAcquired && rightImageAcquired &&
                            frame.GetAcquiredImageIndex(0) == leftImageIndex &&
                            frame.GetAcquiredImageIndex(1) == rightImageIndex &&
                            _visualizeGpu is not null)
                        {
                            // Projection preparation is legal only after both completed
                            // eye draws have been released from their matching swapchains.
                            frame.PrepareProjectionLayer();
                            projectionLayerPrepared = true;
                        }

                        if (!sessionLossPending && leftImageAcquired && rightImageAcquired && !_swapchainImageLifecycleObserved)
                        {
                            _swapchainImageLifecycleObserved = true;
                            SetStatus("Both native stereo swapchain images were rendered by Visualize, fence-completed, and released; the projection layer is being submitted.");
                            Log.Info(
                                LogTag,
                                $"Native stereo swapchain lifecycle succeeded: left image {leftImageIndex}, " +
                                $"right image {rightImageIndex}; both images were acquired and waited before release.");
                        }
                    }
                }

                if (projectionLayerPrepared)
                {
                    frame.Complete();
                }
                else
                {
                    // No complete stereo render was produced. Abort is valid only
                    // after every image acquired in this frame was released.
                    frame.Abort();
                }
            }
            else
            {
                frame.Complete();
            }
        }
        catch (Exception frameException)
        {
            // xrEndFrame is required after a successful xrBeginFrame even when
            // image acquisition/wait/release fails. Submit an empty frame before
            // allowing the outer host loop to retire the session.
            try
            {
                var cleanupEndResult = SubmitEmptyFrame(frame.PredictedDisplayTime);
                if (cleanupEndResult != XrResult.SessionLossPending)
                {
                    EnsureSuccess(cleanupEndResult, "xrEndFrame(after swapchain lifecycle failure)");
                }
            }
            catch (Exception endException)
            {
                Log.Error(LogTag, $"Failed to end the OpenXR frame after swapchain lifecycle failure: {endException}");
            }

            Log.Error(LogTag, $"The native stereo swapchain image lifecycle failed: {frameException}");
            throw;
        }

        var endResult = projectionLayerPrepared
            ? SubmitProjectionFrame(frame)
            : SubmitEmptyFrame(frame.PredictedDisplayTime);
        if (endResult != XrResult.SessionLossPending)
        {
            EnsureSuccess(endResult, "xrEndFrame");
        }

        if (sessionLossPending || endResult == XrResult.SessionLossPending)
        {
            HandleSessionLossPending();
            return;
        }

        if (!_framePacingStarted)
        {
            _framePacingStarted = true;
            SetStatus(
                _projectionLayerObserved
                    ? "OpenXR frame pacing active. Visualize is submitting a fence-completed stereo smoke scene; physical Quest pixels remain to be confirmed."
                    : _swapchainImageLifecycleObserved
                        ? "OpenXR frame pacing active. Both eye images are rendered and released; waiting for the first accepted stereo projection layer."
                        : "OpenXR xrWaitFrame/xrBeginFrame cadence is active; the first stereo projection frame is pending.");
            Log.Info(
                LogTag,
                _projectionLayerObserved
                    ? "OpenXR xrEndFrame accepted the Visualize-backed stereo projection layer."
                    : "OpenXR frame pacing is active; no accepted projection layer has been observed yet.");
        }
    }

    private unsafe uint AcquireWaitSwapchainImage(
        ref ImmersiveFrameSubmission frame,
        int eyeIndex,
        Swapchain swapchain,
        int imageCount,
        out bool sessionLossPending)
    {
        if (_openXr is null)
        {
            throw new InvalidOperationException("The OpenXR instance is unavailable.");
        }

        if (imageCount <= 0)
        {
            throw new InvalidOperationException($"Eye {eyeIndex} has no enumerated swapchain images.");
        }

        var acquireInfo = new SwapchainImageAcquireInfo(
            type: StructureType.SwapchainImageAcquireInfo);
        uint imageIndex = 0;
        var acquireResult = _openXr.AcquireSwapchainImage(
            swapchain,
            &acquireInfo,
            &imageIndex);
        sessionLossPending = EnsureSuccessOrSessionLossPending(
            acquireResult,
            $"xrAcquireSwapchainImage(eye {eyeIndex})");

        // Record native ownership before validating the returned index so the
        // frame guard requires cleanup even if the runtime returns a bad index.
        frame.AcquireSwapchainImage(eyeIndex, imageIndex);
        var imageIndexOutOfRange = imageIndex >= (uint)imageCount;
        var imageLease = imageIndexOutOfRange ? null : GetImageLease(eyeIndex, imageIndex);
        imageLease?.MarkAcquired();

        try
        {
            var waitInfo = new SwapchainImageWaitInfo(
                type: StructureType.SwapchainImageWaitInfo,
                timeout: long.MaxValue);
            var waitResult = _openXr.WaitSwapchainImage(
                swapchain,
                &waitInfo);
            sessionLossPending |= EnsureSuccessOrSessionLossPending(
                waitResult,
                $"xrWaitSwapchainImage(eye {eyeIndex})");
            frame.WaitSwapchainImage(eyeIndex);
            imageLease?.MarkWaited();

            if (imageIndexOutOfRange)
            {
                throw new InvalidOperationException(
                    $"The runtime returned eye {eyeIndex} image index {imageIndex}, outside the enumerated image count {imageCount}.");
            }

            return imageIndex;
        }
        catch
        {
            imageLease?.Invalidate();
            // Acquisition succeeded but waiting/validation failed. Best-effort
            // native release prevents this exceptional path from pinning an
            // image; the frame is ended empty by the outer failure handler.
            var releaseInfo = new SwapchainImageReleaseInfo(
                type: StructureType.SwapchainImageReleaseInfo);
            var releaseResult = _openXr.ReleaseSwapchainImage(
                swapchain,
                &releaseInfo);
            if (releaseResult != XrResult.Success &&
                releaseResult != XrResult.SessionLossPending)
            {
                Log.Error(LogTag, $"Best-effort xrReleaseSwapchainImage(eye {eyeIndex}) returned {releaseResult}.");
            }
            else if (releaseResult == XrResult.Success || releaseResult == XrResult.SessionLossPending)
            {
                // The portable tracker only records a release after a successful
                // wait. If wait itself failed, it intentionally remains incomplete.
                try
                {
                    frame.ReleaseSwapchainImage(eyeIndex);
                }
                catch (InvalidOperationException)
                {
                    // Preserve the original wait/validation failure.
                }
            }

            throw;
        }
    }

    private unsafe bool ReleaseSwapchainImage(
        ref ImmersiveFrameSubmission frame,
        int eyeIndex,
        Swapchain swapchain)
    {
        if (_openXr is null)
        {
            throw new InvalidOperationException("The OpenXR instance is unavailable.");
        }

        var releaseInfo = new SwapchainImageReleaseInfo(
            type: StructureType.SwapchainImageReleaseInfo);
        var releaseResult = _openXr.ReleaseSwapchainImage(
            swapchain,
            &releaseInfo);
        var sessionLossPending = EnsureSuccessOrSessionLossPending(
            releaseResult,
            $"xrReleaseSwapchainImage(eye {eyeIndex})");
        GetImageLease(eyeIndex, frame.GetAcquiredImageIndex(eyeIndex)).MarkReleased();
        frame.ReleaseSwapchainImage(eyeIndex);
        return sessionLossPending;
    }

    private OpenXrImageLease GetImageLease(int eyeIndex, uint imageIndex)
    {
        var leases = eyeIndex switch
        {
            0 => _leftImageLeases,
            1 => _rightImageLeases,
            _ => throw new ArgumentOutOfRangeException(nameof(eyeIndex))
        };
        if (imageIndex >= (uint)leases.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(imageIndex));
        }

        return leases[checked((int)imageIndex)];
    }

    private (VulkanBorrowedImageView Color, VulkanBorrowedDepthAttachment Depth) GetOrCreateVisualizeTarget(
        int eyeIndex,
        uint imageIndex)
    {
        if (_visualizeGpu is null)
        {
            throw new InvalidOperationException("The Visualize Vulkan adapter is unavailable.");
        }

        var generation = eyeIndex switch
        {
            0 => _leftSwapchainGeneration,
            1 => _rightSwapchainGeneration,
            _ => throw new ArgumentOutOfRangeException(nameof(eyeIndex))
        } ?? throw new InvalidOperationException($"Eye {eyeIndex} has no active swapchain generation.");
        var views = eyeIndex == 0 ? _leftVisualizeImageViews : _rightVisualizeImageViews;
        var depths = eyeIndex == 0 ? _leftVisualizeDepthAttachments : _rightVisualizeDepthAttachments;
        var images = eyeIndex == 0 ? _leftEyeSwapchainImages : _rightEyeSwapchainImages;
        if (imageIndex >= (uint)images.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(imageIndex));
        }

        var slot = checked((int)imageIndex);
        var colorView = views[slot];
        if (colorView is null)
        {
            var image = new VkImage { Handle = images[slot].Image };
            // XR_KHR_vulkan_enable2 guarantees the waited Vulkan swapchain image
            // is compatible with COLOR_ATTACHMENT_OPTIMAL on the binding queue.
            var target = new VulkanBorrowedImageTarget(
                image,
                (VkFormat)_swapchainSelection.FormatId,
                new VkExtent2D(_swapchainSelection.Width, _swapchainSelection.Height),
                VkImageAspectFlags.ColorBit,
                0,
                1,
                0,
                1,
                generation,
                imageIndex,
                GetImageLease(eyeIndex, imageIndex),
                _queueFamilyIndex,
                VkImageLayout.ColorAttachmentOptimal)
            {
                DeclaredUsage = VkImageUsageFlags.ColorAttachmentBit
            };
            colorView = _visualizeGpu.CreateBorrowedImageView(target);
            views[slot] = colorView;
        }

        var depthAttachment = depths[slot];
        if (depthAttachment is null)
        {
            depthAttachment = _visualizeGpu.CreateBorrowedDepthAttachment(colorView);
            depths[slot] = depthAttachment;
        }

        return (colorView, depthAttachment);
    }

    private void RetireVisualizeSwapchainGeneration(int eyeIndex)
    {
        var generation = eyeIndex switch
        {
            0 => _leftSwapchainGeneration,
            1 => _rightSwapchainGeneration,
            _ => throw new ArgumentOutOfRangeException(nameof(eyeIndex))
        };
        if (generation is null)
        {
            return;
        }

        if (_visualizeGpu is not null)
        {
            // Every RenderBorrowedAsync call waits its completion fence before returning.
            _visualizeGpu.DisposeBorrowedDepthAttachments(generation);
        }

        var views = eyeIndex == 0 ? _leftVisualizeImageViews : _rightVisualizeImageViews;
        foreach (var view in views)
        {
            view?.Dispose();
        }

        if (eyeIndex == 0)
        {
            _leftSwapchainGeneration = null;
            _leftImageLeases = [];
            _leftVisualizeImageViews = [];
            _leftVisualizeDepthAttachments = [];
        }
        else
        {
            _rightSwapchainGeneration = null;
            _rightImageLeases = [];
            _rightVisualizeImageViews = [];
            _rightVisualizeDepthAttachments = [];
        }
    }

    private unsafe XrResult SubmitEmptyFrame(long displayTime)
    {
        if (_openXr is null || !_hasSession)
        {
            throw new InvalidOperationException("The OpenXR session is unavailable.");
        }

        var endInfo = new FrameEndInfo
        {
            Type = StructureType.FrameEndInfo,
            DisplayTime = displayTime,
            EnvironmentBlendMode = EnvironmentBlendMode.Opaque,
            LayerCount = 0,
            Layers = null
        };

        return _openXr.EndFrame(_session, &endInfo);
    }

    private unsafe XrResult SubmitProjectionFrame(ImmersiveFrameSubmission frame)
    {
        if (_openXr is null || !_hasSession || !_hasAppSpace)
        {
            throw new InvalidOperationException("The OpenXR session and app space are required for projection submission.");
        }

        if (!frame.ProjectionLayerPrepared || !frame.HasStereoViews)
        {
            throw new InvalidOperationException("A complete rendered stereo frame is required before projection submission.");
        }

        var left = frame.LeftView;
        var right = frame.RightView;
        var projectionViews = stackalloc CompositionLayerProjectionView[2];
        projectionViews[0] = CreateProjectionView(left, _leftEyeSwapchain);
        projectionViews[1] = CreateProjectionView(right, _rightEyeSwapchain);

        var projectionLayer = new CompositionLayerProjection
        {
            Type = StructureType.CompositionLayerProjection,
            Space = _appSpace,
            ViewCount = 2,
            Views = projectionViews
        };
        CompositionLayerBaseHeader* layerHeader = (CompositionLayerBaseHeader*)&projectionLayer;
        var endInfo = new FrameEndInfo
        {
            Type = StructureType.FrameEndInfo,
            DisplayTime = frame.PredictedDisplayTime,
            EnvironmentBlendMode = EnvironmentBlendMode.Opaque,
            LayerCount = 1,
            Layers = &layerHeader
        };

        var result = _openXr.EndFrame(_session, &endInfo);
        if (result == XrResult.Success && !_projectionLayerObserved)
        {
            _projectionLayerObserved = true;
            SetStatus(
                "Visualize rendered both OpenXR eye images and MyVR submitted a stereo projection layer. " +
                "This is the first accepted GPU-backed stereo projection layer; confirm actual pixels on the headset before replacing the smoke triangle with the canonical Workshop/Foundry workload.");
            Log.Info(LogTag, "First Visualize-backed stereo projection layer submitted.");
        }

        return result;
    }

    private unsafe CompositionLayerProjectionView CreateProjectionView(ImmersiveView view, Swapchain swapchain)
    {
        var pose = new Posef(
            new Quaternionf(view.Orientation.X, view.Orientation.Y, view.Orientation.Z, view.Orientation.W),
            new Vector3f(view.Position.X, view.Position.Y, view.Position.Z));
        var fov = new Fovf(
            view.FieldOfView.AngleLeft,
            view.FieldOfView.AngleRight,
            view.FieldOfView.AngleUp,
            view.FieldOfView.AngleDown);
        var subImage = new SwapchainSubImage(
            swapchain,
            new Rect2Di(
                new Offset2Di(0, 0),
                new Extent2Di(
                    checked((int)_swapchainSelection.Width),
                    checked((int)_swapchainSelection.Height))),
            0);

        return new CompositionLayerProjectionView(
            pose: pose,
            fov: fov,
            subImage: subImage);
    }

    private unsafe bool TryLocateStereoViews(
        long displayTime,
        out ImmersiveView leftView,
        out ImmersiveView rightView,
        out bool sessionLossPending,
        out bool sessionNotRunning)
    {
        leftView = default;
        rightView = default;
        sessionLossPending = false;
        sessionNotRunning = false;

        if (_openXr is null || !_hasSession || !_hasAppSpace)
        {
            return false;
        }

        var locateInfo = new ViewLocateInfo
        {
            Type = StructureType.ViewLocateInfo,
            ViewConfigurationType = ViewConfigurationType.PrimaryStereo,
            DisplayTime = displayTime,
            Space = _appSpace
        };
        var viewState = new ViewState { Type = StructureType.ViewState };
        View* views = stackalloc View[2];
        views[0] = new View { Type = StructureType.View };
        views[1] = new View { Type = StructureType.View };
        uint viewCount = 0;

        var result = _openXr.LocateView(
            _session,
            &locateInfo,
            &viewState,
            2,
            &viewCount,
            views);

        if (result == XrResult.SessionLossPending)
        {
            sessionLossPending = true;
            return false;
        }

        if (result == XrResult.ErrorSessionNotRunning)
        {
            sessionNotRunning = true;
            return false;
        }

        if (result == XrResult.FrameDiscarded)
        {
            return false;
        }

        EnsureSuccess(result, "xrLocateViews");

        var requiredFlags = ViewStateFlags.OrientationValidBit | ViewStateFlags.PositionValidBit;
        if (viewCount != 2 || (viewState.ViewStateFlags & requiredFlags) != requiredFlags)
        {
            return false;
        }

        leftView = new ImmersiveView(
            0,
            new System.Numerics.Vector3(
                views[0].Pose.Position.X,
                views[0].Pose.Position.Y,
                views[0].Pose.Position.Z),
            new System.Numerics.Quaternion(
                views[0].Pose.Orientation.X,
                views[0].Pose.Orientation.Y,
                views[0].Pose.Orientation.Z,
                views[0].Pose.Orientation.W),
            new ImmersiveFieldOfView(
                views[0].Fov.AngleLeft,
                views[0].Fov.AngleRight,
                views[0].Fov.AngleUp,
                views[0].Fov.AngleDown));

        rightView = new ImmersiveView(
            1,
            new System.Numerics.Vector3(
                views[1].Pose.Position.X,
                views[1].Pose.Position.Y,
                views[1].Pose.Position.Z),
            new System.Numerics.Quaternion(
                views[1].Pose.Orientation.X,
                views[1].Pose.Orientation.Y,
                views[1].Pose.Orientation.Z,
                views[1].Pose.Orientation.W),
            new ImmersiveFieldOfView(
                views[1].Fov.AngleLeft,
                views[1].Fov.AngleRight,
                views[1].Fov.AngleUp,
                views[1].Fov.AngleDown));

        return true;
    }

    private void HandleSessionLossPending()
    {
        RetireSession("LOSS_PENDING", "The OpenXR runtime reported session loss. Session recreation is not implemented; restart the Activity to initialize a new session.");
    }

    private void RetireSession(string reason, string status)
    {
        // EXITING and LOSS_PENDING are terminal for this session. Do not issue
        // further session operations or keep polling; retire the session and
        // leave instance/Vulkan cleanup to the normal Activity teardown path.
        _stopEventPump = true;
        _sessionLifecycle?.RuntimeLost();
        SetStatus(status);

        if (!_hasSession || _openXr is null)
        {
            return;
        }

        if (!ReleaseOpenXrHandTrackers())
        {
            SetStatus($"{status} One or more hand trackers could not be destroyed; session resources are retained.");
            RunOnUiThread(() => Finish());
            return;
        }

        if (!ReleaseOpenXrReferenceSpace())
        {
            SetStatus($"{status} The reference space could not be destroyed; native session resources are retained.");
            RunOnUiThread(() => Finish());
            return;
        }

        if (!ReleaseOpenXrSwapchains())
        {
            SetStatus($"{status} One or more swapchains could not be destroyed; native session resources are retained.");
            RunOnUiThread(() => Finish());
            return;
        }

        var result = _openXr.DestroySession(_session);
        if (result != XrResult.Success)
        {
            Log.Error(LogTag, $"xrDestroySession after {reason} returned {result}; dependent resources will be retained until Activity teardown.");
            SetStatus($"{status} Session retirement returned {result}; native resources are retained until Activity teardown.");

            // The event pump has already stopped. Finish the Activity so
            // OnDestroy retries ordered cleanup instead of leaving a live
            // session with no event processing.
            RunOnUiThread(() => Finish());
            return;
        }

        _hasSession = false;
        _isSessionRunning = false;
        _session = default;
        Log.Warn(LogTag, $"OpenXR session retired after {reason}. Session recreation is not implemented.");
    }

    private const int HandLeft = 1;
    private const int HandRight = 2;
    private const int HandTrackerCreateInfoType = 1000051001;
    private const int HandJointsLocateInfoType = 1000051002;
    private const int HandJointLocationsType = 1000051003;

    [System.Runtime.InteropServices.UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private unsafe delegate XrResult CreateHandTrackerDelegate(
        ulong session,
        HandTrackerCreateInfoExt* createInfo,
        out ulong handTracker);

    [System.Runtime.InteropServices.UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate XrResult DestroyHandTrackerDelegate(ulong handTracker);

    [System.Runtime.InteropServices.UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private unsafe delegate XrResult LocateHandJointsDelegate(
        ulong handTracker,
        HandJointsLocateInfoExt* locateInfo,
        HandJointLocationsExt* locations);

    [StructLayout(LayoutKind.Sequential)]
    private unsafe struct HandTrackerCreateInfoExt
    {
        public int Type;
        public void* Next;
        public int Hand;
        public int HandJointSet;
    }

    [StructLayout(LayoutKind.Sequential)]
    private unsafe struct HandJointsLocateInfoExt
    {
        public int Type;
        public void* Next;
        public long DisplayTime;
        public ulong BaseSpace;
    }

    [StructLayout(LayoutKind.Sequential)]
    private unsafe struct HandJointLocationsExt
    {
        public int Type;
        public void* Next;
        public uint IsActive;
        public uint JointCount;
        public HandJointLocationExt* JointLocations;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct HandJointLocationExt
    {
        public ulong LocationFlags;
        public Posef Pose;
        public float Radius;
    }

    private static uint ToVulkanApiVersion(ulong xrVersion)
    {
        var major = (uint)((xrVersion >> 48) & 0x7f);
        var minor = (uint)((xrVersion >> 32) & 0x3ff);
        var patch = (uint)(xrVersion & 0xfff);
        return (major << 22) | (minor << 12) | patch;
    }

    private static void EnsureVulkanSuccess(uint result, string operation)
    {
        if (result != (uint)VkResult.Success)
        {
            throw new InvalidOperationException($"{operation} returned {(VkResult)result}.");
        }
    }

    private static bool EnsureSuccessOrSessionLossPending(XrResult result, string operation)
    {
        if (result == XrResult.SessionLossPending)
        {
            return true;
        }

        EnsureSuccess(result, operation);
        return false;
    }

    private static void EnsureSuccess(XrResult result, string operation)
    {
        if (result != XrResult.Success)
        {
            throw new InvalidOperationException($"{operation} returned {result}.");
        }
    }

    private unsafe void ReleaseOpenXr()
    {
        _sessionLifecycle?.RuntimeLost();

        if (_hasSession && _openXr is not null)
        {
            if (!ReleaseOpenXrHandTrackers() || !ReleaseOpenXrReferenceSpace() || !ReleaseOpenXrSwapchains())
            {
                return;
            }

            // xrEndSession is only valid after the runtime sends STOPPING.
            // Activity destruction can occur in any session state; OpenXR permits
            // xrDestroySession in any state, so destroy the session directly here.
            // If destruction fails, keep every dependent native resource alive
            // rather than invalidating handles that may still be in use.
            var result = _openXr.DestroySession(_session);
            if (result != XrResult.Success)
            {
                Log.Error(LogTag, $"xrDestroySession returned {result}; dependent Vulkan/OpenXR resources will be retained.");
                return;
            }

            _hasSession = false;
            _isSessionRunning = false;
            _session = default;
        }

        if (_hasVulkanDevice && _vulkan is not null)
        {
            DisposeVisualizeVulkanAdapter();
            _vulkan.DestroyDevice(_vulkanDevice, null);
            _hasVulkanDevice = false;
            _vulkanDevice = default;
            _graphicsQueue = default;
        }

        if (_hasVulkanInstance && _vulkan is not null)
        {
            _vulkan.DestroyInstance(_vulkanInstance, null);
            _hasVulkanInstance = false;
            _vulkanInstance = default;
            _vulkanPhysicalDevice = default;
        }

        _vulkanEnable2?.Dispose();
        _vulkanEnable2 = null;

        if (_hasInstance && _openXr is not null)
        {
            var result = _openXr.DestroyInstance(_instance);
            if (result != XrResult.Success)
            {
                Log.Error(LogTag, $"xrDestroyInstance returned {result}; OpenXR loader resources will be retained.");
                return;
            }

            _hasInstance = false;
            _instance = default;
            _systemId = 0;
        }

        _vulkan?.Dispose();
        _vulkan = null;

        if (_vulkanLibrary != 0)
        {
            NativeLibrary.Free(_vulkanLibrary);
            _vulkanLibrary = 0;
        }

        _loaderInit?.Dispose();
        _loaderInit = null;

        _openXr?.Dispose();
        _openXr = null;

        if (_openXrLibrary != 0)
        {
            NativeLibrary.Free(_openXrLibrary);
            _openXrLibrary = 0;
        }

        _javaVm = 0;
        _nativeResourcesReleased = true;
    }

    private void RefreshHostCapabilityMap()
    {
        var now = DateTimeOffset.UtcNow;
        var observations = new List<HostCapabilityObservation>
        {
            Observe("android.activity", _isDestroyed
                ? HostCapabilityState.Revoked
                : HostCapabilityState.Available, "android.activity.lifecycle"),
            Observe("openxr.instance", _hasInstance
                ? HostCapabilityState.Available
                : HostCapabilityState.Unavailable, "openxr.instance.create"),
            Observe("openxr.hmd-system", _systemId != 0
                ? HostCapabilityState.Available
                : HostCapabilityState.Unknown, "openxr.xrGetSystem"),
            Observe("vulkan.instance", _hasVulkanInstance
                ? HostCapabilityState.Available
                : HostCapabilityState.Unavailable, "openxr.vulkan-enable2"),
            Observe("vulkan.device", _hasVulkanDevice
                ? HostCapabilityState.Available
                : HostCapabilityState.Unavailable, "openxr.vulkan-enable2"),
            Observe("vulkan.physical-device-properties", _vulkanDeviceName is not null
                ? HostCapabilityState.Available
                : _hasVulkanDevice
                    ? HostCapabilityState.Degraded
                    : HostCapabilityState.Unknown,
                "vulkan.vkGetPhysicalDeviceProperties",
                _vulkanDeviceName is null
                    ? "Physical-device properties have not been captured."
                    : $"name={_vulkanDeviceName}; vendor=0x{_vulkanVendorId:x4}; device=0x{_vulkanDeviceId:x4}; type={_vulkanDeviceType}; api=0x{_vulkanApiVersion:x8}; driver=0x{_vulkanDriverVersion:x8}"),
            Observe("openxr.primary-stereo-swapchains",
                _hasLeftEyeSwapchain && _hasRightEyeSwapchain &&
                _leftEyeSwapchainImages.Length > 0 && _rightEyeSwapchainImages.Length > 0
                    ? HostCapabilityState.Available
                    : HostCapabilityState.Unknown,
                "openxr.swapchain-enumeration"),
            Observe("openxr.hand-tracking-extension", _supportsHandTracking
                ? HostCapabilityState.Available
                : HostCapabilityState.Unavailable, "openxr.extension-enumeration"),
            Observe("openxr.hand-trackers",
                _hasLeftHandTracker && _hasRightHandTracker
                    ? HostCapabilityState.Available
                    : _supportsHandTracking
                        ? HostCapabilityState.Degraded
                        : HostCapabilityState.Unavailable,
                "openxr.ext-hand-tracking"),
            Observe("openxr.hand-joint-sampling", _handJointsObserved
                ? HostCapabilityState.Available
                : _supportsHandTracking
                    ? HostCapabilityState.Unknown
                    : HostCapabilityState.Unavailable,
                "openxr.xrLocateHandJointsEXT"),
            Observe("openxr.extension-inventory", _hasInstance
                ? HostCapabilityState.Available
                : HostCapabilityState.Unknown,
                "openxr.xrEnumerateInstanceExtensionProperties",
                $"advertised={_advertisedOpenXrExtensions.Length}; enabled={_enabledOpenXrExtensions.Length}"),
            Observe("openxr.hand-tracking-enabled", _enabledOpenXrExtensions.Contains(HandTrackingExtension, StringComparer.Ordinal)
                ? HostCapabilityState.Available
                : _hasInstance
                    ? HostCapabilityState.Unavailable
                    : HostCapabilityState.Unknown,
                "openxr.xrCreateInstance",
                _enabledOpenXrExtensions.Contains(HandTrackingExtension, StringComparer.Ordinal)
                    ? HandTrackingExtension
                    : "Hand tracking extension was not enabled")
        };

        _hostCapabilityMap = new HostCapabilityMap("openxr.android", observations);

        HostCapabilityObservation Observe(string id, HostCapabilityState state, string source, string? detail = null) =>
            new(id, state, source, now, detail);
    }

    private string FormatHostCapabilityMap()
    {
        RefreshHostCapabilityMap();
        if (_hostCapabilityMap is null)
        {
            return "HOST CAPABILITY MAP\\nNot available.";
        }

        var lines = _hostCapabilityMap.Observations.Select(observation =>
            $"{observation.State,-16} {observation.CapabilityId} [{observation.SourceId}]" +
            (string.IsNullOrWhiteSpace(observation.Detail) ? string.Empty : $" — {observation.Detail}"));
        var graphicsSummary = _vulkanDeviceName is null
            ? "Vulkan physical-device identity: not established."
            : $"Vulkan device: {_vulkanDeviceName}; vendor 0x{_vulkanVendorId:x4}; device 0x{_vulkanDeviceId:x4}; API 0x{_vulkanApiVersion:x8}; driver raw 0x{_vulkanDriverVersion:x8}.";
        var extensionSummary = _enabledOpenXrExtensions.Length == 0
            ? "Enabled OpenXR extensions: not established."
            : $"Enabled OpenXR extensions: {string.Join(", ", _enabledOpenXrExtensions)}";
        return "HOST CAPABILITY MAP — observed, not granted authority\\n" +
               extensionSummary + "\\n" +
               graphicsSummary + "\\n" +
               string.Join("\\n", lines) +
               "\\n\\nNo host action is authorized by capability discovery.";
    }

    private void SetStatus(string message)
    {
        if (_isDestroyed || _status is null)
        {
            return;
        }

        if (Looper.MyLooper() == Looper.MainLooper)
        {
            _status.Text = message;
            return;
        }

        RunOnUiThread(() =>
        {
            if (!_isDestroyed && _status is not null)
            {
                _status.Text = message;
            }
        });
    }

    private sealed class OpenXrImageLease : IVulkanBorrowedImageLease
    {
        private const int Invalid = 0;
        private const int Acquired = 1;
        private const int Waited = 2;
        private const int Released = 3;
        private int _state;

        public OpenXrImageLease(object generation, uint imageIndex)
        {
            SwapchainGeneration = generation ?? throw new ArgumentNullException(nameof(generation));
            ImageIndex = imageIndex;
        }

        private object SwapchainGeneration { get; }
        private uint ImageIndex { get; }

        public bool IsUsableFor(object swapchainGeneration, uint imageIndex) =>
            ReferenceEquals(SwapchainGeneration, swapchainGeneration) &&
            ImageIndex == imageIndex &&
            Volatile.Read(ref _state) == Waited;

        public void MarkAcquired()
        {
            while (true)
            {
                var current = Volatile.Read(ref _state);
                if (current is Acquired or Waited)
                {
                    throw new InvalidOperationException("The OpenXR image lease is already active.");
                }

                if (Interlocked.CompareExchange(ref _state, Acquired, current) == current)
                {
                    return;
                }
            }
        }

        public void MarkWaited()
        {
            if (Interlocked.CompareExchange(ref _state, Waited, Acquired) != Acquired)
            {
                throw new InvalidOperationException("The OpenXR image must be acquired before it can be marked waited.");
            }
        }

        public void MarkReleased()
        {
            if (Interlocked.CompareExchange(ref _state, Released, Waited) != Waited)
            {
                throw new InvalidOperationException("Only a waited OpenXR image lease can be marked released.");
            }
        }

        public void Invalidate() => Interlocked.Exchange(ref _state, Invalid);
    }
}
