using UnityEngine;
using UnityEngine.Networking;
using TMPro;
using UnityEngine.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using Firebase.Messaging;
using System.Text;

public class StackBallLeaderboardManager : MonoBehaviour
{
    [Header("UI References")]
    public TMP_InputField usernameInput;
    public Button submitButton;
    public GameObject leaderboardEntryPrefab;
    public RectTransform leaderboardContent;
    public GameObject profilePanel;
    public GameObject LeaderBoardPanel;
    public GameObject loadingPanel;

    [Header("Pagination")]
    public Button loadMoreButton;
    public TMP_Text totalPlayersText;
    public TMP_Text loadingMoreText;

    [Header("Firestore Configuration")]
    public string projectId = "anime-stack-smash"; // Updated project ID

    [Header("Pagination Settings")]
    public int pageSize = 50; // Load 50 entries at a time

    [Header("🚀 Enhanced Animation Settings")]
    [SerializeField] private float fastScrollSpeed = 0.3f; // Faster scroll animation
    [SerializeField] private float entryAnimationDelay = 0.01f; // Much faster entry creation
    [SerializeField] private float popEffectScale = 1.3f; // How much the user entry pops
    [SerializeField] private float popEffectDuration = 0.4f; // Pop animation duration
    [SerializeField] private AnimationCurve scrollCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("🔧 LeanTween Settings")]
    [SerializeField] private int maxTweenSlots = 1000; // Increase this if you need more simultaneous animations

    private string userID;
    private string username;
    private string firestoreBaseUrl;

    // Pagination variables
    private List<(string uid, int coins)> allResults = new List<(string, int)>();
    private int currentPage = 0;
    private bool isLoadingMore = false;
    private bool hasMoreData = true;
    private string lastDocumentId = null;

    // 🚀 Enhanced scroll variables
    private ScrollRect scrollRect;
    private bool isAutoScrolling = false;

    // 🔧 Animation management
    private List<LTDescr> activeTweens = new List<LTDescr>();

    void Awake()
    {
        // 🔧 SOLUTION: Initialize LeanTween with more slots BEFORE any animations
        LeanTween.init(maxTweenSlots);
        Debug.Log($"✅ LeanTween initialized with {maxTweenSlots} animation slots");
    }

    void Start()
    {
        userID = SystemInfo.deviceUniqueIdentifier;
        firestoreBaseUrl = $"https://firestore.googleapis.com/v1/projects/{projectId}/databases/(default)/documents";

        // 🚀 Get scroll rect reference for fast scrolling
        scrollRect = leaderboardContent.GetComponentInParent<ScrollRect>();

        // 🚀 Enhance scroll rect settings for better performance
        if (scrollRect != null)
        {
            scrollRect.scrollSensitivity = 30f; // Faster scroll sensitivity
            scrollRect.decelerationRate = 0.135f; // Smoother deceleration
        }

        if (PlayerPrefs.HasKey("SavedUsername"))
        {
            username = PlayerPrefs.GetString("SavedUsername");
            Debug.Log("✅ Loaded username: " + username);
        }
        else
        {
            username = GenerateRandomUsername();
            PlayerPrefs.SetString("SavedUsername", username);
            PlayerPrefs.Save();
            Debug.Log("🎲 Generated username: " + username);
        }

        usernameInput.text = username;

        // Setup load more button with enhanced animation
        if (loadMoreButton != null)
        {
            loadMoreButton.onClick.AddListener(LoadMoreEntriesWithAnimation);
        }

        // Initialize Firebase Messaging (keeping existing functionality)
        FirebaseMessaging.TokenReceived += OnTokenReceived;
        FirebaseMessaging.MessageReceived += OnMessageReceived;
        RequestNotificationPermission();

        Debug.Log("✅ Firestore REST API is ready for Anime Stack Smash");

        SubmitPlayerInfo();   // Safe to call after initialization
    }

    // 🔧 Helper method to manage active tweens and prevent overflow
    private LTDescr CreateManagedTween(LTDescr tween)
    {
        // Clean up completed tweens
        activeTweens.RemoveAll(t => t == null || !t.hasInitiliazed);

        // Add new tween to tracking
        if (tween != null)
        {
            activeTweens.Add(tween);
        }

        // Debug info
        Debug.Log($"🎬 Active tweens: {activeTweens.Count}/{maxTweenSlots}");

        return tween;
    }

    // 🔧 Method to cancel all managed tweens if needed
    private void CancelAllManagedTweens()
    {
        foreach (var tween in activeTweens)
        {
            if (tween != null && tween.hasInitiliazed)
            {
                LeanTween.cancel(tween.uniqueId);
            }
        }
        activeTweens.Clear();
        Debug.Log("🛑 Cancelled all managed tweens");
    }

    public void Profile()
    {
        // 🚀 Enhanced profile panel animation with managed tween
        profilePanel.SetActive(true);
        profilePanel.transform.localScale = Vector3.zero;

        var tween = LeanTween.scale(profilePanel, Vector3.one, 0.4f)
                            .setEase(LeanTweenType.easeOutBack);
        CreateManagedTween(tween);
    }

    public void OnSubmit()
    {
        PlayerPrefs.SetInt("TotalCoins", GameManager.instance.totalCoins);
        PlayerPrefs.Save();

        // 🚀 Enhanced submit animation with managed tween
        if (loadingPanel != null)
        {
            loadingPanel.SetActive(true);
            loadingPanel.transform.localScale = Vector3.zero;
            var tween = LeanTween.scale(loadingPanel, Vector3.one, 0.3f)
                                .setEase(LeanTweenType.easeOutBack);
            CreateManagedTween(tween);
        }

        SubmitPlayerInfo();
        ResetPagination();
        ClearLeaderboard();
        LoadLeaderboard();

        // 🚀 Animated panel transitions
        StartCoroutine(AnimatedPanelTransition());
    }

    private IEnumerator AnimatedPanelTransition()
    {
        // Scale out profile panel with managed tween
        var tween1 = LeanTween.scale(profilePanel, Vector3.zero, 0.2f)
                             .setEase(LeanTweenType.easeInBack);
        CreateManagedTween(tween1);

        yield return new WaitForSeconds(0.2f);
        profilePanel.SetActive(false);

        // Scale in leaderboard panel with managed tween
        LeaderBoardPanel.SetActive(true);
        LeaderBoardPanel.transform.localScale = Vector3.zero;

        var tween2 = LeanTween.scale(LeaderBoardPanel, Vector3.one, 0.4f)
                             .setEase(LeanTweenType.easeOutBack);
        CreateManagedTween(tween2);
    }

    // 🚀 Enhanced load more with button animation
    public void LoadMoreEntriesWithAnimation()
    {
        if (isLoadingMore || !hasMoreData) return;

        // Animate the load more button with managed tween
        var tween1 = LeanTween.scale(loadMoreButton.gameObject, Vector3.one * 0.95f, 0.1f)
                             .setEase(LeanTweenType.easeInOutQuad)
                             .setOnComplete(() => {
                                 var tween2 = LeanTween.scale(loadMoreButton.gameObject, Vector3.one, 0.1f);
                                 CreateManagedTween(tween2);
                             });
        CreateManagedTween(tween1);

        LoadMoreEntries();
    }

    void ResetPagination()
    {
        allResults.Clear();
        currentPage = 0;
        isLoadingMore = false;
        hasMoreData = true;
        lastDocumentId = null;

        if (loadMoreButton != null)
            loadMoreButton.gameObject.SetActive(false);
    }

    void SubmitPlayerInfo()
    {
        username = usernameInput.text.Trim();

        if (string.IsNullOrEmpty(username))
        {
            username = PlayerPrefs.GetString("SavedUsername", "Player_0000");
            GameManager.instance.UpdateName(usernameInput.text.Trim());
        }
        else
        {
            GameManager.instance.UpdateName(usernameInput.text.Trim());
            PlayerPrefs.SetString("SavedUsername", username);
        }

        PlayerPrefs.Save();

        string deviceInfo = SystemInfo.deviceModel + " | " + SystemInfo.operatingSystem;
        StartCoroutine(SaveUserInfo(userID, username, deviceInfo));

        // ✅ Coins section
        int coins = PlayerPrefs.GetInt("TotalCoins", -1);
        Debug.Log("🪙 Submitting coins: " + coins);

        if (coins >= 0)
            StartCoroutine(SaveCoins(userID, coins));
        else
            Debug.LogWarning("⚠️ No TotalCoins found.");
    }

    IEnumerator SaveUserInfo(string uid, string name, string device)
    {
        string url = $"{firestoreBaseUrl}/users/{uid}";

        string jsonData = $@"{{
            ""fields"": {{
                ""userName"": {{
                    ""stringValue"": ""{name}""
                }},
                ""deviceInfo"": {{
                    ""stringValue"": ""{device}""
                }}
            }}
        }}";

        using (UnityWebRequest request = new UnityWebRequest(url, "PATCH"))
        {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                Debug.Log($"✅ Saved user info for {uid}");
            }
            else
            {
                Debug.LogError($"❌ Failed to save user info: {request.error}");
            }
        }
    }

    IEnumerator SaveCoins(string uid, int coins)
    {
        // Updated collection name for the new game
        string url = $"{firestoreBaseUrl}/anime_stack_smash_leaderboard/{uid}";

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
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                Debug.Log($"✅ Uploaded {coins} coins for {uid}");
            }
            else
            {
                Debug.LogError($"❌ Failed to upload coins: {request.error}");
            }
        }
    }

    public void LoadLeaderboard()
    {
        if (!isLoadingMore)
        {
            ResetPagination();
            ClearLeaderboard();
        }

        StartCoroutine(LoadLeaderboardCoroutine());
    }

    public void LoadMoreEntries()
    {
        if (isLoadingMore || !hasMoreData) return;

        isLoadingMore = true;
        currentPage++;

        if (loadingMoreText != null)
        {
            loadingMoreText.text = "Loading more...";
            // 🚀 Animate loading text with managed tween
            var tween = LeanTween.scale(loadingMoreText.gameObject, Vector3.one * 1.1f, 0.5f)
                                .setEase(LeanTweenType.easeInOutSine)
                                .setLoopPingPong();
            CreateManagedTween(tween);
        }

        StartCoroutine(LoadLeaderboardCoroutine());
    }

    IEnumerator LoadLeaderboardCoroutine()
    {
        // Updated collection name and field name
        string url = $"{firestoreBaseUrl}/anime_stack_smash_leaderboard?pageSize={pageSize}&orderBy=coins desc";

        // Add page token if loading more
        if (!string.IsNullOrEmpty(lastDocumentId))
        {
            url += $"&pageToken={lastDocumentId}";
        }

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            yield return request.SendWebRequest();

            Debug.Log($"🌐 Request URL: {url}");
            Debug.Log($"📡 Response Code: {request.responseCode}");

            if (request.result != UnityWebRequest.Result.Success)
            {
                if (loadingPanel != null) loadingPanel.SetActive(false);
                if (loadingMoreText != null)
                {
                    loadingMoreText.text = "";
                    LeanTween.cancel(loadingMoreText.gameObject);
                    loadingMoreText.transform.localScale = Vector3.one;
                }
                isLoadingMore = false;
                Debug.LogError($"❌ Failed to load leaderboard: {request.error}");
                yield break;
            }

            try
            {
                List<(string uid, int coins)> pageResults = new List<(string, int)>();

                // Parse JSON manually to avoid serialization issues
                string jsonResponse = request.downloadHandler.text;

                // Handle empty collection case
                if (string.IsNullOrEmpty(jsonResponse) || jsonResponse.Trim() == "{}")
                {
                    Debug.LogWarning("⚠️ Empty response - no documents found");
                    hasMoreData = false;
                    if (loadingPanel != null) loadingPanel.SetActive(false);
                    if (loadingMoreText != null)
                    {
                        loadingMoreText.text = "";
                        LeanTween.cancel(loadingMoreText.gameObject);
                        loadingMoreText.transform.localScale = Vector3.one;
                    }
                    isLoadingMore = false;
                    yield break;
                }

                pageResults = ParseLeaderboardResponse(jsonResponse);

                if (pageResults.Count == 0)
                {
                    Debug.LogWarning("⚠️ No valid leaderboard entries found after parsing");
                    hasMoreData = false;
                    if (loadingPanel != null) loadingPanel.SetActive(false);
                    if (loadingMoreText != null)
                    {
                        loadingMoreText.text = "";
                        LeanTween.cancel(loadingMoreText.gameObject);
                        loadingMoreText.transform.localScale = Vector3.one;
                    }
                    isLoadingMore = false;
                    yield break;
                }

                // If we got less than pageSize, we've reached the end
                if (pageResults.Count < pageSize)
                {
                    hasMoreData = false;
                }

                // Add new results to our complete list
                allResults.AddRange(pageResults);

                // Sort the complete list (highest coins first)
                allResults.Sort((a, b) => b.coins.CompareTo(a.coins));

                // Update UI with all results
                StartCoroutine(PopulateLeaderboardDelayed(allResults));

                // Update load more button visibility
                UpdateLoadMoreButton();

                // Update total players count
                UpdateTotalPlayersCount();

                isLoadingMore = false;
                if (loadingMoreText != null)
                {
                    loadingMoreText.text = "";
                    LeanTween.cancel(loadingMoreText.gameObject);
                    loadingMoreText.transform.localScale = Vector3.one;
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"❌ Failed to parse leaderboard data: {e.Message}");
                Debug.LogError($"❌ Stack trace: {e.StackTrace}");
                if (loadingPanel != null) loadingPanel.SetActive(false);
                if (loadingMoreText != null)
                {
                    loadingMoreText.text = "";
                    LeanTween.cancel(loadingMoreText.gameObject);
                    loadingMoreText.transform.localScale = Vector3.one;
                }
                isLoadingMore = false;
            }
        }
    }

    void UpdateLoadMoreButton()
    {
        if (loadMoreButton != null)
        {
            bool shouldShow = hasMoreData && !isLoadingMore;

            if (shouldShow && !loadMoreButton.gameObject.activeSelf)
            {
                // 🚀 Animate button appearance with managed tween
                loadMoreButton.gameObject.SetActive(true);
                loadMoreButton.transform.localScale = Vector3.zero;
                var tween = LeanTween.scale(loadMoreButton.gameObject, Vector3.one, 0.3f)
                                    .setEase(LeanTweenType.easeOutBack);
                CreateManagedTween(tween);
            }
            else if (!shouldShow)
            {
                loadMoreButton.gameObject.SetActive(false);
            }
        }
    }

    void UpdateTotalPlayersCount()
    {
        if (totalPlayersText != null)
        {
            string newText = $"Showing {allResults.Count} players";
            if (hasMoreData)
            {
                newText += " (More available)";
            }

            // 🚀 Animate text update with managed tween
            totalPlayersText.text = newText;
            var tween1 = LeanTween.scale(totalPlayersText.gameObject, Vector3.one * 1.05f, 0.2f)
                                 .setEase(LeanTweenType.easeOutQuad)
                                 .setOnComplete(() => {
                                     var tween2 = LeanTween.scale(totalPlayersText.gameObject, Vector3.one, 0.2f);
                                     CreateManagedTween(tween2);
                                 });
            CreateManagedTween(tween1);
        }
    }

    List<(string uid, int coins)> ParseLeaderboardResponse(string jsonResponse)
    {
        List<(string uid, int coins)> results = new List<(string, int)>();

        try
        {
            Debug.Log($"📄 Raw JSON Response: {jsonResponse}");

            // Check if response contains documents array
            if (!jsonResponse.Contains("\"documents\""))
            {
                Debug.LogWarning("⚠️ No 'documents' array found in JSON response");
                return results;
            }

            // Find documents array start
            int documentsStart = jsonResponse.IndexOf("\"documents\":");
            if (documentsStart == -1) return results;

            // Find the opening bracket of the documents array
            int arrayStart = jsonResponse.IndexOf("[", documentsStart);
            if (arrayStart == -1)
            {
                Debug.LogWarning("⚠️ Documents array opening bracket not found");
                return results;
            }

            // Find the closing bracket of the documents array
            int arrayEnd = jsonResponse.LastIndexOf("]");
            if (arrayEnd == -1 || arrayEnd <= arrayStart)
            {
                Debug.LogWarning("⚠️ Documents array closing bracket not found");
                return results;
            }

            // Extract documents array content
            string documentsContent = jsonResponse.Substring(arrayStart + 1, arrayEnd - arrayStart - 1).Trim();

            if (string.IsNullOrEmpty(documentsContent))
            {
                Debug.LogWarning("⚠️ Documents array is empty");
                return results;
            }

            Debug.Log($"📊 Documents content: {documentsContent}");

            // Split documents by finding document boundaries
            List<string> documentStrings = new List<string>();
            int braceCount = 0;
            int docStart = 0;

            for (int i = 0; i < documentsContent.Length; i++)
            {
                if (documentsContent[i] == '{')
                {
                    if (braceCount == 0) docStart = i;
                    braceCount++;
                }
                else if (documentsContent[i] == '}')
                {
                    braceCount--;
                    if (braceCount == 0)
                    {
                        string doc = documentsContent.Substring(docStart, i - docStart + 1);
                        documentStrings.Add(doc);
                    }
                }
            }

            Debug.Log($"📊 Found {documentStrings.Count} documents");

            foreach (string docString in documentStrings)
            {
                Debug.Log($"🔍 Processing document: {docString}");

                string uid = "";
                int coins = 0;

                // Extract UID
                int uidIndex = docString.IndexOf("\"uid\"");
                if (uidIndex != -1)
                {
                    int stringValueIndex = docString.IndexOf("\"stringValue\"", uidIndex);
                    if (stringValueIndex != -1)
                    {
                        int valueStart = docString.IndexOf("\"", stringValueIndex + 13) + 1;
                        int valueEnd = docString.IndexOf("\"", valueStart);
                        if (valueStart > 0 && valueEnd > valueStart)
                        {
                            uid = docString.Substring(valueStart, valueEnd - valueStart);
                        }
                    }
                }

                // Extract coins
                int coinsIndex = docString.IndexOf("\"coins\"");
                if (coinsIndex != -1)
                {
                    int intValueIndex = docString.IndexOf("\"integerValue\"", coinsIndex);
                    if (intValueIndex != -1)
                    {
                        // Find the colon after "integerValue"
                        int colonIndex = docString.IndexOf(":", intValueIndex + 14);
                        if (colonIndex != -1)
                        {
                            int valueStart = colonIndex + 1;

                            // Skip whitespace and quotes
                            while (valueStart < docString.Length &&
                                   (char.IsWhiteSpace(docString[valueStart]) || docString[valueStart] == '"'))
                            {
                                valueStart++;
                            }

                            int valueEnd = valueStart;

                            // Read digits (and negative sign if present)
                            while (valueEnd < docString.Length &&
                                   (char.IsDigit(docString[valueEnd]) ||
                                    (valueEnd == valueStart && docString[valueEnd] == '-')))
                            {
                                valueEnd++;
                            }

                            if (valueEnd > valueStart)
                            {
                                string coinsStr = docString.Substring(valueStart, valueEnd - valueStart);
                                Debug.Log($"🪙 Parsing coins string: '{coinsStr}'");

                                if (int.TryParse(coinsStr, out coins))
                                {
                                    Debug.Log($"✅ Successfully parsed coins: {coins}");
                                }
                                else
                                {
                                    Debug.LogWarning($"⚠️ Failed to parse coins from: '{coinsStr}'");
                                }
                            }
                            else
                            {
                                Debug.LogWarning($"⚠️ No valid coins value found after colon");
                            }
                        }
                        else
                        {
                            Debug.LogWarning($"⚠️ Colon not found after integerValue");
                        }
                    }
                    else
                    {
                        Debug.LogWarning($"⚠️ integerValue not found after coins field");
                    }
                }
                else
                {
                    Debug.LogWarning($"⚠️ coins field not found in document");
                }

                Debug.Log($"🎯 Extracted - UID: '{uid}', Coins: {coins}");

                if (!string.IsNullOrEmpty(uid) && coins >= 0)
                {
                    results.Add((uid, coins));
                    Debug.Log($"✅ Added to results: {uid} - {coins}");
                }
            }

            Debug.Log($"📈 Total results: {results.Count}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"❌ Error parsing leaderboard: {e.Message}");
            Debug.LogError($"❌ Stack trace: {e.StackTrace}");
        }

        return results;
    }

    // 🚀 ENHANCED: Much faster and smoother leaderboard population
    private IEnumerator PopulateLeaderboardDelayed(List<(string uid, int coins)> sortedResults)
    {
        string currentUserID = SystemInfo.deviceUniqueIdentifier;
        float spacing = 10f;

        // ✅ Safely get prefab height without destroying the prefab itself
        float entryHeight = leaderboardEntryPrefab.GetComponent<RectTransform>().rect.height;
        float entryWidth = leaderboardEntryPrefab.GetComponent<RectTransform>().rect.width;

        // ✅ Resize content area for all entries
        leaderboardContent.sizeDelta = new Vector2(leaderboardContent.sizeDelta.x,
            sortedResults.Count * (entryHeight + spacing));

        int currentUserIndex = -1;
        RectTransform currentUserRect = null;

        // Only clear and repopulate if this is the first page
        if (currentPage == 0)
        {
            ClearLeaderboard();
        }

        // Disable layout group if using manual layout
        var layoutGroup = leaderboardContent.GetComponent<VerticalLayoutGroup>();
        if (layoutGroup != null) layoutGroup.enabled = false;

        int rank = 1, fetchedCount = 0;
        int startIndex = currentPage == 0 ? 0 : (currentPage * pageSize);

        // 🚀 Batch create entries for better performance
        List<GameObject> createdEntries = new List<GameObject>();

        // Only create new entries for the current page
        for (int i = startIndex; i < sortedResults.Count; i++)
        {
            var (uid, coins) = sortedResults[i];
            int r = i + 1; // rank is 1-based
            float targetY = -(r - 1) * (entryHeight + spacing);

            StartCoroutine(FetchUsername(uid, name =>
            {
                GameObject go = Instantiate(leaderboardEntryPrefab, leaderboardContent);
                go.SetActive(true);

                RectTransform rect = go.GetComponent<RectTransform>();

                // ✅ Explicitly set the size to match the prefab
                rect.sizeDelta = new Vector2(entryWidth, entryHeight);
                rect.localScale = Vector3.zero; // for animation

                // ✅ Correct anchoring and pivot
                rect.anchorMin = new Vector2(0.5f, 1f);
                rect.anchorMax = new Vector2(0.5f, 1f);
                rect.pivot = new Vector2(0.5f, 1f);

                rect.anchoredPosition = new Vector2(0, targetY);

                var texts = rect.GetComponentsInChildren<TMP_Text>();
                if (texts.Length >= 3)
                {
                    texts[0].text = r.ToString();
                    texts[1].text = name;
                    texts[2].text = coins.ToString();
                }

                // 🚀 Enhanced entry animation with staggered effect and managed tween
                var tween = LeanTween.scale(rect, Vector3.one, 0.2f)
                                    .setEase(LeanTweenType.easeOutBack)
                                    .setDelay(fetchedCount * 0.02f); // Staggered animation
                CreateManagedTween(tween);

                if (uid == currentUserID)
                {
                    currentUserRect = rect;
                    currentUserIndex = r - 1;
                    var bg = go.GetComponent<Image>();
                    if (bg)
                    {
                        bg.color = new Color(1f, 0.9f, 0.6f); // highlight

                        // 🚀 Extra glow effect for current user with managed tween
                        var glowTween = LeanTween.value(go, 0.7f, 1f, 1f)
                                                .setLoopPingPong()
                                                .setOnUpdate((float alpha) => {
                                                    if (bg != null)
                                                        bg.color = new Color(1f, 0.9f, 0.6f, alpha);
                                                });
                        CreateManagedTween(glowTween);
                    }
                }

                createdEntries.Add(go);
                fetchedCount++;

                if (fetchedCount == (sortedResults.Count - startIndex))
                {
                    StartCoroutine(FastFinalizeScroll(currentUserRect, currentUserIndex, entryHeight, sortedResults.Count));
                }
            }));

            // 🚀 Much faster entry creation delay
            yield return new WaitForSeconds(entryAnimationDelay);
        }
    }

    // 🚀 ENHANCED: Much faster and smoother scroll to user with enhanced pop effect
    private IEnumerator FastFinalizeScroll(RectTransform userRect, int index, float entryHeight, int totalEntries)
    {
        if (userRect == null)
        {
            if (loadingPanel != null)
            {
                var tween = LeanTween.scale(loadingPanel, Vector3.zero, 0.3f)
                                    .setEase(LeanTweenType.easeInBack)
                                    .setOnComplete(() => loadingPanel.SetActive(false));
                CreateManagedTween(tween);
            }
            yield break;
        }

        if (scrollRect == null)
            scrollRect = leaderboardContent.GetComponentInParent<ScrollRect>();

        float contentHeight = leaderboardContent.rect.height;
        float viewportHeight = scrollRect.viewport.rect.height;
        float newY = Mathf.Abs(userRect.anchoredPosition.y);
        float centerY = newY - (viewportHeight / 2) + (entryHeight / 2);
        float norm = 1f - Mathf.Clamp01(centerY / (contentHeight - viewportHeight));

        // 🚀 Much faster scroll animation with managed tween
        isAutoScrolling = true;
        bool scrollDone = false;

        var scrollTween = LeanTween.value(scrollRect.gameObject, scrollRect.verticalNormalizedPosition, norm, fastScrollSpeed)
                                  .setEase(scrollCurve)
                                  .setOnUpdate(val => {
                                      if (scrollRect != null)
                                          scrollRect.verticalNormalizedPosition = val;
                                  })
                                  .setOnComplete(() => scrollDone = true);
        CreateManagedTween(scrollTween);

        yield return new WaitUntil(() => scrollDone);
        isAutoScrolling = false;

        // 🚀 ENHANCED POP EFFECT with multiple animations and managed tweens
        if (userRect != null)
        {
            // Main pop effect
            var popTween1 = LeanTween.scale(userRect, Vector3.one * popEffectScale, popEffectDuration * 0.3f)
                                    .setEase(LeanTweenType.easeOutQuad)
                                    .setOnComplete(() => {
                                        var popTween2 = LeanTween.scale(userRect, Vector3.one, popEffectDuration * 0.7f)
                                                                .setEase(LeanTweenType.easeOutElastic);
                                        CreateManagedTween(popTween2);
                                    });
            CreateManagedTween(popTween1);

            // Color flash effect
            var bg = userRect.GetComponent<Image>();
            if (bg != null)
            {
                Color originalColor = bg.color;
                bg.color = Color.white;
                var colorTween = LeanTween.value(userRect.gameObject, Color.white, originalColor, 0.5f)
                                         .setOnUpdate((Color color) => {
                                             if (bg != null) bg.color = color;
                                         });
                CreateManagedTween(colorTween);
            }

            // Shake effect for extra emphasis
            Vector3 originalPos = userRect.anchoredPosition;
            var shakeTween = LeanTween.moveX(userRect, originalPos.x + 10f, 0.1f)
                                     .setEase(LeanTweenType.easeShake)
                                     .setLoopCount(4)
                                     .setOnComplete(() => {
                                         if (userRect != null)
                                             userRect.anchoredPosition = originalPos;
                                     });
            CreateManagedTween(shakeTween);

            // Particle-like text animation on rank number
            var texts = userRect.GetComponentsInChildren<TMP_Text>();
            if (texts.Length > 0)
            {
                var textTween1 = LeanTween.scale(texts[0].gameObject, Vector3.one * 1.5f, 0.2f)
                                         .setEase(LeanTweenType.easeOutBack)
                                         .setOnComplete(() => {
                                             var textTween2 = LeanTween.scale(texts[0].gameObject, Vector3.one, 0.3f)
                                                                      .setEase(LeanTweenType.easeOutElastic);
                                             CreateManagedTween(textTween2);
                                         });
                CreateManagedTween(textTween1);
            }
        }

        // 🚀 Enhanced loading panel hide animation with managed tween
        if (loadingPanel != null)
        {
            var hideTween = LeanTween.scale(loadingPanel, Vector3.zero, 0.3f)
                                    .setEase(LeanTweenType.easeInBack)
                                    .setOnComplete(() => loadingPanel.SetActive(false));
            CreateManagedTween(hideTween);
        }
    }

    IEnumerator FetchUsername(string uid, Action<string> callback)
    {
        string url = $"{firestoreBaseUrl}/users/{uid}";

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                try
                {
                    string response = request.downloadHandler.text;
                    string username = ParseUsernameFromResponse(response);
                    callback(string.IsNullOrEmpty(username) ? "Guest" : username);
                }
                catch
                {
                    callback("Guest");
                }
            }
            else
            {
                callback("Guest");
            }
        }
    }

    string ParseUsernameFromResponse(string jsonResponse)
    {
        try
        {
            // Simple parsing for userName field
            int start = jsonResponse.IndexOf("\"userName\"");
            if (start == -1) return "";

            start = jsonResponse.IndexOf("\"stringValue\": \"", start);
            if (start == -1) return "";

            start += 16; // Length of "stringValue": "
            int end = jsonResponse.IndexOf("\"", start);
            if (end == -1) return "";

            return jsonResponse.Substring(start, end - start);
        }
        catch
        {
            return "";
        }
    }

    public void ClearLeaderboard()
    {
        List<Transform> toRemove = new List<Transform>();

        foreach (Transform child in leaderboardContent)
        {
            // ✅ Only destroy instantiated copies, not the original prefab!
            if (child != leaderboardEntryPrefab.transform)
            {
                toRemove.Add(child);
            }
        }

        // 🚀 Animate clearing if there are entries with managed tweens
        if (toRemove.Count > 0)
        {
            foreach (var t in toRemove)
            {
                var clearTween = LeanTween.scale(t.gameObject, Vector3.zero, 0.1f)
                                         .setEase(LeanTweenType.easeInBack)
                                         .setOnComplete(() => {
                                             if (t != null) Destroy(t.gameObject);
                                         });
                CreateManagedTween(clearTween);
            }
        }
    }

    string GenerateRandomUsername()
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        var rand = new System.Random();
        char[] stringChars = new char[4];
        for (int i = 0; i < stringChars.Length; i++)
            stringChars[i] = chars[rand.Next(chars.Length)];
        return "Player_" + new string(stringChars); // Keep original prefix
    }

    void OnTokenReceived(object sender, TokenReceivedEventArgs token)
    {
        Debug.Log("Received Registration Token: " + token.Token);
    }

    void OnMessageReceived(object sender, MessageReceivedEventArgs e)
    {
        Debug.Log("Received a new message: " + e.Message.From);
    }

    void RequestNotificationPermission()
    {
#if UNITY_ANDROID
        if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission("android.permission.POST_NOTIFICATIONS"))
        {
            UnityEngine.Android.Permission.RequestUserPermission("android.permission.POST_NOTIFICATIONS");
        }
#endif
    }

    // 🚀 BONUS: Add method to manually trigger enhanced pop effect
    public void TriggerUserHighlight()
    {
        string currentUserID = SystemInfo.deviceUniqueIdentifier;

        foreach (Transform child in leaderboardContent)
        {
            if (child == leaderboardEntryPrefab.transform) continue;

            var texts = child.GetComponentsInChildren<TMP_Text>();
            if (texts.Length >= 3)
            {
                // Check if this is the current user's entry (you might need to store this differently)
                var bg = child.GetComponent<Image>();
                if (bg != null && bg.color.r > 0.9f) // Highlighted background
                {
                    StartCoroutine(TriggerEnhancedPopEffect(child.GetComponent<RectTransform>()));
                    break;
                }
            }
        }
    }

    private IEnumerator TriggerEnhancedPopEffect(RectTransform target)
    {
        if (target == null) yield break;

        // Multiple simultaneous effects with managed tweens
        var popTween1 = LeanTween.scale(target, Vector3.one * 1.4f, 0.2f)
                                .setEase(LeanTweenType.easeOutBack)
                                .setOnComplete(() => {
                                    var popTween2 = LeanTween.scale(target, Vector3.one, 0.4f)
                                                            .setEase(LeanTweenType.easeOutElastic);
                                    CreateManagedTween(popTween2);
                                });
        CreateManagedTween(popTween1);

        var rotateTween = LeanTween.rotateZ(target.gameObject, 5f, 0.1f)
                                  .setLoopCount(6)
                                  .setEase(LeanTweenType.easeShake)
                                  .setOnComplete(() => target.rotation = Quaternion.identity);
        CreateManagedTween(rotateTween);

        var bg = target.GetComponent<Image>();
        if (bg != null)
        {
            for (int i = 0; i < 3; i++)
            {
                var alphaTween1 = LeanTween.value(target.gameObject, 1f, 0.3f, 0.2f)
                                          .setDelay(i * 0.2f)
                                          .setOnUpdate((float alpha) => {
                                              if (bg != null)
                                                  bg.color = new Color(bg.color.r, bg.color.g, bg.color.b, alpha);
                                          })
                                          .setOnComplete(() => {
                                              var alphaTween2 = LeanTween.value(target.gameObject, 0.3f, 1f, 0.2f)
                                                                        .setOnUpdate((float alpha) => {
                                                                            if (bg != null)
                                                                                bg.color = new Color(bg.color.r, bg.color.g, bg.color.b, alpha);
                                                                        });
                                              CreateManagedTween(alphaTween2);
                                          });
                CreateManagedTween(alphaTween1);
            }
        }
    }

    // 🔧 Clean up method for when the object is destroyed
    void OnDestroy()
    {
        CancelAllManagedTweens();
    }
}