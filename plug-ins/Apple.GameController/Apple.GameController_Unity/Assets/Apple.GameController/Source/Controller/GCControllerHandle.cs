using System.Runtime.InteropServices;

namespace Apple.GameController.Controller
{
    [StructLayout(LayoutKind.Sequential)]
    public struct GCControllerHandle
    {
        private const string _xboxControllerType       = "Xbox One";
        private const string _dualShockControllerType  = "DualShock 4";
        private const string _dualSenseControllerType  = "DualSense";
        private const string _siriRemoteControllerType = "Siri Remote";
        private const string _switchProControllerType  = "Switch Pro Controller";

        public string UniqueId;
        public string ProductCategory;
        public string VendorName;
        [MarshalAs(UnmanagedType.I1)]
        public bool IsAttachedToDevice;
        [MarshalAs(UnmanagedType.I1)]
        public bool HasHaptics;
        [MarshalAs(UnmanagedType.I1)]
        public bool HasLight;
        [MarshalAs(UnmanagedType.I1)]
        public bool HasBattery;

        [MarshalAs(UnmanagedType.U1)]
        public byte SupportedHapticsLocalityFlags;

        public GCControllerType GetControllerType()
        {
            return ProductCategory switch
            {
                _xboxControllerType => GCControllerType.XboxOne,
                _dualShockControllerType => GCControllerType.DualShock,
                _dualSenseControllerType => GCControllerType.DualSense,
                _siriRemoteControllerType => GCControllerType.SiriRemote,
                _switchProControllerType => GCControllerType.SwitchPro,
                _ => GCControllerType.Unknown
            };
        }

        public bool SupportsHapticsLocality(GCHapticsLocality locality)
        {
            return HasHaptics && (SupportedHapticsLocalityFlags & (1 << (int)locality)) != 0;
        }
    }
}