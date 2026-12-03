using System.Collections.Generic;
using UnityEngine;

public class EnhancedMeshGenerator : MonoBehaviour
{
    [Header("Rendering")]
    public Material material;
    public Material fireballMaterial;
    public Material enemyMaterial;
    public Material spikeMaterial;
    public Material lifeMaterial;
    public Material starMaterial;
    public Material goalMaterial;
    public int instanceCount = 100;
    public float width = 1f;
    public float height = 1f;
    public float depth = 1f;

    [Header("Player")]
    public float movementSpeed = 5f;
    public float gravity = 9.8f;

    [Header("Health")]
    public int enemyDamage = 1;

    [Header("Camera")]
    public PlayerCameraFollow cameraFollow;

    [Header("World Layout")]
    public float constantZPosition = 0f;
    public float minX = -50f;
    public float maxX = 50f;
    public float minY = -50f;
    public float maxY = 50f;

    [Header("Ground")]
    public float groundY = -20f;
    public float groundWidth = 200f;
    public float groundDepth = 200f;

    [Header("Enemies")]
    public int enemyCount = 3;
    public float enemyPatrolRange = 8f;

    [Header("Spikes")]
    public int spikeCount = 6;

    private BoxWorld world;
    private PlayerController player;
    private PlayerHealth health;
    private FireballLauncher fireballs;
    private EnemyPatrol enemies;
    private SpikeField spikes;
    private Pickup fireballPickup;
    private Pickup lifePickup;
    private Pickup starPickup;
    private EndGoal goal;
    private InstancedBoxRenderer boxRenderer;
    private InstancedBoxRenderer fireballRenderer;
    private InstancedBoxRenderer enemyRenderer;
    private InstancedBoxRenderer spikeRenderer;
    private InstancedBoxRenderer lifeRenderer;
    private InstancedBoxRenderer starRenderer;
    private InstancedBoxRenderer goalRenderer;
    private readonly List<Matrix4x4> starPlayerMatrices = new List<Matrix4x4>();
    private float levelTime;
    private bool won;

    void Start()
    {
        SetupCamera();

        Mesh mesh = CubeMeshBuilder.Build(width, height, depth);
        Mesh spikeMesh = SpikeMeshBuilder.Build(width, height, depth);

        boxRenderer = new InstancedBoxRenderer(mesh, material);
        fireballRenderer = new InstancedBoxRenderer(mesh, fireballMaterial != null ? fireballMaterial : material);
        enemyRenderer = new InstancedBoxRenderer(mesh, enemyMaterial != null ? enemyMaterial : material);
        spikeRenderer = new InstancedBoxRenderer(spikeMesh, spikeMaterial != null ? spikeMaterial : material);
        lifeRenderer = new InstancedBoxRenderer(mesh, lifeMaterial != null ? lifeMaterial : material);
        starRenderer = new InstancedBoxRenderer(mesh, starMaterial != null ? starMaterial : material);
        goalRenderer = new InstancedBoxRenderer(mesh, goalMaterial != null ? goalMaterial : material);

        BuildLevel();
    }

    void Update()
    {
        if (won)
        {
            if (Input.GetKeyDown(KeyCode.R)) BuildLevel();
            else RenderAll();
            return;
        }

        levelTime += Time.deltaTime;

        health.Tick(Time.deltaTime);
        player.Tick(Time.deltaTime);
        fireballs.Tick(Time.deltaTime, player.Position, player.Facing, enemies);
        enemies.Tick(Time.deltaTime, spikes);

        Vector3 playerSize = new Vector3(width, height, depth);

        if (health.IsStarActive)
        {
            while (enemies.KillAt(player.Position, playerSize)) { }
        }

        bool dead = false;
        if (enemies.HitsPlayer(player.Position, playerSize))
        {
            dead = health.TakeHit(enemyDamage);
        }
        if (!dead && spikes.HitsPlayer(player.Position, playerSize))
        {
            dead = health.Kill();
        }
        if (dead)
        {
            BuildLevel();
            return;
        }

        if (goal.Reached(player.Position, playerSize))
        {
            won = true;
        }

        world.SetPlayerVisible(health.Visible && !health.IsStarActive);

        starPlayerMatrices.Clear();
        if (health.IsStarActive)
        {
            starPlayerMatrices.Add(Matrix4x4.TRS(player.Position, Quaternion.identity, Vector3.one));
        }

        if (fireballPickup.Tick(player.Position, playerSize))
        {
            fireballs.Enabled = true;
        }
        if (lifePickup.Tick(player.Position, playerSize))
        {
            health.AddExtraLife();
        }
        if (starPickup.Tick(player.Position, playerSize))
        {
            health.ActivateStar();
        }

        RenderAll();
    }

    private void RenderAll()
    {
        boxRenderer.Render(world.Matrices);
        fireballRenderer.Render(fireballs.Matrices);
        fireballRenderer.Render(fireballPickup.Matrices);
        lifeRenderer.Render(lifePickup.Matrices);
        starRenderer.Render(starPickup.Matrices);
        starRenderer.Render(starPlayerMatrices);
        enemyRenderer.Render(enemies.Matrices);
        spikeRenderer.Render(spikes.Matrices);
        goalRenderer.Render(goal.Matrices);
    }

    void OnGUI()
    {
        if (health == null) return;

        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 24;
        style.fontStyle = FontStyle.Bold;
        style.normal.textColor = Color.white;

        float x = 15f;
        float y = 15f;
        float boxSize = 28f;
        float gap = 8f;

        for (int i = 0; i < PlayerHealth.MaxHitPoints; i++)
        {
            GUI.color = i < health.HitPoints ? new Color(0.9f, 0.15f, 0.2f) : new Color(0.25f, 0.25f, 0.25f, 0.8f);
            GUI.DrawTexture(new Rect(x + i * (boxSize + gap), y, boxSize, boxSize), Texture2D.whiteTexture);
        }
        GUI.color = Color.white;

        GUI.Label(new Rect(x, y + boxSize + 6f, 300f, 36f), "Extra lives: " + health.ExtraLives, style);

        if (health.IsStarActive)
        {
            style.normal.textColor = new Color(1f, 0.85f, 0.2f);
            GUI.Label(new Rect(x, y + boxSize + 42f, 300f, 36f), "Star: " + health.StarTimeLeft.ToString("0.0") + "s", style);
            style.normal.textColor = Color.white;
        }

        string timeText = string.Format("{0:00}:{1:00.00}", (int)(levelTime / 60f), levelTime % 60f);
        style.alignment = TextAnchor.UpperRight;
        GUI.Label(new Rect(Screen.width - 215f, y, 200f, 40f), timeText, style);

        if (won)
        {
            GUIStyle big = new GUIStyle(GUI.skin.label);
            big.fontStyle = FontStyle.Bold;
            big.alignment = TextAnchor.MiddleCenter;
            big.normal.textColor = Color.purple;

            big.fontSize = 64;
            GUI.Label(new Rect(0, Screen.height * 0.5f - 80f, Screen.width, 100f), "YOU WIN!", big);

            big.fontSize = 28;
            GUI.Label(new Rect(0, Screen.height * 0.5f + 20f, Screen.width, 50f), "Time: " + timeText + "   Press R to restart", big);
        }
    }

    private void BuildLevel()
    {
        levelTime = 0f;
        won = false;
        CollisionManager.Instance.Clear();

        Vector3 baseSize = new Vector3(width, height, depth);

        world = new BoxWorld(width, height, depth);

        Vector3 playerStart = new Vector3(0, 10, constantZPosition);
        world.CreatePlayer(playerStart);
        world.CreateGround(new Vector3(0, groundY, constantZPosition), groundWidth, groundDepth);
        world.SpawnRandomBoxes(instanceCount - 2, new Vector2(minX, maxX), new Vector2(minY, maxY), constantZPosition);

        health = new PlayerHealth();
        player = new PlayerController(world, cameraFollow, playerStart, movementSpeed, gravity);
        fireballs = new FireballLauncher(world.PlayerId, baseSize);

        float groundTop = groundY + height * 0.5f;

        spikes = new SpikeField(world.PlayerId, baseSize);
        for (int i = 0; i < spikeCount; i++)
        {
            spikes.TrySpawn(minX, maxX, groundTop, constantZPosition, playerStart.x, 6f);
        }

        enemies = new EnemyPatrol(world.PlayerId, baseSize);
        for (int i = 0; i < enemyCount; i++)
        {
            enemies.TrySpawn(minX, maxX, groundTop, constantZPosition, enemyPatrolRange, playerStart.x, 4f, spikes);
        }

        fireballPickup = new Pickup(world.PlayerId, baseSize);
        fireballPickup.TrySpawn(minX, maxX, groundTop, constantZPosition, playerStart.x, spikes, enemies);

        lifePickup = new Pickup(world.PlayerId, baseSize);
        lifePickup.TrySpawn(minX, maxX, groundTop, constantZPosition, playerStart.x, spikes, enemies, fireballPickup);

        starPickup = new Pickup(world.PlayerId, baseSize);
        starPickup.TrySpawn(minX, maxX, groundTop, constantZPosition, playerStart.x, spikes, enemies, fireballPickup, lifePickup);

        goal = new EndGoal();
        float goalX = Mathf.Min(maxX + enemyPatrolRange + 4f, groundWidth * 0.5f - 3f);
        goal.Spawn(goalX, groundTop, constantZPosition, baseSize);
    }

    private void SetupCamera()
    {
        if (cameraFollow != null) return;

        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            cameraFollow = mainCamera.GetComponent<PlayerCameraFollow>();
            if (cameraFollow == null)
            {
                cameraFollow = mainCamera.gameObject.AddComponent<PlayerCameraFollow>();
            }
        }
        else
        {
            GameObject cameraObj = new GameObject("PlayerCamera");
            Camera cam = cameraObj.AddComponent<Camera>();
            cameraFollow = cameraObj.AddComponent<PlayerCameraFollow>();
            cam.tag = "MainCamera";
        }

        cameraFollow.offset = new Vector3(0, 0, -15);
        cameraFollow.smoothSpeed = 0.1f;
    }

    public void AddRandomBox()
    {
        world.AddRandomBox(new Vector2(minX, maxX), new Vector2(minY, maxY), constantZPosition);
    }
}