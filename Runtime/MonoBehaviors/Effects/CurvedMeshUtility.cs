using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class CurvedMeshGenerator : MonoBehaviour
{
    public float width = 1.0f; // Total width of the mesh in Unity units
    public float height = 1.0f; // Total height of the mesh
    [Range(1f, 360f)]
    public float curveDegreeWidth = 180.0f; // Degree of curvature for the mesh along the width
    [Range(1f, 360f)]
    public float curveDegreeHeight = 180.0f; // Degree of curvature for the mesh along the height
    public int widthSegments = 32; // Number of subdivisions along the width
    public int heightSegments = 16; // Number of subdivisions along the height

    private MeshFilter meshFilter;

    void OnValidate()
    {
        meshFilter = GetComponent<MeshFilter>();
        meshFilter.mesh = GenerateCurvedMesh(width, height, curveDegreeWidth, curveDegreeHeight, widthSegments, heightSegments);
    }

    Mesh GenerateCurvedMesh(float width, float height, float curveDegreeWidth, float curveDegreeHeight, int widthSegments, int heightSegments)
    {
        Mesh mesh = new Mesh();

        int vertexCount = (widthSegments + 1) * (heightSegments + 1);
        Vector3[] vertices = new Vector3[vertexCount];
        Vector2[] uv = new Vector2[vertexCount];
        int[] triangles = new int[widthSegments * heightSegments * 6];

        float radiusWidth = width / (Mathf.Deg2Rad * curveDegreeWidth);
        float radiusHeight = height / (Mathf.Deg2Rad * curveDegreeHeight);
        float angleStepWidth = curveDegreeWidth / widthSegments;
        float angleStepHeight = curveDegreeHeight / heightSegments;

        int vertexIndex = 0;
        int triangleIndex = 0;

        float centerOffsetWidth = radiusWidth;
        float centerOffsetHeight = radiusHeight;

        for (int y = 0; y <= heightSegments; y++)
        {
            float currentAngleHeight = Mathf.Deg2Rad * angleStepHeight * y - (Mathf.Deg2Rad * curveDegreeHeight / 2);
            float heightPos = Mathf.Sin(currentAngleHeight) * radiusHeight;
            float zHeight = Mathf.Cos(currentAngleHeight) * radiusHeight - centerOffsetHeight;

            for (int x = 0; x <= widthSegments; x++)
            {
                float currentAngleWidth = Mathf.Deg2Rad * angleStepWidth * x - (Mathf.Deg2Rad * curveDegreeWidth / 2);
                float xPos = Mathf.Sin(currentAngleWidth) * radiusWidth;
                float yPos = heightPos;
                float zPos = -(Mathf.Cos(currentAngleWidth) * radiusWidth - centerOffsetWidth + zHeight);
                
                vertices[vertexIndex] = new Vector3(xPos, yPos, zPos);
                uv[vertexIndex] = new Vector2(x / (float)widthSegments, y / (float)heightSegments);

                if (x < widthSegments && y < heightSegments)
                {
                    triangles[triangleIndex] = vertexIndex;
                    triangles[triangleIndex + 1] = vertexIndex + 1;
                    triangles[triangleIndex + 2] = vertexIndex + widthSegments + 1;

                    triangles[triangleIndex + 3] = vertexIndex + 1;
                    triangles[triangleIndex + 4] = vertexIndex + widthSegments + 2;
                    triangles[triangleIndex + 5] = vertexIndex + widthSegments + 1;

                    triangleIndex += 6;
                }

                vertexIndex++;
            }
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uv;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        return mesh;
    }
}