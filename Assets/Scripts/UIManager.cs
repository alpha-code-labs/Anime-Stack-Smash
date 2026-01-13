using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using Unity.VisualScripting;
using System.Collections.Generic;
using System;
using UnityEngine.Networking;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;
    // Level UI references
    [Header("Level UI")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI tileBreakText;
    // Main Menu UI reference
    [Header("Main Menu UI")]
    public TextMeshProUGUI scoreTextMainmenu;

    public GameObject successPanel;
    public GameObject failedPanel;

    private int currentLevelIndex;
    private int score = 0;
    private int coins;
    private int tileBreakCount = 0;
    [SerializeField] private Successful _successfull;
    [SerializeField] private GameObject gamePlayMenu;
    [SerializeField] private Image soundButtonImage;
    [SerializeField] private Image musicButtonImage;
    [SerializeField] private Sprite[] soundSprites;
    [SerializeField] private Sprite[] musicSprites;
    [SerializeField] private TMP_Text successPanelCollectedCoins;
    [SerializeField] private TMP_Text successPanelTotalScore;
    [SerializeField] private TMP_Text successlevelText;
    [SerializeField] private TMP_Text failedPanelCollectedCoins;
    [SerializeField] private TMP_Text failedPanelTotalScore;
    [SerializeField] private TMP_Text failedlevelText;
    [SerializeField] private TMP_InputField userInputField;
    [SerializeField] private TMP_Text userName;
    [SerializeField] private GameObject[] panels;
    [SerializeField] Texture2D nativeShareArt;
    private int showLevelText;
    private bool soundFlag = true;
    private bool musicFlag = true;

    public Image[] ratings;   // Assign the UI Images in the Inspector
    public Sprite[] sprites;  // Assign 3 sprites in the Inspector

    private int currentSpriteIndex = 0;

    private List<Avatar> avatars;

    /// array of select button
    [SerializeField] private GameObject[] avatarSelectButton;

    [SerializeField] private GameObject coinWarningScreen;

    [SerializeField] private TextMeshProUGUI waitMessageText;

    [Header("Coin Animation")]
    [SerializeField] private Image coinPrefabImage;
    [SerializeField] private Transform coinCounterPosition; // Assign your top-right coin counter
    [SerializeField] private TextMeshProUGUI freeCoinsText;

    [Header("Level Tracking")]
    private int levelStartCoins = 0; // Track coins at level start
    private int coinsCollectedThisLevel = 0; // Track coins collected in this level

    // Intermediate Panel System
    [Header("Intermediate Panel System")]
    [SerializeField] private GameObject intermediatePanel; // Assign your panel in inspector
    [SerializeField] private TextMeshProUGUI panelMessageText; // Text inside the panel
    [SerializeField] private TextMeshProUGUI panelRewardText; // NEW: Second text for rewards
    [SerializeField] private string defaultPanelMessage = "Tap anywhere to continue..."; // Default message
    private int pendingNextLevelIndex = -1; // Store the next level index when panel

    [Header("3D Ball in UI")]
    [SerializeField] private GameObject ballPrefab;
    [SerializeField] private Transform ballUIParent; // Empty GameObject in your panel
    private GameObject currentUIBall;

    [Header("Manual Button Reference")]
    [SerializeField] private Button nextButton; // Drag NextButton here manually

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        currentLevelIndex = SceneManager.GetActiveScene().buildIndex;
        showLevelText = currentLevelIndex -= 1;
        Debug.Log("currentLevel" + currentLevelIndex);
    }

    // We do initialization in Start() so scene objects are ready
    private void Start()
    {
        coins = GameManager.instance.totalCoins;
        Debug.Log("Mainmenu totol coins" + coins);
        scoreTextMainmenu.text = coins.ToString();
        GameManager.instance.LoadSavedData();
        //userName.text = GameManager.instance.userName;
        levelStartCoins = GameManager.instance.totalCoins;
        coinsCollectedThisLevel = 0;
        //AvatarButtonInitialize();

        // If we're in the Main Menu, load saved data and show it
        if (SceneManager.GetActiveScene().name == "MainMenu")
        {
            GameManager.instance.LoadSavedData();
            //userName.text = GameManager.instance.userName;

            // Display the coins in the Main Menu text
            if (scoreTextMainmenu != null)
            {
                scoreTextMainmenu.text = GameManager.instance.totalCoins.ToString();
            }
        }
        else
        {
            // We might be in a "Level" scene. Load the data if not already loaded
            GameManager.instance.LoadSavedData();

            // Initialize local 'score' from GameManager
            score = GameManager.instance.totalCoins;
            tileBreakCount = GameManager.instance.totaltile;

            // Update the gameplay UI text
            if (scoreText != null)
                scoreText.text = score.ToString();
            tileBreakText.text = tileBreakCount.ToString();
        }
        successPanelCollectedCoins.text = $"+ {scoreText.text}";

        //CheckForFriendCoins();
        StartFreeCoinsAnimation();
        SetupNextButtonReference();

        if (nextButton != null)
        {
            SetupNextButtonManually();
        }
    }

    private void SetupNextButtonReference()
    {
        Debug.Log("🔍 Searching for NextButton...");

        // Try to find NextButton by name first
        GameObject nextButtonObj = GameObject.Find("NextButton");
        if (nextButtonObj != null)
        {
            Button foundButton = nextButtonObj.GetComponent<Button>();
            if (foundButton != null)
            {
                // Remove any existing listeners to avoid duplicates
                foundButton.onClick.RemoveAllListeners();
                // Add your new function
                foundButton.onClick.AddListener(OnNextButtonClicked);
                Debug.Log("✅ NextButton reference set automatically");
                return;
            }
        }

        // If not found by name, search in success panel
        if (successPanel != null)
        {
            Transform nextButtonTransform = FindChildByName(successPanel.transform, "NextButton");
            if (nextButtonTransform != null)
            {
                Button foundButton = nextButtonTransform.GetComponent<Button>();
                if (foundButton != null)
                {
                    foundButton.onClick.RemoveAllListeners();
                    foundButton.onClick.AddListener(OnNextButtonClicked);
                    Debug.Log("✅ NextButton found in success panel and assigned");
                    return;
                }
            }
        }

        Debug.LogWarning("⚠️ NextButton not found - will use manual reference if assigned");
    }

    // Helper method to recursively find a child by name
    private Transform FindChildByName(Transform parent, string name)
    {
        // Check direct children first
        for (int i = 0; i < parent.childCount; i++)
        {
            Transform child = parent.GetChild(i);
            if (child.name == name)
            {
                return child;
            }
        }

        // If not found, search recursively in children
        for (int i = 0; i < parent.childCount; i++)
        {
            Transform child = parent.GetChild(i);
            Transform result = FindChildByName(child, name);
            if (result != null)
            {
                return result;
            }
        }

        return null;
    }

    private void SetupNextButtonManually()
    {
        if (nextButton != null)
        {
            nextButton.onClick.RemoveAllListeners();
            nextButton.onClick.AddListener(OnNextButtonClicked);
            Debug.Log("✅ NextButton assigned manually");
        }
        else
        {
            Debug.LogWarning("⚠️ NextButton not assigned in inspector");
        }
    }

    // SIMPLIFIED: NextButton click handler - just shows panel (no text setting)
    public void OnNextButtonClicked()
    {
        Debug.Log("🔍 NextButton clicked - showing intermediate panel");

        // Hide success panel first
        successPanel.SetActive(false);

        // Show intermediate panel with animation (texts are set manually in UI)
        intermediatePanel.SetActive(true);
        intermediatePanel.transform.localScale = Vector3.zero;

        // Show the ball when panel opens
        ShowBallInPanel();

        LeanTween.scale(intermediatePanel, Vector3.one, 0.5f)
                 .setEase(LeanTweenType.easeOutBack);

        Debug.Log("✅ Intermediate panel shown - texts are set manually in UI");
    }

    // OPTIONAL: More specific level rewards
    private void SetAdvancedPanelMessages(int currentLevel)
    {
        if (panelMessageText != null)
        {
            panelMessageText.text = defaultPanelMessage;
        }

        if (panelRewardText != null)
        {
            switch (currentLevel)
            {
                case 5:
                    panelRewardText.text = "🎉 NEW CHARACTER UNLOCKED! 🎉";
                    break;
                case 10:
                    panelRewardText.text = "🏆 SPECIAL POWER UNLOCKED! 🏆";
                    break;
                case 15:
                    panelRewardText.text = "💎 RARE BALL UNLOCKED! 💎";
                    break;
                case 20:
                    panelRewardText.text = "🔥 FIRE MODE UNLOCKED! 🔥";
                    break;
                default:
                    panelRewardText.text = "⚡ SPEED INCREASED! ⚡";
                    break;
            }

            Debug.Log($"🎯 Showing reward message for level {currentLevel}: {panelRewardText.text}");
        }
    }

    // FIXED: Enhanced panel showing with validation
    private void ShowIntermediatePanelBeforeNextLevel(int nextLevelIndex)
    {
        Debug.Log($"🔍 ShowIntermediatePanelBeforeNextLevel called with index: {nextLevelIndex}");

        // Validate the next level index
        if (nextLevelIndex <= 0 || nextLevelIndex >= SceneManager.sceneCountInBuildSettings)
        {
            Debug.LogError($"❌ Invalid next level index: {nextLevelIndex}. Total scenes: {SceneManager.sceneCountInBuildSettings}");

            // If it's the last level, show "wait for more levels" message
            if (nextLevelIndex >= SceneManager.sceneCountInBuildSettings)
            {
                waitFormoreleves();
                return;
            }

            // Otherwise, fallback to main menu
            SceneManager.LoadScene("MainMenu");
            return;
        }

        // Store the next level index
        pendingNextLevelIndex = nextLevelIndex;
        Debug.Log($"✅ Stored pendingNextLevelIndex: {pendingNextLevelIndex}");

        // Hide success panel first
        successPanel.SetActive(false);

        // Set panel message
        if (panelMessageText != null)
        {
            panelMessageText.text = defaultPanelMessage;
        }

        // Show intermediate panel with animation
        intermediatePanel.SetActive(true);
        intermediatePanel.transform.localScale = Vector3.zero;

        // Show the ball when panel opens
        ShowBallInPanel();

        LeanTween.scale(intermediatePanel, Vector3.one, 0.5f)
                 .setEase(LeanTweenType.easeOutBack);

        Debug.Log($"✅ Intermediate panel shown successfully with ball before level {nextLevelIndex}");
    }

    // SIMPLE: Button method for your intermediate panel - calls your existing onContinueButton
    public void OnIntermediatePanelButtonClicked()
    {
        Debug.Log("🔍 Intermediate panel button clicked - calling onContinueButton");

        // Hide the ball
        HideBallFromPanel();

        // Hide panel with animation
        LeanTween.scale(intermediatePanel, Vector3.zero, 0.3f)
                 .setEase(LeanTweenType.easeInBack)
                 .setOnComplete(() => {
                     intermediatePanel.SetActive(false);

                     // ✅ Call your existing onContinueButton function
                     onContinueButton();

                     // Reset pending level
                     pendingNextLevelIndex = -1;
                 });
    }

    // Even simpler version - if you don't want animation
    public void OnIntermediatePanelButtonClickedSimple()
    {
        Debug.Log("🔍 Intermediate panel button clicked - going to next level");

        // Hide the ball
        HideBallFromPanel();

        // Hide panel immediately
        intermediatePanel.SetActive(false);

        // Call your existing function
        onContinueButton();

        // Reset pending level
        pendingNextLevelIndex = -1;
    }

    // Ball management functions
    private void ShowBallInPanel()
    {
        if (ballPrefab != null && ballUIParent != null)
        {
            // Instantiate ball for UI
            currentUIBall = Instantiate(ballPrefab, ballUIParent);

            // Start simple rotation coroutine
            StartCoroutine(RotateBallSimple());

            Debug.Log("✅ Ball rotating with simple coroutine");
        }
        else
        {
            Debug.LogWarning("⚠️ Ball prefab or UI parent not assigned!");
        }
    }

    private IEnumerator RotateBallSimple()
    {
        float rotationSpeed = 90f; // degrees per second

        while (currentUIBall != null)
        {
            if (currentUIBall.transform.childCount > 0)
            {
                // Rotate first child
                Transform ballMesh = currentUIBall.transform.GetChild(0);
                ballMesh.Rotate(0, rotationSpeed * Time.deltaTime, 0);
            }
            else
            {
                // Rotate the ball itself
                currentUIBall.transform.Rotate(0, rotationSpeed * Time.deltaTime, 0);
            }

            yield return null; // Wait for next frame
        }
    }

    private void HideBallFromPanel()
    {
        if (currentUIBall != null)
        {
            // Stop any animations
            LeanTween.cancel(currentUIBall);

            // Destroy the ball
            Destroy(currentUIBall);
            currentUIBall = null;

            Debug.Log("✅ Ball hidden from intermediate panel");
        }
    }

    public void SetBallAnimation(bool shouldRotate)
    {
        if (currentUIBall != null)
        {
            LeanTween.cancel(currentUIBall);

            if (shouldRotate)
            {
                LeanTween.rotateAroundLocal(currentUIBall, Vector3.up, 360f, 2f)
                         .setLoopClamp();
            }
        }
    }

    // Keep for compatibility but simplify
    public void OnIntermediatePanelTouched()
    {
        // Just call the button method
        OnIntermediatePanelButtonClicked();
    }

    // Debug method to check your build settings
    [ContextMenu("Debug Build Settings")]
    public void DebugBuildSettings()
    {
        Debug.Log("=== BUILD SETTINGS DEBUG ===");
        Debug.Log($"Current scene: {SceneManager.GetActiveScene().name}");
        Debug.Log($"Current build index: {SceneManager.GetActiveScene().buildIndex}");
        Debug.Log($"Total scenes in build: {SceneManager.sceneCountInBuildSettings}");
        Debug.Log($"GameManager.currentLevel: {GameManager.instance.currentLevel}");

        for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
        {
            string scenePath = SceneUtility.GetScenePathByBuildIndex(i);
            string sceneName = System.IO.Path.GetFileNameWithoutExtension(scenePath);
            Debug.Log($"  Index {i}: {sceneName}");
        }
        Debug.Log("============================");
    }

    void Update()
    {
        //  if (userInputField != null)
        // {
        //     userInputField.onValueChanged.AddListener(UpdateUserName);
        //     userName.text = GameManager.instance.userName;   
        // }
    }

    void UpdateUserName(string newValue)
    {
        Debug.Log("UserName" + newValue);
        GameManager.instance.userName = newValue;
    }

    /// <summary>
    /// Called when the player collects coins or earns score in the level.
    /// </summary>
    public void UpdateScore(int amount)
    {
        // 1) Update the persistent total in GameManager
        GameManager.instance.AddCoins(amount);

        coinsCollectedThisLevel += amount;
        // 2) Also update this local 'score' for reference
        score = GameManager.instance.totalCoins;

        // 3) Update the in-level UI text
        if (scoreText != null)
            scoreText.text = score.ToString();

        Debug.Log($"Success Panel Data:");
        Debug.Log($"  coinsCollectedThisLevel: {coinsCollectedThisLevel}");
        Debug.Log($"  Total coins: {GameManager.instance.totalCoins}");
    }

    public void StartFreeCoinsAnimation()
    {
        if (freeCoinsText == null) return;

        // Continuous scale pumping effect
        LeanTween.scale(freeCoinsText.gameObject, Vector3.one * 1.2f, 0.8f)
                 .setEase(LeanTweenType.easeInOutSine)
                 .setLoopPingPong(); // Goes big → small → big → small forever
    }

    public void UpdateTileBreakCount(int tileAmount)
    {
        GameManager.instance.AddTile(tileAmount);

        tileAmount = GameManager.instance.totaltile;//1

        if (tileBreakText != null)

            tileBreakText.text = tileAmount.ToString();
        Debug.Log("tileBreak" + tileBreakText.text);
    }

    public void ModenOpen(GameObject modal)
    {
        int coins = GameManager.instance.totalCoins;
        Debug.Log("Mainmenu totol coins" + coins);
        modal.SetActive(!modal.activeSelf);
    }

    // Example: When play button in Main Menu is pressed
    public void OnPressPlayButton()
    {
        Debug.Log("Play button clicked!");
        SceneManager.LoadScene("LoadingScene");
    }

    public void GamePlayMenu(bool activeFlag)
    {
        gamePlayMenu.SetActive(activeFlag);
    }

    public void OnPressMainMenuButton()
    {
        Debug.Log("Main menu scene pressed!");
        SceneManager.LoadScene("MainMenu");
    }

    public void OnPressActiveMainMenu(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void OnPressReloadSceneButton()
    {
        AudioManager.instance.ResetGameplaySFX();
        Debug.Log("Reload scene pressed!");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        panels[0].SetActive(false);
        panels[1].SetActive(false);
    }

    private IEnumerator ReloadAfterDelay()
    {
        yield return new WaitForSeconds(1f);

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        panels[0].SetActive(false);
        panels[1].SetActive(false);
    }

    public void OnPressNextLevelButton()
    {

    }

    public void OnPressSoundButton()
    {
        if (soundFlag)
        {
            soundButtonImage.sprite = soundSprites[1];
            soundFlag = false;
            AudioManager.instance.ToggleSound();
        }
        else
        {
            soundButtonImage.sprite = soundSprites[0];
            soundFlag = true;
            AudioManager.instance.ToggleSound();
        }
    }

    public void OnPressMusicButton()
    {
        if (musicFlag)
        {
            musicButtonImage.sprite = musicSprites[0];
            musicFlag = false;
        }
        else
        {
            musicButtonImage.sprite = musicSprites[1];
            musicFlag = true;
        }
    }

    public void ActivePanel(string panel)
    {
        if (panel == "Success")
        {
            panels[0].SetActive(true);
        }
        else
        {
            panels[1].SetActive(true);
        }
    }

    public void onContinueButton()
    {
        // Update progress (e.g., mark the current level as complete)
        //GameManager.instance.CompleteLevel();//2
        // Get the next level's build index from GameManager.
        AudioManager.instance.ResetGameplaySFX();
        int nextLevelIndex = GameManager.instance.currentLevel;
        Debug.Log("nextLevel index: " + nextLevelIndex);
        GameManager.OnLevelUnlocked();

        FirebaseEventLogger.Log("level_finished", new Dictionary<string, object> {
       { "next_level_index", nextLevelIndex },
       { "completion_time", System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") },
       { "platform", Application.platform.ToString() }
   });
        // Load the next level by its build index.
        SceneManager.LoadScene(nextLevelIndex);
        successPanel.SetActive(false);
    }

    public void onContinueButtonWithPanel()
    {
        // Do all the same things as your original onContinueButton
        AudioManager.instance.ResetGameplaySFX();
        int nextLevelIndex = GameManager.instance.currentLevel;
        Debug.Log("nextLevel index (with panel): " + nextLevelIndex);

        GameManager.OnLevelUnlocked();
        FirebaseEventLogger.Log("level_finished", new Dictionary<string, object> {
       { "next_level_index", nextLevelIndex },
       { "completion_time", System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") },
       { "platform", Application.platform.ToString() }
    });

        // Instead of directly loading the scene, show the panel first
        ShowIntermediatePanelBeforeNextLevel(nextLevelIndex);
    }

    public void waitFormoreleves()
    {
        if (waitMessageText != null)
        {
            waitMessageText.text = "Wait For More Levels!";
        }
        else
        {
            Debug.LogWarning("Wait Message Text is not assigned!");
        }
    }

    //public void AvatarButtonInitialize()
    //{
    //    avatars = GameManager.instance.avatars;
    //    Debug.Log("Avatar check" + avatars);
    //    int i = 0;
    //    foreach (var avatar in avatars)
    //    {

    //        Debug.Log($"Index:{i} Title: {avatar.title}, Price: {avatar.price}, Purchased: {avatar.isPurchased}, Selected: {avatar.isSelected}");
    //        if (avatar.isPurchased && avatar.isSelected)
    //        {
    //            avatarSelectButton[i].SetActive(false);
    //        }
    //        else
    //        {
    //            avatarSelectButton[i].SetActive(true);
    //        }
    //        i++;
    //    }
    //}

    public void UpdateSuccessPanel()
    {
        AudioManager.instance.PlayStarWinSFX();
        AudioManager.instance.StopGameplaySoundsOnWin();   // 🔇 No more ballhit
        AudioManager.instance.PlayStarWinSFX();            // ⭐ Play celebration

        successPanel.SetActive(true);

        if (BallController.instance != null)
            BallController.instance.StopPowerUpVisualsAndSound();

        // Reset the panel scale for animation
        successPanel.transform.localScale = Vector3.zero;
        successPanel.SetActive(true);

        // Animate with LeanTween (scale bounce-in)
        LeanTween.scale(successPanel, Vector3.one, 0.5f)
                 .setEase(LeanTweenType.easeOutBack);

        Debug.Log("UpdateSuccessPanel");
        GameManager.instance.CompleteLevel();

        // ✅ FIXED: Pass the actual coins collected in this level to the animation
        Debug.Log($"🎯 SUCCESS PANEL DATA:");
        Debug.Log($"   Coins collected this level: {coinsCollectedThisLevel}");
        Debug.Log($"   Total tile breaks: {GameManager.instance.totaltile}");

        // Use the coins collected THIS LEVEL, not total coins
        _successfull.AnimateSuccessPanel(coinsCollectedThisLevel, GameManager.instance.totaltile);

        // ✅ FIXED: Update the success panel text with actual coins collected
        successPanelCollectedCoins.text = $"+ {coinsCollectedThisLevel}";
        int totalScore = GameManager.instance.totaltile;
        successPanelTotalScore.text = totalScore.ToString();
        successlevelText.text = $"Level {showLevelText}";

        StartCoroutine(ChangeImageRoutine());
    }

    public void UpdateFailedPanel()
    {
        if (BallController.instance != null)
            BallController.instance.StopPowerUpVisualsAndSound();
        BallController.instance.StopPowerActiveLoop();

        failedPanel.SetActive(true);

        // Reset scale before animating
        failedPanel.transform.localScale = Vector3.zero;

        // Animate scale with easeOutBack for bounce-in feel
        LeanTween.scale(failedPanel, Vector3.one, 0.7f).setEase(LeanTweenType.easeOutBack);

        // Fill content after showing
        failedPanelCollectedCoins.text = $"+ {score}";
        int totalScore = GameManager.instance.totaltile;
        failedPanelTotalScore.text = totalScore.ToString();
        failedlevelText.text = $"Level {showLevelText}";
    }

    public void OnPressAvatarSelection(int index)
    {
        coins = GameManager.instance.totalCoins;
        string title = avatars[index].title;
        int avatarPrice = avatars[index].price;
        bool isPurchased = avatars[index].isPurchased;
        bool isSelected = avatars[index].isSelected;

        Debug.Log("Select avatar clicked" + $"{title} price: {avatarPrice} isPurchase: {isPurchased} isSelected: {isSelected}");

        if ((avatarPrice > coins) && !isPurchased)
        {
            // Show warning if the user doesn't have enough coins
            coinWarningScreen.SetActive(!coinWarningScreen.activeSelf);
        }
        else if (isPurchased && !isSelected)
        {
            // Select the avatar and deselect others
            foreach (var avatar in avatars)
            {
                avatar.isSelected = (avatar.title == title);
            }
        }
        else if (!isPurchased && !isSelected && (avatarPrice <= coins))
        {
            Debug.Log("Purchasing avatar...");
            GameManager.instance.totalCoins -= avatarPrice;
            //scoreText.text = GameManager.instance.totalCoins.ToString();
            Debug.Log("Total Coins after purchase: " + GameManager.instance.totalCoins);

            avatars[index].isPurchased = true;

            foreach (var avatar in avatars)
            {
                avatar.isSelected = false;
            }
            avatars[index].isSelected = true;
        }
        else
        {
            Debug.Log("something wrong about store");
        }

        GameManager.instance.avatars = avatars;
        GameManager.instance.SaveCurrentData();
        //AvatarButtonInitialize();
        scoreText.text = $"{GameManager.instance.totalCoins}";
    }

    public void ShareGame()//using nativeShareArt
    {
        NativeShare nativeShare = new();
        nativeShare.Clear();
        //WhatsApp and Instagram Ignores the Subject and Title
        nativeShare.SetSubject("If Virat Kohli played mobile games… he'd be smashing stacks here too 😜. Try Cricket Stack Smash now!");
        nativeShare.SetTitle("If Virat Kohli played mobile games… he'd be smashing stacks here too 😜. Try Cricket Stack Smash now!");
        nativeShare.SetText("If Virat Kohli played mobile games… he'd be smashing stacks here too 😜. Try Cricket Stack Smash now!");
        //Adding A file Ignores URL,Text, Subject, Title on Instagram and Reddit
        nativeShare.AddFile(nativeShareArt, "bannerArt.png");
        nativeShare.SetUrl("https://play.google.com/store/apps/details?id=com.AlphaCodeLabs.drop_stack_ball_game");
        // Set callback to give rewards when sharing is completed
        nativeShare.SetCallback((result, shareTarget) => {
            if (result == NativeShare.ShareResult.Shared)
            {
                // PLAY ANIMATION IMMEDIATELY (every time user shares)
                StartCoroutine(PlayShareRewardAnimation());
                Debug.Log("🎉 Share reward: +100 coins with animation!");
            }
        });
        nativeShare.Share();
    }

    // Updated method with Firebase backend sync
    private IEnumerator PlayShareRewardAnimation()
    {
        // Small delay to let share dialog close
        yield return new WaitForSeconds(0.5f);

        // Give the coins immediately
        GameManager.instance.AddCoins(100);

        // ✅ SYNC WITH BACKEND - Save to PlayerPrefs first
        PlayerPrefs.SetInt("TotalCoins", GameManager.instance.totalCoins);
        PlayerPrefs.Save();

        // ✅ SYNC WITH FIREBASE DATABASE
        string userID = SystemInfo.deviceUniqueIdentifier;
        StartCoroutine(SyncCoinsWithFirebase(userID, GameManager.instance.totalCoins));

        Debug.Log($"🪙 Share reward given! New total: {GameManager.instance.totalCoins} coins");

        // Create multiple flying coins for better effect
        for (int i = 0; i < 5; i++)
        {
            StartCoroutine(CreateFlyingCoin(i * 0.1f)); // Delay each coin slightly
        }

        // Update coin counter after animation
        LeanTween.delayedCall(1.5f, () => {
            UpdateCoinDisplay();
            MakeCoinCounterPop();
        });
    }

    // ✅ ADD THIS METHOD TO SYNC WITH YOUR FIREBASE BACKEND
    private IEnumerator SyncCoinsWithFirebase(string uid, int coins)
    {
        // Get your Firebase project ID (same as in your StackBallLeaderboardManager)
        string projectId = "bdsm-56501"; // Your Firebase project ID
        string firestoreBaseUrl = $"https://firestore.googleapis.com/v1/projects/{projectId}/databases/(default)/documents";
        string url = $"{firestoreBaseUrl}/stackball_leaderboard/{uid}";

        string jsonData = $@"{{
        ""fields"": {{
            ""uid"": {{
                ""stringValue"": ""{uid}""
            }},
            ""coins"": {{
                ""integerValue"": {coins}
            }}
        }}
    }}";

        using (UnityWebRequest request = new UnityWebRequest(url, "PATCH"))
        {
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonData);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                Debug.Log($"✅ Share reward synced! Uploaded {coins} coins to Firebase for {uid}");
            }
            else
            {
                Debug.LogError($"❌ Failed to sync share reward with Firebase: {request.error}");
                Debug.LogError($"❌ Response: {request.downloadHandler.text}");
            }
        }
    }

    IEnumerator ChangeImageRoutine()
    {
        // Ensure all stars are empty at start
        foreach (Image img in ratings)
        {
            img.color = new Color(1, 1, 1, 0); // hide initially (transparent)
        }

        for (int i = 0; i < ratings.Length; i++)
        {
            ratings[i].sprite = sprites[currentSpriteIndex]; // Set star sprite (e.g. filled)

            // Reset scale before animating
            ratings[i].transform.localScale = Vector3.zero;
            ratings[i].color = Color.white; // Show the star (visible)

            // Animate with pop effect
            LeanTween.scale(ratings[i].gameObject, Vector3.one, 0.4f)
                     .setEase(LeanTweenType.easeOutBack);

            yield return new WaitForSeconds(0.3f); // Delay between stars
        }

        currentSpriteIndex = (currentSpriteIndex + 1) % sprites.Length;
    }

    public void AnimateFriendCoins()
    {
        // Give the coins immediately
        GameManager.instance.AddCoins(100);

        // Create multiple flying coins for better effect
        for (int i = 0; i < 5; i++)
        {
            StartCoroutine(CreateFlyingCoin(i * 0.1f)); // Delay each coin slightly
        }

        // Update coin counter after animation
        LeanTween.delayedCall(1.5f, () => {
            UpdateCoinDisplay();
            MakeCoinCounterPop();
        });
    }

    private IEnumerator CreateFlyingCoin(float delay)
    {
        yield return new WaitForSeconds(delay);

        // Instantiate the prefab image
        GameObject flyingCoin = Instantiate(coinPrefabImage.gameObject, transform);
        Image coinImage = flyingCoin.GetComponent<Image>();

        // Make sure it's active and visible
        flyingCoin.SetActive(true);
        coinImage.color = Color.white;
        coinImage.raycastTarget = false;

        // Set size explicitly
        RectTransform rectTransform = flyingCoin.GetComponent<RectTransform>();
        rectTransform.sizeDelta = new Vector2(150, 150); // Large and visible size

        // Random start position
        Vector3 startPos = new Vector3(
            UnityEngine.Random.Range(-Screen.width * 0.4f, -Screen.width * 0.2f),
            UnityEngine.Random.Range(-Screen.height * 0.2f, Screen.height * 0.2f),
            0
        );
        flyingCoin.transform.localPosition = startPos;

        // End position
        Vector3 endPos = coinCounterPosition.localPosition;

        // Animations
        LeanTween.moveLocal(flyingCoin, endPos, 1.2f).setEase(LeanTweenType.easeInOutQuart);

        flyingCoin.transform.localScale = Vector3.one * 2f;
        LeanTween.scale(flyingCoin, Vector3.one, 1.2f).setEase(LeanTweenType.easeInOutQuart);

        LeanTween.rotateZ(flyingCoin, UnityEngine.Random.Range(360f, 720f), 1.2f);

        LeanTween.alpha(rectTransform, 0f, 0.3f)
                 .setDelay(0.9f)
                 .setOnComplete(() => Destroy(flyingCoin));
    }

    private void UpdateCoinDisplay()
    {
        // Update your coin counter text
        if (scoreTextMainmenu != null)
            scoreTextMainmenu.text = GameManager.instance.totalCoins.ToString();
        if (scoreText != null)
            scoreText.text = GameManager.instance.totalCoins.ToString();

        // Save data
        GameManager.instance.SaveCurrentData();
    }

    private void MakeCoinCounterPop()
    {
        // Make the coin counter briefly bigger to show it updated
        if (scoreTextMainmenu != null)
        {
            LeanTween.scale(scoreTextMainmenu.gameObject, Vector3.one * 1.3f, 0.2f)
                     .setEase(LeanTweenType.easeOutBack)
                     .setOnComplete(() => {
                         LeanTween.scale(scoreTextMainmenu.gameObject, Vector3.one, 0.2f);
                     });
        }
    }

    private void CheckForFriendCoins()
    {
        if (PlayerPrefs.GetInt("HasFriendCoins", 0) == 1)
        {
            // Small delay then show animation
            LeanTween.delayedCall(1f, () => {
                AnimateFriendCoins();
            });

            // Clear the flag
            PlayerPrefs.SetInt("HasFriendCoins", 0);
            PlayerPrefs.Save();
        }
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // Stop in editor
#else
        Application.Quit(); // Quit actual build
#endif
    }

    /// <summary>
    /// Call this method whenever coins are updated from Daily Tasks or any external source
    /// This will update both scoreText and scoreTextMainmenu to show the current coin total
    /// </summary>
    public void RefreshCoinDisplay()
    {
        int currentCoins = GameManager.instance.totalCoins;

        // Update main menu coin display
        if (scoreTextMainmenu != null)
        {
            scoreTextMainmenu.text = currentCoins.ToString();
            Debug.Log($"🪙 Main menu coins updated to: {currentCoins}");
        }

        // Update in-game coin display
        if (scoreText != null)
        {
            scoreText.text = currentCoins.ToString();
            Debug.Log($"🪙 In-game coins updated to: {currentCoins}");
        }

        // Update local score variable for consistency
        score = currentCoins;

        Debug.Log($"✅ UI coin display refreshed - Total coins: {currentCoins}");
    }

    /// <summary>
    /// Animated version of RefreshCoinDisplay - use this for daily task rewards
    /// Shows a nice pop animation when coins are updated
    /// </summary>
    public void RefreshCoinDisplayWithAnimation()
    {
        int currentCoins = GameManager.instance.totalCoins;

        // Update the text first
        RefreshCoinDisplay();

        // Animate the main menu coin counter
        if (scoreTextMainmenu != null)
        {
            // Scale up and back down for emphasis
            LeanTween.scale(scoreTextMainmenu.gameObject, Vector3.one * 1.3f, 0.3f)
                     .setEase(LeanTweenType.easeOutBack)
                     .setOnComplete(() => {
                         LeanTween.scale(scoreTextMainmenu.gameObject, Vector3.one, 0.2f)
                                  .setEase(LeanTweenType.easeInBack);
                     });

            // Color flash effect
            Color originalColor = scoreTextMainmenu.color;
            scoreTextMainmenu.color = Color.yellow;
            LeanTween.value(scoreTextMainmenu.gameObject, Color.yellow, originalColor, 0.5f)
                     .setOnUpdate((Color color) => {
                         scoreTextMainmenu.color = color;
                     });
        }

        // Animate the in-game coin counter (if visible)
        if (scoreText != null)
        {
            LeanTween.scale(scoreText.gameObject, Vector3.one * 1.2f, 0.3f)
                     .setEase(LeanTweenType.easeOutBack)
                     .setOnComplete(() => {
                         LeanTween.scale(scoreText.gameObject, Vector3.one, 0.2f);
                     });

            // Color flash effect
            Color originalColor = scoreText.color;
            scoreText.color = Color.green;
            LeanTween.value(scoreText.gameObject, Color.green, originalColor, 0.5f)
                     .setOnUpdate((Color color) => {
                         scoreText.color = color;
                     });
        }

        Debug.Log($"🎉 Animated coin display refresh - New total: {currentCoins}");
    }

    /// <summary>
    /// Static method that can be called from GameManager to update UI
    /// </summary>
    public static void UpdateCoinDisplayFromGameManager()
    {
        if (instance != null)
        {
            instance.RefreshCoinDisplayWithAnimation();
        }
        else
        {
            Debug.LogWarning("⚠️ UIManager instance not found - cannot update coin display");
        }
    }
}