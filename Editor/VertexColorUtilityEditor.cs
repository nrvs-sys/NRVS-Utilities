using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(VertexColorUtility))]
public class VertexColorUtilityEditor : Editor
{
    public override void OnInspectorGUI()
    {
        VertexColorUtility utility = (VertexColorUtility)target;
        if (utility.vertexColors == null || utility.vertexColors.Length == 0)
        {
            utility.Reset();
        }

        for (int i = 0; i < utility.vertexColors.Length; i++)
        {
            utility.vertexColors[i] = EditorGUILayout.ColorField($"Vertex {i} Color", utility.vertexColors[i]);
        }

        if (GUI.changed)
        {
            utility.ApplyColors();
            EditorUtility.SetDirty(target);
        }
    }
}