using UnityEditor;
using UnityEditorInternal;

namespace Apple.GameController.Editor
{
    [CustomEditor(typeof(AppleGameControllerBuildStep))]
    public class AppleGameControllerBuildStepEditor : UnityEditor.Editor
    {
        private SerializedObject _serializedSettings;
        private ReorderableList _list;

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            var settings = (target as AppleGameControllerBuildStep)!;
            
            settings.IsEnabled = DrawToggle(ObjectNames.NicifyVariableName(nameof(settings.IsEnabled)), settings.IsEnabled);
            EditorGUILayout.Space();
            settings.ConfigurePlist = DrawToggle(ObjectNames.NicifyVariableName(nameof(settings.ConfigurePlist)), settings.ConfigurePlist);

            EditorGUI.indentLevel++;
            var disableOptions = !settings.ConfigurePlist;
            using (new EditorGUI.DisabledGroupScope(disableOptions))
            {
                settings.GCSupportsControllerUserInteraction = DrawToggle(ObjectNames.NicifyVariableName(nameof(settings.GCSupportsControllerUserInteraction)), settings.GCSupportsControllerUserInteraction);

                var gameControllersLabel = ObjectNames.NicifyVariableName(nameof(settings.SupportedGameControllers));
                var result = (AppleGameControllerBuildStep.GameControllers) EditorGUILayout.EnumFlagsField(gameControllersLabel, settings.SupportedGameControllers);
                if (result != settings.SupportedGameControllers)
                {
                    Undo.RecordObject(target, $"Modified {gameControllersLabel}");
                    EditorUtility.SetDirty(target);
                    serializedObject.ApplyModifiedProperties();
                }
                settings.SupportedGameControllers = result;
            }
            EditorGUI.indentLevel--;

            return;
            
            bool DrawToggle(string label, bool value)
            {
                var result = EditorGUILayout.Toggle(label, value);
                if (result != value)
                {
                    Undo.RecordObject(target, $"Modified {label}");
                    EditorUtility.SetDirty(target);
                    serializedObject.ApplyModifiedProperties();
                }
                return result;
            }
        }
    }
}
