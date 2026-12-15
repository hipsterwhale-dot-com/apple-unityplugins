using Apple.Core;
using System;
using UnityEditor;
using UnityEngine;

#if (UNITY_EDITOR_OSX && (UNITY_IOS || UNITY_TVOS || UNITY_STANDALONE_OSX || UNITY_VISIONOS))
using UnityEditor.iOS.Xcode;
#endif

namespace Apple.GameController.Editor
{
    public class AppleGameControllerBuildStep : AppleBuildStep
    {
        public bool ConfigurePlist = true;

        public bool GCSupportsControllerUserInteraction = true;
        public GameControllers SupportedGameControllers = GameControllers.ExtendedGamepad;

        [Flags]
        public enum GameControllers
        {
            /// <summary> The extended set of gamepad controls. See GCExtendedGamepad. </summary>
            ExtendedGamepad = 1 << 0,

            /// <summary> The set of spatial gamepad controls. </summary>
            SpatialGamepad = 1 << 1,

            /// <summary> The 1st Generation Siri Remote. See GCMicroGamepad. </summary>
            MicroGamepad = 1 << 2,

            /// <summary>
            /// The 2nd Generation Siri Remote. A directional pad without motion or rotation. See GCDirectionalGamepad.
            /// Available in iOS 14.3+, macOS 11.1+, Mac Catalyst 14.3+, and tvOS 14.3+.
            /// </summary>
            DirectionalGamepad = 1 << 3,
        }

        public override string DisplayName => "Apple.GameController";
        public override BuildTarget[] SupportedTargets => new BuildTarget[] {BuildTarget.iOS, BuildTarget.tvOS, BuildTarget.StandaloneOSX, BuildTarget.VisionOS};

#if (UNITY_EDITOR_OSX && (UNITY_IOS || UNITY_TVOS || UNITY_STANDALONE_OSX || UNITY_VISIONOS))
        public override void OnProcessInfoPlist(AppleBuildProfile _, BuildTarget buildTarget, string pathToBuiltTarget, PlistDocument infoPlist)
        {
            if (!ConfigurePlist)
                return;

            // Notify that we support controllers
            infoPlist.root.SetBoolean("GCSupportsControllerUserInteraction", GCSupportsControllerUserInteraction);

            if (!GCSupportsControllerUserInteraction)
                return;

            const string Key = "GCSupportedGameControllers";
            const string ProfileName = "ProfileName";

            var supportedGameControllersList = new PlistElementArray();
            infoPlist.root.values[Key] = supportedGameControllersList;

            if ((SupportedGameControllers & GameControllers.ExtendedGamepad) != 0)
            {
                supportedGameControllersList.AddDict().SetString(ProfileName, nameof(GameControllers.ExtendedGamepad));
            }
            if ((SupportedGameControllers & GameControllers.SpatialGamepad) != 0)
            {
                supportedGameControllersList.AddDict().SetString(ProfileName, nameof(GameControllers.SpatialGamepad));
            }
            if ((SupportedGameControllers & GameControllers.MicroGamepad) != 0)
            {
                supportedGameControllersList.AddDict().SetString(ProfileName, nameof(GameControllers.MicroGamepad));
            }
            if ((SupportedGameControllers & GameControllers.DirectionalGamepad) != 0)
            {
                supportedGameControllersList.AddDict().SetString(ProfileName, nameof(GameControllers.DirectionalGamepad));
            }
        }

        public override void OnProcessFrameworks(AppleBuildProfile _, BuildTarget buildTarget, string generatedProjectPath, PBXProject pbxProject)
        {
            if (Array.IndexOf(SupportedTargets, buildTarget) > -1)
            {
                AppleNativeLibraryUtility.ProcessWrapperLibrary(DisplayName, buildTarget, generatedProjectPath, pbxProject);
                AppleNativeLibraryUtility.AddPlatformFrameworkDependency("GameController.framework", false, buildTarget, pbxProject);
            }
            else
            {
                Debug.LogWarning($"[{DisplayName}] No native library defined for Unity build target {buildTarget.ToString()}. Skipping.");
            }
        }
#endif // (UNITY_EDITOR_OSX && (UNITY_IOS || UNITY_TVOS || UNITY_STANDALONE_OSX || UNITY_VISIONOS))
    }
}
