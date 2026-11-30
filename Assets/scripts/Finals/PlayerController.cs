using UnityEngine;

// Only job: read input, apply gravity, and move the player against CollisionManager.
// This is where jump (assignment requirement 1) belongs.
public class PlayerController
{
    private const float JumpSpeed = 14f;
    private const float RiseGravityMultiplier = 2.5f;
    private const float FallGravityMultiplier = 0.4f;
    private const float AirSpeedMultiplier = 0.5f;
    private readonly BoxWorld world;
    private readonly PlayerCameraFollow cameraFollow;
    private readonly float speed;
    private readonly float gravity;

    private Vector3 position;
    private Vector3 velocity;
    private bool isGrounded;

    public Vector3 Position => position;
    public float Facing { get; private set; } = 1f;

    public PlayerController(BoxWorld world, PlayerCameraFollow cameraFollow, Vector3 startPosition, float speed, float gravity)
    {
        this.world = world;
        this.cameraFollow = cameraFollow;
        this.speed = speed;
        this.gravity = gravity;
        position = startPosition;
    }

    public void Tick(float deltaTime)
    {
        ApplyGravity(deltaTime);
        MoveHorizontal(deltaTime);
        MoveVertical(deltaTime);

        world.MovePlayer(position);
        cameraFollow?.SetPlayerPosition(position);
    }
    private void UpdateGrounded()
    {
        isGrounded = velocity.y <= 0 && IsBlocked(position + Vector3.down * 0.1f);
    }

    private void ApplyGravity(float deltaTime)
    {
        if (isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            velocity.y = JumpSpeed;
            return;
        }

        float multiplier = velocity.y > 0 ? RiseGravityMultiplier : FallGravityMultiplier;
        velocity.y -= gravity * multiplier * deltaTime;
    }

    private void MoveHorizontal(float deltaTime)
    {
        float input = 0;
        if (Input.GetKey(KeyCode.A)) input -= 1;
        if (Input.GetKey(KeyCode.D)) input += 1;
        if (input != 0) Facing = input;

        Vector3 target = position;
        target.x += input * speed * deltaTime;

        if (!IsBlocked(target))
        {
            position.x = target.x;
        }
    }

    private void MoveVertical(float deltaTime)
    {
        Vector3 target = position;
        target.y += velocity.y * deltaTime;

        if (IsBlocked(target))
        {
            if (velocity.y < 0) isGrounded = true; // hit something while falling
            velocity.y = 0;
        }
        else
        {
            position.y = target.y;
            isGrounded = false;
        }
    }

    private bool IsBlocked(Vector3 proposedPosition)
    {
        return CollisionManager.Instance.CheckCollision(world.PlayerId, proposedPosition, out _);
    }
}
