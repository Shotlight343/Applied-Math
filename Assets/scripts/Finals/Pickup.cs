using System.Collections.Generic;
using UnityEngine;

public class Pickup
{
    private const float Scale = 0.6f;
    private const float Lift = 0.05f;
    private const float ClearWidth = 3f;
    private const float ClearHeight = 3f;
    private const float EnemyMargin = 1.5f;
    private const float OtherPickupMargin = 3f;
    private const float PathStep = 0.5f;
    private const int Attempts = 100;

    private readonly Vector3 baseSize;
    private readonly Vector3 pickupSize;
    private readonly int playerId;
    private Vector3 position;
    private bool spawned;
    private bool collected;

    public List<Matrix4x4> Matrices { get; } = new List<Matrix4x4>();

    public Pickup(int playerId, Vector3 baseSize)
    {
        this.playerId = playerId;
        this.baseSize = baseSize;
        pickupSize = baseSize * Scale;
    }

    public bool TrySpawn(float minX, float maxX, float groundTop, float z, float startX, SpikeField spikes, EnemyPatrol enemies, params Pickup[] others)
    {
        Vector3 clearSize = new Vector3(baseSize.x * ClearWidth, baseSize.y * ClearHeight, baseSize.z);

        for (int attempt = 0; attempt < Attempts; attempt++)
        {
            float x = Random.Range(minX, maxX);

            if (enemies.NearX(x, EnemyMargin)) continue;
            if (NearAnyOther(x, others)) continue;

            Vector3 clearCenter = new Vector3(x, groundTop + Lift + clearSize.y * 0.5f, z);
            if (CollisionManager.Instance.Overlaps(clearCenter, clearSize, playerId)) continue;
            if (spikes.Overlaps(clearCenter, clearSize)) continue;
            if (!PathIsClear(startX, x, groundTop, z)) continue;

            position = new Vector3(x, groundTop + pickupSize.y * 0.5f + 0.2f, z);
            Matrices.Add(Matrix4x4.TRS(position, Quaternion.identity, Vector3.one * Scale));
            spawned = true;
            return true;
        }
        Debug.LogWarning("Pickup: no reachable spot found, pickup not spawned.");
        return false;
    }

    private bool NearAnyOther(float x, Pickup[] others)
    {
        foreach (Pickup other in others)
        {
            if (other != null && other.IsNear(x, OtherPickupMargin)) return true;
        }
        return false;
    }

    public bool IsNear(float x, float margin)
    {
        return spawned && Mathf.Abs(position.x - x) < margin;
    }

    public bool Tick(Vector3 playerPosition, Vector3 playerSize)
    {
        if (!spawned || collected) return false;

        AABBBounds player = new AABBBounds(playerPosition, playerSize, -1);
        AABBBounds pickup = new AABBBounds(position, pickupSize, -1);
        if (!pickup.Intersects(player)) return false;

        collected = true;
        Matrices.Clear();
        return true;
    }

    private bool PathIsClear(float fromX, float toX, float groundTop, float z)
    {
        Vector3 probeSize = new Vector3(baseSize.x * 0.9f, baseSize.y * 0.9f, baseSize.z);
        float y = groundTop + Lift + probeSize.y * 0.5f;
        float direction = Mathf.Sign(toX - fromX);
        float distance = Mathf.Abs(toX - fromX);

        for (float traveled = 0f; traveled <= distance; traveled += PathStep)
        {
            Vector3 probe = new Vector3(fromX + direction * traveled, y, z);
            if (CollisionManager.Instance.Overlaps(probe, probeSize, playerId)) return false;
        }
        return true;
    }
}