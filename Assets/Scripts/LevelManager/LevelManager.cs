using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DynamicLevelData
{
    [Header("Basic Level Info")]
    public int levelNumber;
    public string levelName;

    [Header("Ball Settings")]
    public Color ballColor = Color.white;
    public float ballSize = 1f;

    [Header("Platform Settings")]
    public int totalPlatforms = 8;
    public float platformSpacing = 2f;
    public float platformRotationSpeed = 50f;
    public int safePlatforms = 3; // Platforms without colored sections

    [Header("Difficulty Settings")]
    public int coloredSections = 4; // Sections that break the ball
    public bool hasMovingPlatforms = false;
    public float movingSpeed = 2f;
    public bool hasPowerUps = false;

    [Header("Colors")]
    public Color[] dangerousColors = { Color.red, Color.blue, Color.green, Color.yellow };
}

public class LevelManager : MonoBehaviour
{
    public static LevelManager instance;

    [Header("Level Prefabs Array")]
    [Tooltip("Drag your LevelScene prefabs here. The script will cycle through these.")]
    public GameObject[] levelScenePrefabs; // Array of your LevelScene prefabs

    [Header("Fallback Prefabs (Only if needed)")]
    [Tooltip("These are used ONLY if no level prefabs are assigned")]
    public GameObject ballPrefab;
    public GameObject platformPrefab;
    public GameObject finishPlanePrefab;

    // Current level state
    private DynamicLevelData currentLevelData;
    private GameObject currentLevelInstance; // The instantiated level scene
    private bool isLevelActive = false;

    // Auto-found references from the spawned level
    private Transform ballSpawnPoint;
    private Camera gameCamera;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // Use GameManager's current level instead of PlayerPrefs
        int levelToLoad = GameManager.instance.currentLevel;

        // Only load if it's a dynamic level (51+)
        if (levelToLoad >= 51)
        {
            LoadLevel(levelToLoad);
        }
        else
        {
            Debug.LogWarning($"LevelManager loaded but current level is {levelToLoad}. This should only handle levels 51+");
        }
    }

    /// <summary>
    /// Main method to load any level 51+
    /// </summary>
    public void LoadLevel(int levelNumber)
    {
        if (levelNumber < 51)
        {
            Debug.LogWarning("LevelManager only handles levels 51+. Use scene loading for levels 1-50.");
            return;
        }

        StartCoroutine(LoadLevelCoroutine(levelNumber));
    }

    IEnumerator LoadLevelCoroutine(int levelNumber)
    {
        // Clear previous level
        ClearCurrentLevel();

        // Generate level data for dynamic difficulty
        currentLevelData = GenerateLevelData(levelNumber);

        // Wait a frame for cleanup
        yield return null;

        // Choose which level prefab to use
        GameObject levelPrefabToUse = ChooseLevelPrefab(levelNumber);

        if (levelPrefabToUse != null)
        {
            // Method 1: Use prefab system (recommended)
            currentLevelInstance = Instantiate(levelPrefabToUse, Vector3.zero, Quaternion.identity);
            yield return StartCoroutine(SetupInstantiatedLevel());
        }
        else
        {
            // Method 2: Fallback to procedural generation
            Debug.LogWarning("No level prefabs found. Using procedural generation.");
            yield return StartCoroutine(CreateProceduralLevel());
        }

        // Setup camera
        PositionCamera();

        // Activate level
        isLevelActive = true;

        // Update UI
        UpdateLevelUI();

        Debug.Log($"Level {levelNumber} loaded successfully!");
    }

    /// <summary>
    /// Choose which level prefab to use based on level number
    /// </summary>
    GameObject ChooseLevelPrefab(int levelNumber)
    {
        if (levelScenePrefabs == null || levelScenePrefabs.Length == 0)
        {
            Debug.LogWarning("No level scene prefabs assigned! Add prefabs to the array or use fallback prefabs.");
            return null;
        }

        // Strategy 1: Cycle through available prefabs (currently active)
        int prefabIndex = (levelNumber - 51) % levelScenePrefabs.Length;

        // Strategy 2: Different prefabs for different difficulty tiers (uncomment to use)
        // int difficultyTier = (levelNumber - 51) / 10;
        // int prefabIndex = Mathf.Min(difficultyTier, levelScenePrefabs.Length - 1);

        // Strategy 3: Random selection (uncomment to use)
        // int prefabIndex = Random.Range(0, levelScenePrefabs.Length);

        return levelScenePrefabs[prefabIndex];
    }

    /// <summary>
    /// Setup the instantiated level with dynamic properties
    /// </summary>
    IEnumerator SetupInstantiatedLevel()
    {
        if (currentLevelInstance == null) yield break;

        // Auto-find camera and ball spawn point from the spawned level
        FindLevelReferences();

        // Find and setup ball
        SetupBallInLevel();

        // Find and setup platforms
        yield return StartCoroutine(SetupPlatformsInLevel());

        // Find and setup finish plane
        SetupFinishPlaneInLevel();

        Debug.Log("Level setup completed with prefab!");
    }

    void FindLevelReferences()
    {
        // Find camera in the spawned level
        Camera foundCamera = currentLevelInstance.GetComponentInChildren<Camera>();
        if (foundCamera != null)
        {
            gameCamera = foundCamera;
        }
        else
        {
            // Use main camera as fallback
            gameCamera = Camera.main;
        }

        // Find ball spawn point (ball's current position)
        Transform ballTransform = FindDeepChild(currentLevelInstance.transform, "Ball");
        if (ballTransform != null)
        {
            ballSpawnPoint = ballTransform;
        }
    }

    void SetupBallInLevel()
    {
        // Find ball in the instantiated level (looks for GameObject named "Ball")
        Transform ballTransform = FindDeepChild(currentLevelInstance.transform, "Ball");
        if (ballTransform != null)
        {
            GameObject ball = ballTransform.gameObject;

            // Set ball properties based on level data
            Renderer ballRenderer = ball.GetComponent<Renderer>();
            if (ballRenderer != null)
            {
                ballRenderer.material.color = currentLevelData.ballColor;
            }

            // Scale ball if needed
            ball.transform.localScale = Vector3.one * currentLevelData.ballSize;

            // Set ball spawn point reference
            ballSpawnPoint = ballTransform;
        }
        else
        {
            Debug.LogWarning("Ball not found in level prefab! Make sure you have a GameObject named 'Ball'");
        }
    }

    IEnumerator SetupPlatformsInLevel()
    {
        // Find all platforms with RotateShape components in the level
        RotateShape[] rotateShapes = currentLevelInstance.GetComponentsInChildren<RotateShape>();
        List<GameObject> platforms = new List<GameObject>();

        foreach (RotateShape rotateShape in rotateShapes)
        {
            platforms.Add(rotateShape.gameObject);
        }

        if (platforms.Count == 0)
        {
            Debug.LogWarning("No platforms with RotateShape found in level prefab!");
            yield break;
        }

        // Determine which platforms should be safe
        List<int> safePlatformIndices = GenerateSafePlatformIndices(platforms.Count);

        // Setup each platform with dynamic properties
        for (int i = 0; i < platforms.Count; i++)
        {
            SetupPlatformFromPrefab(platforms[i], i, safePlatformIndices.Contains(i));
            yield return new WaitForSeconds(0.02f); // Small delay for smooth setup
        }
    }

    void SetupPlatformFromPrefab(GameObject platform, int index, bool isSafePlatform)
    {
        // Setup rotation using your existing RotateShape component
        RotateShape rotateShape = platform.GetComponent<RotateShape>();
        if (rotateShape != null)
        {
            rotateShape.rotationSpeed = currentLevelData.platformRotationSpeed;
            rotateShape.useRandomDirection = true; // Random rotation direction
        }

        // Only add PlatformController if we need advanced features
        PlatformController platformController = null;
        bool needsAdvancedFeatures = currentLevelData.hasMovingPlatforms || currentLevelData.hasPowerUps;

        if (needsAdvancedFeatures)
        {
            platformController = platform.GetComponent<PlatformController>();
            if (platformController == null)
            {
                platformController = platform.AddComponent<PlatformController>();
            }

            // Set moving behavior for advanced levels
            //if (currentLevelData.hasMovingPlatforms && Random.Range(0f, 1f) < 0.25f) // 25% chance
            //{
            //    platformController.EnableMovement(currentLevelData.movingSpeed);
            //}

            //// Add power-ups for high levels
            //if (currentLevelData.hasPowerUps && Random.Range(0f, 1f) < 0.15f) // 15% chance
            //{
            //    platformController.AddPowerUp();
            //}
        }

        // Set platform colors/materials using your existing system
        if (isSafePlatform)
        {
            SetupSafePlatformFromPrefab(platform);
        }
        else
        {
            SetupDangerousPlatformFromPrefab(platform);
        }
    }

    void SetupSafePlatformFromPrefab(GameObject platform)
    {
        // Find all PlatformUpMover components (your existing system)
        PlatformUpMover[] parts = platform.GetComponentsInChildren<PlatformUpMover>();

        foreach (PlatformUpMover part in parts)
        {
            Renderer renderer = part.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material.color = Color.white; // Safe color
                part.gameObject.tag = "SafePlatform";
            }
        }
    }

    void SetupDangerousPlatformFromPrefab(GameObject platform)
    {
        // Find all PlatformUpMover components
        PlatformUpMover[] parts = platform.GetComponentsInChildren<PlatformUpMover>();

        if (parts.Length == 0) return;

        // Calculate how many parts should be dangerous
        int dangerousPartCount = Mathf.Min(currentLevelData.coloredSections, parts.Length - 1);

        // Randomly select which parts are dangerous
        List<int> dangerousIndices = new List<int>();
        while (dangerousIndices.Count < dangerousPartCount)
        {
            int randomIndex = Random.Range(0, parts.Length);
            if (!dangerousIndices.Contains(randomIndex))
            {
                dangerousIndices.Add(randomIndex);
            }
        }

        // Apply colors to parts
        Color dangerColor = currentLevelData.dangerousColors[Random.Range(0, currentLevelData.dangerousColors.Length)];

        for (int i = 0; i < parts.Length; i++)
        {
            Renderer renderer = parts[i].GetComponent<Renderer>();
            if (renderer != null)
            {
                if (dangerousIndices.Contains(i))
                {
                    renderer.material.color = dangerColor;
                    parts[i].gameObject.tag = "DangerousPlatform";
                }
                else
                {
                    renderer.material.color = Color.white;
                    parts[i].gameObject.tag = "SafePlatform";
                }
            }
        }
    }

    void SetupFinishPlaneInLevel()
    {
        // Find finish plane in the instantiated level (looks for GameObject named "Plane")
        Transform planeTransform = FindDeepChild(currentLevelInstance.transform, "Plane");
        if (planeTransform != null)
        {
            // Ensure it has the Plane script
            if (planeTransform.GetComponent<Plane>() == null)
            {
                planeTransform.gameObject.AddComponent<Plane>();
            }
        }
        else
        {
            Debug.LogWarning("Plane not found in level prefab! Make sure you have a GameObject named 'Plane'");
        }
    }

    /// <summary>
    /// Find child by name recursively (searches deep in hierarchy)
    /// </summary>
    Transform FindDeepChild(Transform parent, string name)
    {
        foreach (Transform child in parent)
        {
            if (child.name == name)
                return child;

            Transform result = FindDeepChild(child, name);
            if (result != null)
                return result;
        }
        return null;
    }

    IEnumerator CreateProceduralLevel()
    {
        // Only use this if no prefabs are available
        if (ballPrefab == null || platformPrefab == null || finishPlanePrefab == null)
        {
            Debug.LogError("No level prefabs AND no fallback prefabs assigned! Please assign either level prefabs or fallback prefabs.");
            yield break;
        }

        // Create a temporary spawn point if needed
        if (ballSpawnPoint == null)
        {
            GameObject tempSpawn = new GameObject("TempBallSpawn");
            tempSpawn.transform.position = new Vector3(0, 5, 0);
            ballSpawnPoint = tempSpawn.transform;
        }

        CreateBall();
        yield return StartCoroutine(CreatePlatformsProcedural());
        CreateFinishPlane();
    }

    void CreateBall()
    {
        if (ballPrefab == null || ballSpawnPoint == null) return;

        GameObject currentBall = Instantiate(ballPrefab, ballSpawnPoint.position, Quaternion.identity);

        Renderer ballRenderer = currentBall.GetComponent<Renderer>();
        if (ballRenderer != null)
        {
            ballRenderer.material.color = currentLevelData.ballColor;
        }

        currentBall.transform.localScale = Vector3.one * currentLevelData.ballSize;

        if (currentBall.GetComponent<BallController>() == null)
        {
            Debug.LogWarning("Ball prefab should have BallController component!");
        }
    }

    IEnumerator CreatePlatformsProcedural()
    {
        if (platformPrefab == null) yield break;

        float startY = ballSpawnPoint.position.y - 4f;
        List<int> safePlatformIndices = GenerateSafePlatformIndices(currentLevelData.totalPlatforms);

        for (int i = 0; i < currentLevelData.totalPlatforms; i++)
        {
            Vector3 platformPos = new Vector3(0, startY - (i * currentLevelData.platformSpacing), 0);
            GameObject platform = Instantiate(platformPrefab, platformPos, Quaternion.identity);

            SetupPlatformFromPrefab(platform, i, safePlatformIndices.Contains(i));
            yield return new WaitForSeconds(0.05f);
        }
    }

    void CreateFinishPlane()
    {
        if (finishPlanePrefab == null) return;

        float finishY = ballSpawnPoint.position.y - ((currentLevelData.totalPlatforms + 1) * currentLevelData.platformSpacing);
        Vector3 finishPos = new Vector3(0, finishY, 0);

        GameObject currentFinishPlane = Instantiate(finishPlanePrefab, finishPos, Quaternion.identity);

        if (currentFinishPlane.GetComponent<Plane>() == null)
        {
            currentFinishPlane.AddComponent<Plane>();
        }
    }

    List<int> GenerateSafePlatformIndices(int totalPlatformCount)
    {
        List<int> safeIndices = new List<int>();

        int safePlatformCount = Mathf.Min(currentLevelData.safePlatforms, totalPlatformCount);

        while (safeIndices.Count < safePlatformCount)
        {
            int randomIndex = Random.Range(0, totalPlatformCount);
            if (!safeIndices.Contains(randomIndex))
            {
                safeIndices.Add(randomIndex);
            }
        }

        return safeIndices;
    }

    /// <summary>
    /// Generate level data based on level number
    /// This creates procedural difficulty scaling
    /// </summary>
    DynamicLevelData GenerateLevelData(int levelNumber)
    {
        DynamicLevelData data = new DynamicLevelData();

        data.levelNumber = levelNumber;
        data.levelName = $"Level {levelNumber}";

        // Progressive difficulty scaling
        int difficultyTier = (levelNumber - 51) / 10; // Every 10 levels = new tier

        // Ball settings
        data.ballColor = GetBallColorForLevel(levelNumber);
        data.ballSize = 1f;

        // Platform settings (these affect procedural generation and dynamic behavior)
        data.totalPlatforms = Mathf.Min(8 + difficultyTier, 15);
        data.platformSpacing = Mathf.Max(2.5f - (difficultyTier * 0.1f), 1.8f);

        // Rotation speed increases
        data.platformRotationSpeed = 40f + (difficultyTier * 10f);

        // Safe platforms decrease as difficulty increases
        data.safePlatforms = Mathf.Max(3 - (difficultyTier / 2), 1);

        // Colored sections increase
        data.coloredSections = Mathf.Min(3 + difficultyTier, 6);

        // Moving platforms after level 60
        data.hasMovingPlatforms = levelNumber >= 60;
        data.movingSpeed = 1f + (difficultyTier * 0.3f);

        // Power-ups after level 70
        data.hasPowerUps = levelNumber >= 70;

        return data;
    }

    Color GetBallColorForLevel(int levelNumber)
    {
        Color[] ballColors = {
            Color.white, Color.cyan, Color.yellow,
            Color.green, Color.magenta, new Color(1f, 0.5f, 0f) // Orange
        };

        return ballColors[(levelNumber - 51) / 5 % ballColors.Length];
    }

    void PositionCamera()
    {
        if (gameCamera == null) return;

        // Calculate optimal camera position based on level content
        float levelHeight = currentLevelData.totalPlatforms * currentLevelData.platformSpacing;
        float cameraY = ballSpawnPoint.position.y - (levelHeight * 0.4f);

        Vector3 newPos = gameCamera.transform.position;
        newPos.y = cameraY;
        gameCamera.transform.position = newPos;
    }

    void UpdateLevelUI()
    {
        if (UIManager.instance != null)
        {
            Debug.Log($"UI Updated for Level {currentLevelData.levelNumber}");
        }
    }

    /// <summary>
    /// Clear all current level objects
    /// </summary>
    void ClearCurrentLevel()
    {
        isLevelActive = false;

        // Destroy the entire level instance
        if (currentLevelInstance != null)
        {
            DestroyImmediate(currentLevelInstance);
            currentLevelInstance = null;
        }

        // Reset references
        ballSpawnPoint = null;
        gameCamera = null;
    }

    void ClearContainer(Transform container)
    {
        if (container == null) return;

        for (int i = container.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(container.GetChild(i).gameObject);
        }
    }

    /// <summary>
    /// Called when level is completed
    /// </summary>
    public void CompleteCurrentLevel()
    {
        if (!isLevelActive) return;

        isLevelActive = false;

        // Update GameManager
        GameManager.instance.CompleteLevel();

        // Show success UI
        if (UIManager.instance != null)
        {
            UIManager.instance.UpdateSuccessPanel();
        }

        Debug.Log($"Level {currentLevelData.levelNumber} completed!");
    }

    /// <summary>
    /// Load next level in the same scene
    /// </summary>
    public void LoadNextLevel()
    {
        int nextLevel = GameManager.instance.currentLevel;
        LoadLevel(nextLevel);
    }

    /// <summary>
    /// Restart current level
    /// </summary>
    public void RestartCurrentLevel()
    {
        if (currentLevelData != null)
        {
            LoadLevel(currentLevelData.levelNumber);
        }
    }

    /// <summary>
    /// Get current level info
    /// </summary>
    public DynamicLevelData GetCurrentLevelData()
    {
        return currentLevelData;
    }

    public bool IsLevelActive()
    {
        return isLevelActive;
    }
}