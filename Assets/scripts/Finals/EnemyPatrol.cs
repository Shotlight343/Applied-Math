using System.Collections.Generic;
using UnityEngine;

public class EnemyPatrol
{
    private const float Speed = 4f;
    private const float Scale = 1.5f;
    private const float Lift = 0.05f;

    private struct Enemy
    {
        public Vector3 position;
        public float direction;
        public float minX;
        public float maxX;
    }

    private readonly List<Enemy> enemies = new List<Enemy>();
    private readonly Vector3 size;
    private readonly int playerId;

    public List<Matrix4x4> Matrices { get; } = new List<Matrix4x4>();

    public EnemyPatrol(int playerId, Vector3 baseSize)
    {
        this.playerId = playerId;
        size = baseSize * Scale;
        }
    public bool TrySpawn(float minX, float maxX, float groundTop, float z, float patrolRange, float avoidX, float avoidRadius, SpikeField spikes)
    {
        Vector3 checkSize = new Vector3(size.x * 3f, size.y, size.z);

        for (int attempt = 0; attempt < 30; attempt++)
        {
            float x = Random.Range(minX, maxX);
            if (Mathf.Abs(x - avoidX) < avoidRadius) continue;

            Vector3 position = new Vector3(x, groundTop + size.y * 0.5f + Lift, z);
            if (CollisionManager.Instance.Overlaps(position, checkSize, playerId)) continue;
            if (spikes.Overlaps(position, checkSize)) continue;

            enemies.Add(new Enemy
            {
                position = position,
                direction = Random.value < 0.5f ? -1f : 1f,
                minX = x - patrolRange,
                maxX = x + patrolRange
            });
            return true;
        }
        return false;
    }

    public void Tick(float deltaTime, SpikeField spikes)
    {
        for (int i = 0; i < enemies.Count; i++)
        {
            Enemy e = enemies[i];
            Vector3 next = e.position;
            next.x += e.direction * Speed * deltaTime;

            bool outOfRange = next.x < e.minX || next.x > e.maxX;
            if (outOfRange || CollisionManager.Instance.Overlaps(next, size, playerId) || spikes.Overlaps(next, size))
            {
                e.direction = -e.direction;
            }
            else
            {
                e.position = next;
            }

            enemies[i] = e;
        }

        Matrices.Clear();
        foreach (Enemy e in enemies)
        {
            Matrices.Add(Matrix4x4.TRS(e.position, Quaternion.identity, Vector3.one * Scale));
        }
    }

    public bool HitsPlayer(Vector3 playerPosition, Vector3 playerSize)
    {
        AABBBounds player = new AABBBounds(playerPosition, playerSize, -1);
        foreach (Enemy e in enemies)
        {
            if (new AABBBounds(e.position, size, -1).Intersects(player)) return true;
        }
        return false;
    }
    public bool NearX(float x, float margin)
    {
        foreach (Enemy e in enemies)
        {
            if (x > e.minX - margin && x < e.maxX + margin) return true;
        }
        return false;
    }

    public bool KillAt(Vector3 center, Vector3 checkSize)
    {
        AABBBounds other = new AABBBounds(center, checkSize, -1);
        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            if (new AABBBounds(enemies[i].position, size, -1).Intersects(other))
            {
                enemies.RemoveAt(i);
                return true;
            }
        }
        return false;
    }
}