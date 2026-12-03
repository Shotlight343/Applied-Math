using UnityEngine;

public class PlayerHealth
{
    public const int MaxHitPoints = 3;
    private const float InvulnerableTime = 1.5f;
    private const float FlashInterval = 0.1f;
    private const float StarDuration = 6f;

    private int hitPoints = MaxHitPoints;
    private float invulnerableTimer;
    private float starTimer;

    public int HitPoints => hitPoints;
    public int ExtraLives { get; private set; }
    public bool IsStarActive => starTimer > 0f;
    public float StarTimeLeft => starTimer;
    public bool IsInvulnerable => invulnerableTimer > 0f || starTimer > 0f;
    public bool Visible => invulnerableTimer <= 0f || Mathf.FloorToInt(invulnerableTimer / FlashInterval) % 2 == 0;

    public void Tick(float deltaTime)
    {
        if (invulnerableTimer > 0f)
        {
            invulnerableTimer = Mathf.Max(0f, invulnerableTimer - deltaTime);
        }
        if (starTimer > 0f)
        {
            starTimer = Mathf.Max(0f, starTimer - deltaTime);
        }
    }

    public void AddExtraLife()
    {
        ExtraLives++;
    }

    public void ActivateStar()
    {
        starTimer = StarDuration;
    }

    public bool TakeHit(int damage)
    {
        if (IsInvulnerable) return false;

        hitPoints -= damage;

        if (hitPoints > 0)
        {
            invulnerableTimer = InvulnerableTime;
            return false;
        }

        if (ExtraLives > 0)
        {
            ExtraLives--;
            hitPoints = MaxHitPoints;
            invulnerableTimer = InvulnerableTime;
            return false;
        }

        return true;
    }
    public bool Kill()
    {
        return !IsStarActive;
    }
}