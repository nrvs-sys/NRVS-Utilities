using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
public class VertexColorUtility : MonoBehaviour
{
    [HideInInspector] public Color[] vertexColors;

    public void Reset()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        vertexColors = new Color[mesh.vertexCount];
        for (int i = 0; i < vertexColors.Length; i++)
        {
            vertexColors[i] = Color.white;
        }
    }

    private void OnValidate()
    {
        ApplyColors();
    }

    public void ApplyColors()
    {
        Mesh mesh = GetComponent<MeshFilter>().mesh;
        mesh.colors = vertexColors;
    }
}