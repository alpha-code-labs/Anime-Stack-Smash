using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    // The total coins the player has, across levels.
    public int totalCoins = 0;
    public int totaltile = 0;
    public int currentLevel = 2;

    public string userName = "guest";
    public List<Avatar> avatars = new List<Avatar>();

    [Header("Daily Task System")]
    public GameObject dailyTaskPanel;
    public Button dailyLoginTaskButton;
    public Button levelProgressTaskButton;
    public TMP_Text dailyLoginTaskText;
    public TMP_Text levelProgressTaskText;
    public Button closeDailyTaskButton;

    [Header("Daily Task Animation")]
    public GameObject coinAnimationPrefab;
    public AudioClip taskCompletedSound;
    public AudioSource audioSource;

    // Daily task tracking variables
    private bool hasClaimedDailyLoginToday = false;
    private bool hasClaimedLevelProgressToday = false;
    private int levelsUnlockedToday = 0;
    private string lastLoginDate = "";
    private string lastLevelProgressDate = "";

    // Constants for rewards
    private const int DAILY_LOGIN_REWARD = 2;
    private const int LEVEL_PROGRESS_REWARD = 5;
    private const int REQUIRED_LEVELS_FOR_TASK = 2;

    private void Awake()
    {
        // Handle singleton pattern properly
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            LoadSavedData();

            // Initialize avatars if needed
            if (avatars == null || avatars.Count == 0)
            {
                avatars = new List<Avatar>
                {
                    new() { title = "avatar", price = 0, isPurchased = true, isSelected = true },
                    new() { title = "avatar2", price = 2000, isPurchased = false, isSelected = false },
                    new() { title = "avatar3", price = 2500, isPurchased = false, isSelected = false },
                    new() { title = "avatar4", price = 3000, isPurchased = false, isSelected = false },
                        new() { title = "avatar4", price = 3000, isPurchased = false, isSelected = false },
                            new() { title = "avatar4", price = 3000, isPurchased = false, isSelected = false }
                };

                SaveCurrentData();
                DebugAvatars();
            }
        }
        else if (instance != this)
        {
            // If there's already an instance and it's not this one, destroy this duplicate
            Destroy(gameObject);
            return;
        }

        // Always try to initialize daily tasks when awake (for scene reloads)
        StartCoroutine(InitializeDailyTasksDelayed());
    }

    // Delayed initialization to ensure UI elements are ready
    IEnumerator InitializeDailyTasksDelayed()
    {
        yield return new WaitForEndOfFrame();
        InitializeDailyTasks();
    }

    void Start()
    {
        // Setup audio source if not assigned
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
     
            
    }

    // Call this method from your main menu script to reconnect UI elements
    public void RefreshUIReferences()
    {
        // Find UI elements in the current scene - UPDATE THESE NAMES TO MATCH YOUR ACTUAL GAMEOBJECTS
        if (dailyTaskPanel == null)
            dailyTaskPanel = GameObject.Find("DailyTaskPanel"); // Change this to your actual panel name

        if (dailyLoginTaskButton == null)
            dailyLoginTaskButton = GameObject.Find("DailyLoginTaskButton")?.GetComponent<Button>(); // Change this name

        if (levelProgressTaskButton == null)
            levelProgressTaskButton = GameObject.Find("LevelProgressTaskButton")?.GetComponent<Button>(); // Change this name

        if (dailyLoginTaskText == null)
            dailyLoginTaskText = GameObject.Find("DailyLoginTaskText")?.GetComponent<TMP_Text>(); // Change this name

        if (levelProgressTaskText == null)
            levelProgressTaskText = GameObject.Find("LevelProgressTaskText")?.GetComponent<TMP_Text>(); // Change this name

        if (closeDailyTaskButton == null)
            closeDailyTaskButton = GameObject.Find("CloseDailyTaskButton")?.GetComponent<Button>(); // Change this name

        // Debug what we found
        Debug.Log($"Found Daily Task Panel: {dailyTaskPanel != null}");
        Debug.Log($"Found Daily Login Button: {dailyLoginTaskButton != null}");
        Debug.Log($"Found Level Progress Button: {levelProgressTaskButton != null}");

        // Re-initialize daily tasks with new references
        InitializeDailyTasks();
    }

    #region DAILY TASK SYSTEM

    void InitializeDailyTasks()
    {
        // Check if UI elements exist in current scene
        if (dailyTaskPanel == null)
        {
            Debug.Log("Daily task UI not found in current scene");
            return;
        }

        CheckDailyTaskStatus();
        SetupDailyTaskButtons();

        // Auto-show daily task panel if any tasks are available
        if (HasAvailableTasks())
        {
            StartCoroutine(ShowDailyTaskAfterDelay());
        }
    }

    void SetupDailyTaskButtons()
    {
        // Clear existing listeners to prevent duplicates
        if (dailyLoginTaskButton != null)
        {
            dailyLoginTaskButton.onClick.RemoveAllListeners();
            dailyLoginTaskButton.onClick.AddListener(ClaimDailyLoginTask);
        }

        if (levelProgressTaskButton != null)
        {
            levelProgressTaskButton.onClick.RemoveAllListeners();
            levelProgressTaskButton.onClick.AddListener(ClaimLevelProgressTask);
        }

        if (closeDailyTaskButton != null)
        {
            closeDailyTaskButton.onClick.RemoveAllListeners();
            closeDailyTaskButton.onClick.AddListener(CloseDailyTaskPanel);
        }
    }

    void CheckDailyTaskStatus()
    {
        string today = System.DateTime.Today.ToString("yyyy-MM-dd");

        // Check daily login task
        lastLoginDate = PlayerPrefs.GetString("LastDailyLoginDate", "");
        hasClaimedDailyLoginToday = (lastLoginDate == today);

        // Check level progress task
        lastLevelProgressDate = PlayerPrefs.GetString("LastLevelProgressDate", "");
        hasClaimedLevelProgressToday = (lastLevelProgressDate == today);

        // Get today's unlocked levels count
        levelsUnlockedToday = PlayerPrefs.GetInt($"LevelsUnlockedToday_{today}", 0);

        Debug.Log($"Daily Task Status - Login: {!hasClaimedDailyLoginToday}, Progress: {!hasClaimedLevelProgressToday}, Levels Today: {levelsUnlockedToday}");
    }

    IEnumerator ShowDailyTaskAfterDelay()
    {
        yield return new WaitForSeconds(3f);
        ShowDailyTaskPanel();
    }

    public void ShowDailyTaskPanel()
    {
        // Refresh UI references in case they're null
        if (dailyTaskPanel == null)
        {
            RefreshUIReferences();
        }

        if (dailyTaskPanel == null)
        {
            Debug.LogError("Daily task panel not found! Make sure it exists in the current scene.");
            return;
        }

        CheckDailyTaskStatus();
        UpdateDailyTaskUI();

        dailyTaskPanel.SetActive(true);
        AnimateDailyTaskPanel();
    }

    void AnimateDailyTaskPanel()
    {
        if (dailyTaskPanel == null) return;

        RectTransform panelRect = dailyTaskPanel.GetComponent<RectTransform>();
        if (panelRect != null)
        {
            panelRect.localScale = Vector3.zero;
            LeanTween.scale(panelRect, Vector3.one, 0.6f).setEaseOutBack();
        }
    }

    void UpdateDailyTaskUI()
    {
        // Update Daily Login Task UI
        if (dailyLoginTaskText != null)
        {
            dailyLoginTaskText.text = "Login Daily";
        }

        if (dailyLoginTaskButton != null)
        {
            dailyLoginTaskButton.interactable = !hasClaimedDailyLoginToday;

            TMP_Text buttonText = dailyLoginTaskButton.GetComponentInChildren<TMP_Text>();
            if (buttonText != null)
            {
                buttonText.text = hasClaimedDailyLoginToday ? "Claimed" : $"Claim +{DAILY_LOGIN_REWARD} Coins";
            }

            Image buttonImage = dailyLoginTaskButton.GetComponent<Image>();
            if (buttonImage != null)
            {
                buttonImage.color = hasClaimedDailyLoginToday ? Color.gray : Color.white;
            }
        }

        // Update Level Progress Task UI
        bool canClaimLevelProgress = (levelsUnlockedToday >= REQUIRED_LEVELS_FOR_TASK) && !hasClaimedLevelProgressToday;

        if (levelProgressTaskText != null)
        {
            if (hasClaimedLevelProgressToday)
            {
                levelProgressTaskText.text = "Unlock 2 Levels";
            }
            else
            {
                levelProgressTaskText.text = $"Unlock 2 Levels ({levelsUnlockedToday}/2)";
            }
        }

        if (levelProgressTaskButton != null)
        {
            levelProgressTaskButton.interactable = canClaimLevelProgress;

            TMP_Text buttonText = levelProgressTaskButton.GetComponentInChildren<TMP_Text>();
            if (buttonText != null)
            {
                if (hasClaimedLevelProgressToday)
                {
                    buttonText.text = "Claimed";
                }
                else if (levelsUnlockedToday >= REQUIRED_LEVELS_FOR_TASK)
                {
                    buttonText.text = $"Claim +{LEVEL_PROGRESS_REWARD} Coins";
                }
                else
                {
                    buttonText.text = $"Progress: {levelsUnlockedToday}/2";
                }
            }

            Image buttonImage = levelProgressTaskButton.GetComponent<Image>();
            if (buttonImage != null)
            {
                if (hasClaimedLevelProgressToday)
                {
                    buttonImage.color = Color.gray;
                }
                else if (canClaimLevelProgress)
                {
                    buttonImage.color = Color.green;
                }
                else
                {
                    buttonImage.color = Color.white;
                }
            }
        }
    }

    // FIXED: Daily Login Task Claim Method
    public void ClaimDailyLoginTask()
    {
        if (hasClaimedDailyLoginToday)
        {
            Debug.LogWarning("Daily login task already claimed today!");
            return;
        }

        Debug.Log($"🔵 BEFORE claiming daily login - Total coins: {totalCoins}");

        // Give the reward first
        GiveTaskReward(DAILY_LOGIN_REWARD, "Daily Login");

        Debug.Log($"🟢 AFTER giving reward - Total coins: {totalCoins}");

        // Update the daily login status
        hasClaimedDailyLoginToday = true;
        string today = System.DateTime.Today.ToString("yyyy-MM-dd");
        PlayerPrefs.SetString("LastDailyLoginDate", today);

        // Save everything at once with a small delay to ensure data consistency
        StartCoroutine(SaveDataWithDelay());

        // Update UI
        UpdateDailyTaskUI();

        // Play animation
        StartCoroutine(PlayTaskCompletionAnimation(dailyLoginTaskButton, DAILY_LOGIN_REWARD));
    }

    // FIXED: Level Progress Task Claim Method
    public void ClaimLevelProgressTask()
    {
        if (hasClaimedLevelProgressToday)
        {
            Debug.LogWarning("Level progress task already claimed today!");
            return;
        }

        if (levelsUnlockedToday < REQUIRED_LEVELS_FOR_TASK)
        {
            Debug.LogWarning("Not enough levels unlocked today!");
            return;
        }

        Debug.Log($"🔵 BEFORE claiming level progress - Total coins: {totalCoins}");

        // Give the reward first
        GiveTaskReward(LEVEL_PROGRESS_REWARD, "Level Progress");

        Debug.Log($"🟢 AFTER giving reward - Total coins: {totalCoins}");

        // Update the level progress status
        hasClaimedLevelProgressToday = true;
        string today = System.DateTime.Today.ToString("yyyy-MM-dd");
        PlayerPrefs.SetString("LastLevelProgressDate", today);

        // Save everything at once with a small delay
        StartCoroutine(SaveDataWithDelay());

        // Update UI
        UpdateDailyTaskUI();

        // Play animation
        StartCoroutine(PlayTaskCompletionAnimation(levelProgressTaskButton, LEVEL_PROGRESS_REWARD));
    }

    // IMPROVED: Give Task Reward Method (no auto-save)
    void GiveTaskReward(int rewardAmount, string taskName)
    {
        AddCoins(rewardAmount);
        Debug.Log($"🎁 {taskName} task completed! +{rewardAmount} coins. New total: {totalCoins}");

        // ✅ Update the UI immediately after giving coins
        UIManager.UpdateCoinDisplayFromGameManager();

        // Don't save here - let the calling method handle it
    }

    // NEW: Save Data with Proper Timing
    IEnumerator SaveDataWithDelay()
    {
        // Small delay to ensure all operations complete
        yield return new WaitForSeconds(0.1f);

        Debug.Log($"💾 Saving data - Total coins being saved: {totalCoins}");

        // Save both systems
        SaveCurrentData();  // Your custom save system
        PlayerPrefs.Save(); // Unity's PlayerPrefs

        Debug.Log("✅ Data saved successfully!");

        // Verify the save worked
        yield return new WaitForSeconds(0.1f);
        VerifySave();
    }

    // NEW: Verify Save Method
    void VerifySave()
    {
        PlayerData loadedData = SaveSystem.LoadPlayerData();
        Debug.Log($"🔍 Verification - Loaded coins from save: {loadedData.coins}");
        Debug.Log($"🔍 Verification - Current totalCoins: {totalCoins}");

        if (loadedData.coins != totalCoins)
        {
            Debug.LogError("❌ SAVE VERIFICATION FAILED! Data not saved correctly!");
            // Force save again
            SaveCurrentData();
        }
        else
        {
            Debug.Log("✅ Save verification successful!");
        }
    }

    IEnumerator PlayTaskCompletionAnimation(Button taskButton, int rewardAmount)
    {
        if (audioSource != null && taskCompletedSound != null)
        {
            audioSource.PlayOneShot(taskCompletedSound);
        }

        if (taskButton != null)
        {
            RectTransform buttonRect = taskButton.GetComponent<RectTransform>();

            LeanTween.scale(buttonRect, Vector3.one * 1.3f, 0.2f)
                .setEaseOutQuad()
                .setOnComplete(() => {
                    LeanTween.scale(buttonRect, Vector3.one, 0.2f).setEaseInQuad();
                });
        }

        if (coinAnimationPrefab != null)
        {
            StartCoroutine(AnimateTaskCoinPrefabs(rewardAmount, taskButton.transform.position));
        }

        yield return new WaitForSeconds(1f);
    }

    IEnumerator AnimateTaskCoinPrefabs(int amount, Vector3 startPos)
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null) yield break;

        Vector3 endPos = startPos + Vector3.up * 200f;

        for (int i = 0; i < amount; i++)
        {
            if (coinAnimationPrefab != null)
            {
                GameObject flyingCoin = Instantiate(coinAnimationPrefab, canvas.transform);
                RectTransform coinRect = flyingCoin.GetComponent<RectTransform>();

                Vector3 randomOffset = new Vector3(
                    UnityEngine.Random.Range(-100f, 100f),
                    UnityEngine.Random.Range(-50f, 50f),
                    0f
                );

                coinRect.position = startPos + randomOffset;
                coinRect.localScale = Vector3.one * 0.8f;

                float delay = i * 0.15f;

                LeanTween.move(coinRect, endPos + randomOffset, 1.2f)
                    .setEaseOutQuad()
                    .setDelay(delay);

                LeanTween.rotateZ(flyingCoin, 360f * 2f, 1.2f).setDelay(delay);

                LeanTween.scale(coinRect, Vector3.one * 1.2f, 0.6f)
                    .setEaseOutQuad()
                    .setDelay(delay)
                    .setOnComplete(() => {
                        LeanTween.alpha(coinRect, 0f, 0.3f)
                            .setOnComplete(() => {
                                if (flyingCoin != null)
                                    Destroy(flyingCoin);
                            });
                    });
            }

            yield return new WaitForSeconds(0.15f);
        }
    }

    public void CloseDailyTaskPanel()
    {
        if (dailyTaskPanel != null)
        {
            RectTransform panelRect = dailyTaskPanel.GetComponent<RectTransform>();

            LeanTween.scale(panelRect, Vector3.zero, 0.4f)
                .setEaseInBack()
                .setOnComplete(() => {
                    dailyTaskPanel.SetActive(false);
                });
        }
    }

    public static void OnLevelUnlocked()
    {
        string today = System.DateTime.Today.ToString("yyyy-MM-dd");
        int currentCount = PlayerPrefs.GetInt($"LevelsUnlockedToday_{today}", 0);
        currentCount++;
        PlayerPrefs.SetInt($"LevelsUnlockedToday_{today}", currentCount);
        PlayerPrefs.Save();

        Debug.Log($"Level unlocked! Total today: {currentCount}");

        if (instance != null && instance.dailyTaskPanel != null && instance.dailyTaskPanel.activeInHierarchy)
        {
            instance.levelsUnlockedToday = currentCount;
            instance.UpdateDailyTaskUI();
        }
    }

    public bool HasAvailableTasks()
    {
        return !hasClaimedDailyLoginToday || (!hasClaimedLevelProgressToday && levelsUnlockedToday >= REQUIRED_LEVELS_FOR_TASK);
    }

    public void ShowDailyTaskManual()
    {
        CheckDailyTaskStatus();
        ShowDailyTaskPanel();
    }

    #endregion

    #region CORE GAMEMANAGER METHODS

    // IMPROVED: AddCoins method with better logging (no auto-save)
    public void AddCoins(int amount)
    {
        int oldTotal = totalCoins;
        totalCoins += amount;

        Debug.Log($"💰 Coins added: {amount} | Old total: {oldTotal} | New total: {totalCoins}");

        // Don't automatically save here to avoid conflicts
        // Let the calling method handle saving
    }

    public void AddTile(int tileAmount)
    {
        totaltile += tileAmount;
        Debug.Log("Tile break count now: " + totaltile);
        SaveCurrentData();
    }

    public void CompleteLevel()
    {
        currentLevel++;
        if (currentLevel <= 202)
        {
            SaveCurrentData();
            OnLevelUnlocked();
        }
        Debug.Log("New level unlocked: " + currentLevel);
    }

    public void ResetCoins()
    {
        totalCoins = 0;
        SaveCurrentData();
    }

    // ENHANCED: SaveCurrentData with logging
    public void SaveCurrentData()
    {
        Debug.Log($"💾 Saving player data - Coins: {totalCoins}, Level: {currentLevel}, Tiles: {totaltile}");

        PlayerData data = new PlayerData
        {
            coins = totalCoins,
            tileBreakCount = totaltile,
            level = currentLevel,
            avatars = avatars,
            userName = userName
        };

        try
        {
            SaveSystem.SavePlayerData(data);
            Debug.Log("✅ Player data saved successfully via SaveSystem");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"❌ Failed to save player data: {e.Message}");
        }
    }

    // ENHANCED: LoadSavedData with logging
    public void LoadSavedData()
    {
        try
        {
            PlayerData data = SaveSystem.LoadPlayerData();

            Debug.Log($"📂 Loading player data - Coins: {data.coins}, Level: {data.level}, Tiles: {data.tileBreakCount}");

            totalCoins = data.coins;
            totaltile = data.tileBreakCount;
            currentLevel = data.level;
            userName = data.userName;
            avatars = data.avatars ?? new List<Avatar>();

            Debug.Log($"✅ Player data loaded successfully - Current coins: {totalCoins}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"❌ Failed to load player data: {e.Message}");

            // Initialize with default values if loading fails
            totalCoins = 0;
            totaltile = 0;
            currentLevel = 2;
            userName = "guest";
            avatars = new List<Avatar>();
        }
    }

    public void UpdateName(string newName)
    {
        PlayerData data = SaveSystem.LoadPlayerData();
        data.userName = newName;
        Debug.Log("New username: " + userName);
        SaveSystem.SavePlayerData(data);
    }

    public void DebugAvatars()
    {
        if (avatars == null || avatars.Count == 0)
        {
            Debug.Log("Avatars list is empty or null.");
            return;
        }

        for (int i = 0; i < avatars.Count; i++)
        {
            Avatar currentAvatar = avatars[i];
            Debug.Log(
                $"Avatar Index: {i}, Title: {currentAvatar.title}, Price: {currentAvatar.price}, " +
                $"IsPurchased: {currentAvatar.isPurchased}, IsSelected: {currentAvatar.isSelected}"
            );
        }
    }

    // NEW: Debug method to test save system manually
    [ContextMenu("Test Save System")]
    public void TestSaveSystem()
    {
        Debug.Log($"🧪 TESTING SAVE SYSTEM");
        Debug.Log($"Before test: {totalCoins} coins");

        AddCoins(100);
        Debug.Log($"After adding 100: {totalCoins} coins");

        SaveCurrentData();

        // Simulate a reload
        int tempCoins = totalCoins;
        LoadSavedData();
        Debug.Log($"After reload: {totalCoins} coins");

        if (totalCoins == tempCoins)
        {
            Debug.Log("✅ Save system test PASSED!");
        }
        else
        {
            Debug.LogError("❌ Save system test FAILED!");
        }
    }
  
    #endregion
}