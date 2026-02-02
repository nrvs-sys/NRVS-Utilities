using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(VisualSizeUtility))]
public class VisualSizeUtilityEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        VisualSizeUtility util = (VisualSizeUtility)target;

        EditorGUILayout.Space();
        if (GUILayout.Button("Recalculate Bounds"))
        {
            util.CalculateBounds();
        }

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Debug Info", EditorStyles.boldLabel);
        EditorGUILayout.LabelField($"Magnitude: {util.magnitude}");
    }
}