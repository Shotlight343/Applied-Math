using System.Collections.Generic;
using UnityEngine;

public static class SpikeMeshBuilder
{
    public static Mesh Build(float width, float height, float depth)
    {
        float hw = width * 0.5f;
        float hh = height * 0.5f;
        float hd = depth * 0.5f;

        Vector3 frontLeft = new Vector3(-hw, -hh, -hd);
        Vector3 frontRight = new Vector3(hw, -hh, -hd);
        Vector3 frontTip = new Vector3(0, hh, -hd);
        Vector3 backLeft = new Vector3(-hw, -hh, hd);
        Vector3 backRight = new Vector3(hw, -hh, hd);
        Vector3 backTip = new Vector3(0, hh, hd);

        List<Vector3> vertices = new List<Vector3>();
        List<int> triangles = new List<int>();

        AddTriangle(vertices, triangles, frontLeft, frontTip, frontRight);
        AddTriangle(vertices, triangles, backLeft, backRight, backTip);

        AddTriangle(vertices, triangles, frontLeft, frontRight, backRight);
        AddTriangle(vertices, triangles, frontLeft, backRight, backLeft);

        AddTriangle(vertices, triangles, frontLeft, backLeft, backTip);
        AddTriangle(vertices, triangles, frontLeft, backTip, frontTip);

        AddTriangle(vertices, triangles, frontRight, frontTip, backTip);
        AddTriangle(vertices, triangles, frontRight, backTip, backRight);

        Vector2[] uvs = new Vector2[vertices.Count];
        for (int i = 0; i < uvs.Length; i++)
        {
            uvs[i] = new Vector2(vertices[i].x / width + 0.5f, vertices[i].y / height + 0.5f);
        }

        Mesh mesh = new Mesh();
        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangles.ToArray();
        mesh.uv = uvs;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    private static void AddTriangle(List<Vector3> vertices, List<int> triangles, Vector3 a, Vector3 b, Vector3 c)
    {
        int start = vertices.Count;
        vertices.Add(a);
        vertices.Add(b);
        vertices.Add(c);
        triangles.Add(start);
        triangles.Add(start + 1);
        triangles.Add(start + 2);
    }
}