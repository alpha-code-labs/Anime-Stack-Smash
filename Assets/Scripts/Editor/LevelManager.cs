using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class LevelData
{
    public int levelNumber;
    public string levelName;
    public Vector3 playerStartPosition;
    public Vector3 cameraStartPosition;
    public GameObject[] objectsToActivate;
    public GameObject[] objectsToDeactivate;
    public Material skyboxMaterial;
    public AudioClip backgroundMusic;
    public Color ambientLight;
    public float levelTimer;
    public bool isUnlocked;
    public bool isCompleted;
    public int starsEarned;
}

public class LevelManager : MonoBehaviour
{
    [Header("Level Configuration")]
    public LevelData[] levels;
    public int currentLevelIndex = 0;

    [Header("Game Objects")]
    public Transform player;
    public Camera mainCamera;
    public AudioSource musicSource;

    [Header("UI References")]
    public GameObject levelCompleteUI;
    public GameObject gameOverUI;
    public GameObject pauseMenuUI;

    // Persistence
    private GameData gameData;
    private string saveFileName = "gamedata.json";

    // Events
    public System.Action<int> OnLevelStart;
    public System.Action<int> OnLevelComplete;
    public System.Action<int> OnLevelFailed;

    private void Start()
    {
        LoadGameData();
        LoadLevel(currentLevelIndex);
    }

    public void LoadLevel(int levelIndex)
    {
        if (levelIndex < 0 || levelIndex >= levels.Length) return;

        // Deactivate current level objects
        if (currentLevelIndex >= 0 && currentLevelIndex < levels.Length)
        {
            DeactivateLevelObjects(currentLevelIndex);
        }

        currentLevelIndex = levelIndex;
        LevelData level = levels[levelIndex];

        // Activate new level objects
        ActivateLevelObjects(levelIndex);

        // Set player position
        if (player != null)
        {
            player.position = level.playerStartPosition;
        }

        // Set camera position
        if (mainCamera != null)
        {
            mainCamera.transform.position = level.cameraStartPosition;
        }

        // Set environment
        SetEnvironment(level);

        // Play background music
        PlayBackgroundMusic(level.backgroundMusic);

        // Invoke event
        OnLevelStart?.Invoke(levelIndex);

        Debug.Log($"Loaded Level {levelIndex + 1}: {level.levelName}");
    }

    private void ActivateLevelObjects(int levelIndex)
    {
        LevelData level = levels[levelIndex];

        // Activate level-specific objects
        foreach (GameObject obj in level.objectsToActivate)
        {
            if (obj != null) obj.SetActive(true);
        }

        // Deactivate objects that shouldn't be in this level
        foreach (GameObject obj in level.objectsToDeactivate)
        {
            if (obj != null) obj.SetActive(false);
        }
    }

    private void DeactivateLevelObjects(int levelIndex)
    {
        LevelData level = levels[levelIndex];

        // Deactivate all objects from previous level
        foreach (GameObject obj in level.objectsToActivate)
        {
            if (obj != null) obj.SetActive(false);
        }
    }

    private void SetEnvironment(LevelData level)
    {
        // Set skybox
        if (level.skyboxMaterial != null)
        {
            RenderSettings.skybox = level.skyboxMaterial;
        }

        // Set ambient lighting
        RenderSettings.ambientLight = level.ambientLight;

        // Force update lighting
        DynamicGI.UpdateEnvironment();
    }

    private void PlayBackgroundMusic(AudioClip clip)
    {
        if (musicSource != null && clip != null)
        {
            musicSource.clip = clip;
            musicSource.Play();
        }
    }

    public void CompleteLevel()
    {
        LevelData currentLevel = levels[currentLevelIndex];
        currentLevel.isCompleted = true;

        // Unlock next level
        if (currentLevelIndex + 1 < levels.Length)
        {
            levels[currentLevelIndex + 1].isUnlocked = true;
        }

        SaveGameData();
        OnLevelComplete?.Invoke(currentLevelIndex);

        // Show level complete UI
        if (levelCompleteUI != null)
        {
            levelCompleteUI.SetActive(true);
        }
    }

    public void FailLevel()
    {
        OnLevelFailed?.Invoke(currentLevelIndex);

        // Show game over UI
        if (gameOverUI != null)
        {
            gameOverUI.SetActive(true);
        }
    }

    public void RestartLevel()
    {
        LoadLevel(currentLevelIndex);
    }

    public void NextLevel()
    {
        if (currentLevelIndex + 1 < levels.Length)
        {
            LoadLevel(currentLevelIndex + 1);
        }
    }

    public void PreviousLevel()
    {
        if (currentLevelIndex > 0)
        {
            LoadLevel(currentLevelIndex - 1);
        }
    }

    public void LoadSpecificLevel(int levelIndex)
    {
        if (levelIndex >= 0 && levelIndex < levels.Length && levels[levelIndex].isUnlocked)
        {
            LoadLevel(levelIndex);
        }
    }

    // Save/Load System
    public void SaveGameData()
    {
        gameData = new GameData();
        gameData.currentLevel = currentLevelIndex;
        gameData.levelProgress = new bool[levels.Length];
        gameData.levelStars = new int[levels.Length];
        gameData.levelUnlocked = new bool[levels.Length];

        for (int i = 0; i < levels.Length; i++)
        {
            gameData.levelProgress[i] = levels[i].isCompleted;
            gameData.levelStars[i] = levels[i].starsEarned;
            gameData.levelUnlocked[i] = levels[i].isUnlocked;
        }

        string json = JsonUtility.ToJson(gameData, true);
        System.IO.File.WriteAllText(Application.persistentDataPath + "/" + saveFileName, json);
    }

    public void LoadGameData()
    {
        string filePath = Application.persistentDataPath + "/" + saveFileName;

        if (System.IO.File.Exists(filePath))
        {
            string json = System.IO.File.ReadAllText(filePath);
            gameData = JsonUtility.FromJson<GameData>(json);

            currentLevelIndex = gameData.currentLevel;

            for (int i = 0; i < levels.Length && i < gameData.levelProgress.Length; i++)
            {
                levels[i].isCompleted = gameData.levelProgress[i];
                levels[i].starsEarned = gameData.levelStars[i];
                levels[i].isUnlocked = gameData.levelUnlocked[i];
            }
        }
        else
        {
            // First time playing - unlock first level
            if (levels.Length > 0)
            {
                levels[0].isUnlocked = true;
            }
        }
    }

    public void ResetAllProgress()
    {
        for (int i = 0; i < levels.Length; i++)
        {
            levels[i].isCompleted = false;
            levels[i].starsEarned = 0;
            levels[i].isUnlocked = (i == 0); // Only first level unlocked
        }

        currentLevelIndex = 0;
        SaveGameData();
        LoadLevel(0);
    }
}

[System.Serializable]
public class GameData
{
    public int currentLevel;
    public bool[] levelProgress;
    public int[] levelStars;
    public bool[] levelUnlocked;
}

// Component to mark objects as belonging to specific levels
public class LevelObject : MonoBehaviour
{
    [Header("Level Assignment")]
    public int[] belongsToLevels; // Which levels this object appears in
    public bool destroyOnLevelChange = false;
    public bool resetOnLevelRestart = true;

    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private Vector3 originalScale;

    private void Start()
    {
        // Store original transform for resetting
        originalPosition = transform.position;
        originalRotation = transform.rotation;
        originalScale = transform.localScale;
    }

    public void ResetToOriginal()
    {
        if (resetOnLevelRestart)
        {
            transform.position = originalPosition;
            transform.rotation = originalRotation;
            transform.localScale = originalScale;
        }
    }

    public bool BelongsToLevel(int levelIndex)
    {
        foreach (int level in belongsToLevels)
        {
            if (level == levelIndex) return true;
        }
        return false;
    }
}