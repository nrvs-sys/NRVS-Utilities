using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Rendering;

public class FastMeshBuilder
{
    public readonly Mesh mesh;

    public readonly Vector3[] vertices;
    public readonly Vector3[] normals;
    public readonly Vector2[] uvs;
    public readonly int[] triangles;

    public readonly int vertexCount;
    public readonly int triangleCount;

    public FastMeshBuilder(int vertexCount, int triangleCount)
    {
        mesh = new Mesh();

        this.vertexCount = vertexCount;
        this.triangleCount = triangleCount;

        vertices = new Vector3[vertexCount];
        normals = new Vector3[vertexCount];
        uvs = new Vector2[vertexCount];
        triangles = new int[triangleCount];
    }

    public void Upload(bool recalculateBounds = true, bool uploadTriangles = true, bool uploadNormals = true, bool uploadUvs = true)
    {
        mesh.vertices = vertices;

        if (uploadTriangles)
            mesh.triangles = triangles;

        if (uploadNormals)
            mesh.normals = normals;

        if (uploadUvs)
            mesh.uv = uvs;

        if (recalculateBounds)
            mesh.RecalculateBounds();
    }

    /// <summary>
    /// TODO - break out into new class, optimized around NativeArrays
    /// </summary>
    /// <param name="vertices"></param>
    /// <param name="normals"></param>
    /// <param name="uvs"></param>
    /// <param name="recalculateBounds"></param>
    public void UploadVertexData(NativeArray<float3> vertices, NativeArray<float3> normals, NativeArray<float2> uvs, bool recalculateBounds = true)
    {
        mesh.SetVertices(vertices);
        mesh.SetNormals(normals);
        mesh.SetUVs((int)VertexAttribute.TexCoord0, uvs);

        if (recalculateBounds)
            mesh.RecalculateBounds();
    }
}
