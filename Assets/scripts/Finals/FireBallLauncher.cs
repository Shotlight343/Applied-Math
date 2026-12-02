using System.Collections.Generic;
using UnityEngine;

public class FireballLauncher
{
    private const float Speed = 15f;
    private const float MaxDistance = 30f;
    private const float Cooldown = 0.4f;
    private const float Scale = 0.3f;
    private const float SpawnOffset = 0.7f;

    private struct Fireball
    {
        public Vector3 position;
        public float direction;
        public float traveled;
    }

    private readonly List<Fireball> fireballs = new List<Fireball>();
    private readonly Vector3 colliderSize;
    private readonly int playerId;
    private float cooldownTimer;

    public List<Matrix4x4> Matrices { get; } = new List<Matrix4x4>();
    public bool Enabled { get; set; }

    public FireballLauncher(int playerId, Vector3 baseSize)
    {
        this.playerId = playerId;
        colliderSize = baseSize * Scale;
    }

    public void Tick(float deltaTime, Vector3 playerPosition, float facing, EnemyPatrol enemies)
    {
        cooldownTimer -= deltaTime;

        if (Enabled && Input.GetKeyDown(KeyCode.F) && cooldownTimer <= 0f)
        {
            Fire(playerPosition, facing);
        }

        Move(deltaTime, enemies);
        RebuildMatrices();
    }
    private void Fire(Vector3 playerPosition, float facing)
    {
        cooldownTimer = Cooldown;
        fireballs.Add(new Fireball
        {
            position = playerPosition + Vector3.right * facing * SpawnOffset,
            direction = facing,
            traveled = 0f
        });
    }

 private void Move(float deltaTime, EnemyPatrol enemies)
{
    for (int i = fireballs.Count - 1; i >= 0; i--)
    {
        Fireball f = fireballs[i];
        float step = Speed * deltaTime;
        f.position.x += f.direction * step;
        f.traveled += step;

        bool hitSomething = f.traveled >= MaxDistance
            || CollisionManager.Instance.Overlaps(f.position, colliderSize, playerId)
            || enemies.KillAt(f.position, colliderSize);

        if (hitSomething)
        {
            fireballs.RemoveAt(i);
        }
        else
        {
            fireballs[i] = f;
        }
    }
}

    private void RebuildMatrices()
    {
        Matrices.Clear();
        foreach (Fireball f in fireballs)
        {
            Matrices.Add(Matrix4x4.TRS(f.position, Quaternion.identity, Vector3.one * Scale));
        }
    }
}