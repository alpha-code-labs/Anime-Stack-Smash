using UnityEngine;
using UnityEditor;
using System.IO;

public class LevelContainerGenerator : EditorWindow
{
    [Header("Level Configuration")]
    public int numberOfLevels = 200;
    public string levelPrefix = "Level_";
    public bool createSubFolders = true;
    public bool organizeInGroups = true;
    public int levelsPerGroup = 10;

    [Header("Container Structure")]
    public bool createEnvironmentContainer = true;
    public bool createEnemiesContainer = true;
    public bool createCollectiblesContainer = true;
    public bool createTriggersContainer = true;
    public bool createPropsContainer = true;

    private Vector2 scrollPosition;

    [MenuItem("Tools/Level Management/Container Generator")]
    public static void ShowWindow()
    {
        EditorWindow.GetWindow(typeof(LevelContainerGenerator), false, "Level Container Generator");
    }

    private void OnGUI()
    {
        scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);

        GUILayout.Label("Level Container Generator", EditorStyles.boldLabel);
        GUILayout.Space(10);

        // Basic Configuration
        GUILayout.Label("Basic Configuration", EditorStyles.boldLabel);
        numberOfLevels = EditorGUILayout.IntField("Number of Levels", numberOfLevels);
        levelPrefix = EditorGUILayout.TextField("Level Prefix", levelPrefix);

        GUILayout.Space(10);

        // Organization Options
        GUILayout.Label("Organization", EditorStyles.boldLabel);
        organizeInGroups = EditorGUILayout.Toggle("Organize in Groups", organizeInGroups);
        if (organizeInGroups)
        {
            levelsPerGroup = EditorGUILayout.IntField("Levels per Group", levelsPerGroup);
        }

        GUILayout.Space(10);

        // Container Structure
        GUILayout.Label("Sub-Containers", EditorStyles.boldLabel);
        createEnvironmentContainer = EditorGUILayout.Toggle("Environment Container", createEnvironmentContainer);
        createEnemiesContainer = EditorGUILayout.Toggle("Enemies Container", createEnemiesContainer);
        createCollectiblesContainer = EditorGUILayout.Toggle("Collectibles Container", createCollectiblesContainer);
        createTriggersContainer = EditorGUILayout.Toggle("Triggers Container", createTriggersContainer);
        createPropsContainer = EditorGUILayout.Toggle("Props Container", createPropsContainer);

        GUILayout.Space(20);

        // Buttons
        if (GUILayout.Button("Generate Level Containers", GUILayout.Height(30)))
        {
            GenerateContainers();
        }

        GUILayout.Space(10);

        if (GUILayout.Button("Clear All Level Containers", GUILayout.Height(25)))
        {
            if (EditorUtility.DisplayDialog("Clear Containers",
                "Are you sure you want to delete all level containers? This cannot be undone.",
                "Yes", "Cancel"))
            {
                ClearContainers();
            }
        }

        GUILayout.Space(10);

        if (GUILayout.Button("Generate LevelData Array Code", GUILayout.Height(25)))
        {
            GenerateLevelDataCode();
        }

        EditorGUILayout.EndScrollView();
    }

    private void GenerateContainers()
    {
        // Find or create main Levels parent
        GameObject levelsParent = GameObject.Find("Levels");
        if (levelsParent == null)
        {
            levelsParent = new GameObject("Levels");
        }

        for (int i = 0; i < numberOfLevels; i++)
        {
            int levelNumber = i + 1;
            string levelName = levelPrefix + levelNumber.ToString("000");

            GameObject groupParent = levelsParent;

            // Create group containers if organizing in groups
            if (organizeInGroups)
            {
                int groupNumber = (i / levelsPerGroup) + 1;
                int startLevel = ((groupNumber - 1) * levelsPerGroup) + 1;
                int endLevel = Mathf.Min(groupNumber * levelsPerGroup, numberOfLevels);
                string groupName = $"Group_{groupNumber} (Levels {startLevel}-{endLevel})";

                Transform existingGroup = levelsParent.transform.Find(groupName);
                if (existingGroup == null)
                {
                    GameObject group = new GameObject(groupName);
                    group.transform.SetParent(levelsParent.transform);
                    groupParent = group;
                }
                else
                {
                    groupParent = existingGroup.gameObject;
                }
            }

            // Create level container
            GameObject levelContainer = new GameObject(levelName);
            levelContainer.transform.SetParent(groupParent.transform);

            // Add LevelContainer component
            LevelContainer levelComp = levelContainer.AddComponent<LevelContainer>();
            levelComp.levelIndex = i;
            levelComp.levelName = levelName;

            // Create sub-containers
            CreateSubContainers(levelContainer);
        }

        Debug.Log($"Generated {numberOfLevels} level containers!");
        EditorUtility.SetDirty(levelsParent);
    }

    private void CreateSubContainers(GameObject parent)
    {
        if (createEnvironmentContainer)
            CreateSubContainer(parent, "Environment");

        if (createEnemiesContainer)
            CreateSubContainer(parent, "Enemies");

        if (createCollectiblesContainer)
            CreateSubContainer(parent, "Collectibles");

        if (createTriggersContainer)
            CreateSubContainer(parent, "Triggers");

        if (createPropsContainer)
            CreateSubContainer(parent, "Props");
    }

    private void CreateSubContainer(GameObject parent, string containerName)
    {
        GameObject container = new GameObject(containerName);
        container.transform.SetParent(parent.transform);
    }

    private void ClearContainers()
    {
        GameObject levelsParent = GameObject.Find("Levels");
        if (levelsParent != null)
        {
            DestroyImmediate(levelsParent);
            Debug.Log("Cleared all level containers!");
        }
    }

    private void GenerateLevelDataCode()
    {
        string code = GenerateLevelManagerSetupCode();

        // Copy to clipboard
        EditorGUIUtility.systemCopyBuffer = code;

        // Save to file
        string path = EditorUtility.SaveFilePanel("Save Level Data Code", Application.dataPath, "LevelDataSetup", "cs");
        if (!string.IsNullOrEmpty(path))
        {
            File.WriteAllText(path, code);
            AssetDatabase.Refresh();
        }

        Debug.Log("Level data code generated and copied to clipboard!");
    }

    private string GenerateLevelManagerSetupCode()
    {
        System.Text.StringBuilder code = new System.Text.StringBuilder();

        code.AppendLine("// Auto-generated Level Data Setup");
        code.AppendLine("// Paste this into your LevelManager setup method");
        code.AppendLine();
        code.AppendLine("public void SetupLevelData()");
        code.AppendLine("{");
        code.AppendLine($"    levels = new LevelData[{numberOfLevels}];");
        code.AppendLine();

        for (int i = 0; i < numberOfLevels; i++)
        {
            int levelNumber = i + 1;
            string levelName = levelPrefix + levelNumber.ToString("000");

            code.AppendLine($"    // Level {levelNumber}");
            code.AppendLine($"    levels[{i}] = new LevelData();");
            code.AppendLine($"    levels[{i}].levelNumber = {levelNumber};");
            code.AppendLine($"    levels[{i}].levelName = \"{levelName}\";");
            code.AppendLine($"    levels[{i}].playerStartPosition = Vector3.zero;");
            code.AppendLine($"    levels[{i}].cameraStartPosition = new Vector3(0, 5, -10);");
            code.AppendLine($"    levels[{i}].isUnlocked = {(i == 0 ? "true" : "false")};");
            code.AppendLine();

            // Add container references
            code.AppendLine($"    // Find level container objects");
            code.AppendLine($"    GameObject level{levelNumber}Container = GameObject.Find(\"Levels/{levelName}\");");
            code.AppendLine($"    if (level{levelNumber}Container != null)");
            code.AppendLine($"    {{");
            code.AppendLine($"        levels[{i}].objectsToActivate = new GameObject[] {{ level{levelNumber}Container }};");
            code.AppendLine($"    }}");
            code.AppendLine();
        }

        code.AppendLine("}");

        return code.ToString();
    }
}

// Component to attach to level containers
[System.Serializable]
public class LevelContainer : MonoBehaviour
{
    public int levelIndex;
    public string levelName;
    public bool isSetup = false;

    [Header("Quick Setup")]
    public Transform playerSpawnPoint;
    public Transform cameraPoint;
    public AudioClip backgroundMusic;
    public Material skyboxMaterial;

    private void OnValidate()
    {
        // Auto-setup when component is added
        if (!isSetup)
        {
            SetupContainer();
        }
    }

    private void SetupContainer()
    {
        // Create spawn point if it doesn't exist
        if (playerSpawnPoint == null)
        {
            GameObject spawnPoint = new GameObject("PlayerSpawn");
            spawnPoint.transform.SetParent(transform);
            playerSpawnPoint = spawnPoint.transform;
        }

        // Create camera point if it doesn't exist
        if (cameraPoint == null)
        {
            GameObject camPoint = new GameObject("CameraPoint");
            camPoint.transform.SetParent(transform);
            camPoint.transform.position = new Vector3(0, 5, -10);
            cameraPoint = camPoint.transform;
        }

        isSetup = true;
    }

    public Vector3 GetPlayerSpawnPosition()
    {
        return playerSpawnPoint != null ? playerSpawnPoint.position : Vector3.zero;
    }

    public Vector3 GetCameraPosition()
    {
        return cameraPoint != null ? cameraPoint.position : new Vector3(0, 5, -10);
    }
}