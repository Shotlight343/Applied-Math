using UnityEngine;

public class EnhancedMeshGenerator : MonoBehaviour
{
    [Header("Rendering")]
    public Material material;
    public Material fireballMaterial;
    public Material enemyMaterial;
    public Material spikeMaterial;
    public int instanceCount = 100;
    public float width = 1f;
    public float height = 1f;
    public float depth = 1f;

    [Header("Player")]
    public float movementSpeed = 5f;
    public float gravity = 9.8f;

    [Header("Camera")]
    public PlayerCameraFollow cameraFollow;

    [Header("World Layout")]
    [Tooltip("Player, ground, and random boxes all share this Z so the scene stays on one plane.")]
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
    public int spikeCount = 6;

    private BoxWorld world;
    private PlayerController player;
    private FireballLauncher fireballs;
    private EnemyPatrol enemies;
    private InstancedBoxRenderer boxRenderer;
    private InstancedBoxRenderer fireballRenderer;
    private InstancedBoxRenderer enemyRenderer;
  
    private SpikeField spikes;
    private InstancedBoxRenderer spikeRenderer;
    private FireballPickup fireballPickup;

    void Start()
    {
        SetupCamera();

        Mesh mesh = CubeMeshBuilder.Build(width, height, depth);
        Mesh spikeMesh = SpikeMeshBuilder.Build(width, height, depth);

        boxRenderer = new InstancedBoxRenderer(mesh, material);
        fireballRenderer = new InstancedBoxRenderer(mesh, fireballMaterial != null ? fireballMaterial : material);
        enemyRenderer = new InstancedBoxRenderer(mesh, enemyMaterial != null ? enemyMaterial : material);
        spikeRenderer = new InstancedBoxRenderer(spikeMesh, spikeMaterial != null ? spikeMaterial : material);

        BuildLevel();
    }

    void Update()
    {
        player.Tick(Time.deltaTime);
        fireballs.Tick(Time.deltaTime, player.Position, player.Facing, enemies);
        enemies.Tick(Time.deltaTime, spikes);

        Vector3 playerSize = new Vector3(width, height, depth);
        if (enemies.HitsPlayer(player.Position, playerSize) || spikes.HitsPlayer(player.Position, playerSize))
        {
            BuildLevel();
            return;
        }

        if (fireballPickup.Tick(player.Position, playerSize))
        {
            fireballs.Enabled = true;
        }

        boxRenderer.Render(world.Matrices);
        fireballRenderer.Render(fireballs.Matrices);
        fireballRenderer.Render(fireballPickup.Matrices);
        enemyRenderer.Render(enemies.Matrices);
        spikeRenderer.Render(spikes.Matrices);
    }
    private void BuildLevel()
    {
        CollisionManager.Instance.Clear();

        world = new BoxWorld(width, height, depth);

        Vector3 playerStart = new Vector3(0, 10, constantZPosition);
        world.CreatePlayer(playerStart);
        world.CreateGround(new Vector3(0, groundY, constantZPosition), groundWidth, groundDepth);
        world.SpawnRandomBoxes(instanceCount - 2, new Vector2(minX, maxX), new Vector2(minY, maxY), constantZPosition);

        player = new PlayerController(world, cameraFollow, playerStart, movementSpeed, gravity);
        fireballs = new FireballLauncher(world.PlayerId, new Vector3(width, height, depth));

        float groundTop = groundY + height * 0.5f;

        spikes = new SpikeField(world.PlayerId, new Vector3(width, height, depth));
        for (int i = 0; i < spikeCount; i++)
        {
            spikes.TrySpawn(minX, maxX, groundTop, constantZPosition, playerStart.x, 6f);
        }

        enemies = new EnemyPatrol(world.PlayerId, new Vector3(width, height, depth));
        for (int i = 0; i < enemyCount; i++)
        {
            enemies.TrySpawn(minX, maxX, groundTop, constantZPosition, enemyPatrolRange, playerStart.x, 4f, spikes);
        }

        fireballPickup = new FireballPickup(world.PlayerId, new Vector3(width, height, depth));
        fireballPickup.TrySpawn(minX, maxX, groundTop, constantZPosition, playerStart.x, spikes, enemies);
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