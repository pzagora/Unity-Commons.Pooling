using UnityEditor;
using UnityEngine.UIElements;

namespace Commons.Editor
{
    [CustomEditor(typeof(PoolSettings))]
    [CanEditMultipleObjects]
    internal sealed class PoolSettingsEditor : UnityEditor.Editor
    {
        public override bool UseDefaultMargins() => false;

        public override VisualElement CreateInspectorGUI()
        {
            var root = InspectorLayout.Create();
            var section = InspectorLayout.AddSection(root, "Pool Settings");
            section.Add(InspectorLayout.Field(serializedObject.FindProperty("timeToLive")));
            section.Add(InspectorLayout.Field(serializedObject.FindProperty("initialSize")));
            section.Add(InspectorLayout.Field(serializedObject.FindProperty("maxSize")));
            return root;
        }
    }
}
