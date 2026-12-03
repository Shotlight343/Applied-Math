using System.Collections.Generic;
using UnityEngine;

public class EndGoal
{
    private const float Scale = 1.5f;

    private Vector3 center;
    private Vector3 size;

    public List<Matrix4x4> Matrices { get; } = new List<Matrix4x4>();

    public void Spawn(float x, float groundTop, float z, Vector3 baseSize)
    {
        size = baseSize * Scale;
        center = new Vector3(x, groundTop + size.y * 0.5f + 0.05f, z);

        Matrices.Clear();
        Matrices.Add(Matrix4x4.TRS(center, Quaternion.identity, Vector3.one * Scale));
    }

    public bool Reached(Vector3 playerPosition, Vector3 playerSize)
    {
        AABBBounds player = new AABBBounds(playerPosition, playerSize, -1);
        return new AABBBounds(center, size, -1).Intersects(player);
    }
}