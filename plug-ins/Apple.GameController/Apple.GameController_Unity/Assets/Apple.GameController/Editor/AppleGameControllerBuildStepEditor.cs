using UnityEditor;
using UnityEditorInternal;

namespace Apple.GameController.Editor
{
    [CustomEditor(typeof(AppleGameControllerBuildStep))]
    public class AppleGameControllerBuildStepEditor : UnityEditor.Editor
    {
        private SerializedObject _serializedSettings;
        private ReorderableList _list;

        private SerializedProperty m_IsEnabledProp;
        private SerializedProperty m_ConfigurePlistProp;
        private SerializedProperty m_SupportsInteractionProp;
        private SerializedProperty m_SupportedControllersProp;

        private void OnEnable()
        {
            m_IsEnabledProp = serializedObject.FindProperty(nameof(AppleGameControllerBuildStep.IsEnabled));
            m_ConfigurePlistProp = serializedObject.FindProperty(nameof(AppleGameControllerBuildStep.ConfigurePlist));
            m_SupportsInteractionProp = serializedObject.FindProperty(nameof(AppleGameControllerBuildStep.GCSupportsControllerUserInteraction));
            m_SupportedControllersProp = serializedObject.FindProperty(nameof(AppleGameControllerBuildStep.SupportedGameControllers));
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            EditorGUILayout.PropertyField(m_IsEnabledProp);
            
            EditorGUILayout.Space();
            EditorGUILayout.PropertyField(m_ConfigurePlistProp);

            var disableOptions = !m_ConfigurePlistProp.boolValue;
            using (new EditorGUI.DisabledGroupScope(disableOptions))
            {
                EditorGUILayout.PropertyField(m_SupportsInteractionProp);
                EditorGUILayout.PropertyField(m_SupportedControllersProp);
            }

            serializedObject.ApplyModifiedProperties();
        }
    }
}
