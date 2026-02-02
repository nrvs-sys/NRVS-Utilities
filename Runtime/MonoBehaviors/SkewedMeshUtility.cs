using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class SkewedMeshUtility : MonoBehaviour
{
    [SerializeField] private float widthTop = 1f;
    [SerializeField] private float widthBottom = 2f;
    [SerializeField] private float height = 3f;
    [SerializeField] private int subdivisionsX = 1; // Number of horizontal subdivisions
    [SerializeField] private int subdivisionsY = 1; // Number of vertical subdivisions

    private MeshFilter meshFilter;

    private void OnValidate()
    {
        UpdateMesh();
    }

    private void UpdateMesh()
    {
        if (!meshFilter) meshFilter = GetComponent<MeshFilter>();

        // Create a new mesh instance
        Mesh mesh = new Mesh();
        meshFilter.mesh = mesh;

        // Ensure at least 1 subdivision
        subdivisionsX = Mathf.Max(1, subdivisionsX);
        subdivisionsY = Mathf.Max(1, subdivisionsY);

        int vertexCount = (subdivisionsY + 1) * (subdivisionsX + 1);
        Vector3[] vertices = new Vector3[vertexCount];
        Vector2[] uv = new Vector2[vertexCount];
        int[] triangles = new int[subdivisionsX * subdivisionsY * 6];

        float stepY = height / subdivisionsY;

        for (int y = 0; y <= subdivisionsY; y++)
        {
            float tY = (float)y / subdivisionsY;
            float currentHeight = tY * height;
            float width = Mathf.Lerp(widthTop, widthBottom, tY);
            float stepX = width / subdivisionsX;

            for (int x = 0; x <= subdivisionsX; x++)
            {
                float tX = (float)x / subdivisionsX;
                int index = y * (subdivisionsX + 1) + x;

                // Create vertex
                vertices[index] = new Vector3(-width * 0.5f + tX * width, currentHeight, 0);

                // UV mapping
                uv[index] = new Vector2(tX, tY);

                // Create triangles connecting the current cell
                if (x < subdivisionsX && y < subdivisionsY)
                {
                    int start = y * (subdivisionsX + 1) + x;

                    triangles[(y * subdivisionsX + x) * 6] = start;
                    triangles[(y * subdivisionsX + x) * 6 + 1] = start + subdivisionsX + 1;
                    triangles[(y * subdivisionsX + x) * 6 + 2] = start + 1;

                    triangles[(y * subdivisionsX + x) * 6 + 3] = start + 1;
                    triangles[(y * subdivisionsX + x) * 6 + 4] = start + subdivisionsX + 1;
                    triangles[(y * subdivisionsX + x) * 6 + 5] = start + subdivisionsX + 2;
                }
            }
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uv;
        mesh.RecalculateNormals();
    }
}