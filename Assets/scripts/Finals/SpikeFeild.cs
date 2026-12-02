using System.Collections.Generic;
using UnityEngine;

public class SpikeField
{
    private const float Scale = 1.5f;
    private const float Lift = 0.05f;
    private const float HitWidth = 0.6f;
    private const float HitHeight = 0.7f;
    private const float MinSpacing = 1.8f;

    private readonly List<Vector3> positions = new List<Vector3>();
    private readonly Vector3 size;
    private readonly Vector3 hitSize;
    private readonly int playerId;

    public List<Matrix4x4> Matrices { get; } = new List<Matrix4x4>();

    public SpikeField(int playerId, Vector3 baseSize)
    {
        this.playerId = playerId;
        size = baseSize * Scale;
        hitSize = new Vector3(size.x * HitWidth, size.y * HitHeight, size.z);
    }

    public bool TrySpawn(float minX, float maxX, float groundTop, float z, float avoidX, float avoidRadius)
    {
        Vector3 checkSize = new Vector3(size.x * 1.5f, size.y, size.z);

        for (int attempt = 0; attempt < 30; attempt++)
        {
            float x = Random.Range(minX, maxX);
            if (Mathf.Abs(x - avoidX) < avoidRadius) continue;

            Vector3 position = new Vector3(x, groundTop + size.y * 0.5f + Lift, z);
            if (CollisionManager.Instance.Overlaps(position, checkSize, playerId)) continue;
            if (TooCloseToAnother(x)) continue;

            positions.Add(position);
            Matrices.Add(Matrix4x4.TRS(position, Quaternion.identity, Vector3.one * Scale));
            return true;
        }
        return false;
    }

    public bool HitsPlayer(Vector3 playerPosition, Vector3 playerSize)
    {
        AABBBounds player = new AABBBounds(playerPosition, playerSize, -1);
        foreach (Vector3 position in positions)
        {
            Vector3 hitCenter = position + Vector3.down * (size.y - hitSize.y) * 0.5f;
            if (new AABBBounds(hitCenter, hitSize, -1).Intersects(player)) return true;
        }
        return false;
    }

    private bool TooCloseToAnother(float x)
    {
        foreach (Vector3 position in positions)
        {
            if (Mathf.Abs(position.x - x) < MinSpacing) return true;
        }
        return false;
    }

    public bool Overlaps(Vector3 center, Vector3 checkSize)
    {
        AABBBounds other = new AABBBounds(center, checkSize, -1);
        foreach (Vector3 position in positions)
        {
            Vector3 hitCenter = position + Vector3.down * (size.y - hitSize.y) * 0.5f;
            if (new AABBBounds(hitCenter, hitSize, -1).Intersects(other)) return true;
        }
        return false;
    }
}