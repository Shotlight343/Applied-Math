using System.Collections.Generic;
using UnityEngine;

public class InstancedBoxRenderer
{
    private const int MaxBatchSize = 1023;

    private readonly Mesh mesh;
    private readonly Material material;
    private readonly Matrix4x4[] batch = new Matrix4x4[MaxBatchSize];
    private readonly Vector3 extents;

    public InstancedBoxRenderer(Mesh mesh, Material material)
    {
        this.mesh = mesh;
        this.material = material;
        extents = mesh.bounds.extents;
    }

    public void Render(List<Matrix4x4> matrices)
    {
        Camera cam = Camera.main;
        bool cull = cam != null;

        Vector3 camPos = Vector3.zero;
        Vector3 forward = Vector3.forward;
        Vector3 right = Vector3.right;
        Vector3 up = Vector3.up;
        float tanV = 0f;
        float tanH = 0f;
        float near = 0f;
        float far = 0f;

        if (cull)
        {
            Transform t = cam.transform;
            camPos = t.position;
            forward = t.forward;
            right = t.right;
            up = t.up;
            tanV = Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
            tanH = tanV * cam.aspect;
            near = cam.nearClipPlane;
            far = cam.farClipPlane;
        }

        float sideScaleH = Mathf.Sqrt(1f + tanH * tanH);
        float sideScaleV = Mathf.Sqrt(1f + tanV * tanV);

        for (int i = 0; i < matrices.Count; i += MaxBatchSize)
        {
            int count = Mathf.Min(MaxBatchSize, matrices.Count - i);
            for (int j = 0; j < count; j++)
            {
                Matrix4x4 m = matrices[i + j];

                if (cull && IsOutside(m, camPos, forward, right, up, tanH, tanV, sideScaleH, sideScaleV, near, far))
                {
                    m.SetColumn(0, Vector4.zero);
                    m.SetColumn(1, Vector4.zero);
                    m.SetColumn(2, Vector4.zero);
                }

                batch[j] = m;
            }
            Graphics.DrawMeshInstanced(mesh, 0, material, batch, count);
        }
    }

    private bool IsOutside(Matrix4x4 m, Vector3 camPos, Vector3 forward, Vector3 right, Vector3 up,
        float tanH, float tanV, float sideScaleH, float sideScaleV, float near, float far)
    {
        Vector3 toObject = (Vector3)m.GetColumn(3) - camPos;

        float sx = ((Vector3)m.GetColumn(0)).magnitude;
        float sy = ((Vector3)m.GetColumn(1)).magnitude;
        float sz = ((Vector3)m.GetColumn(2)).magnitude;
        float radius = new Vector3(sx * extents.x, sy * extents.y, sz * extents.z).magnitude;

        float depth = Vector3.Dot(toObject, forward);
        if (depth + radius < near) return true;
        if (depth - radius > far) return true;

        float lateral = Mathf.Abs(Vector3.Dot(toObject, right));
        if (lateral - radius * sideScaleH > depth * tanH) return true;

        float vertical = Mathf.Abs(Vector3.Dot(toObject, up));
        if (vertical - radius * sideScaleV > depth * tanV) return true;

        return false;
    }
}