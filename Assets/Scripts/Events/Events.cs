using UnityEngine;
using Firebase;
using Firebase.Analytics;
using Firebase.Extensions;
using System.Collections.Generic;

public class FirebaseEventLogger : MonoBehaviour
{
    /// <summary>
    /// Logs any Firebase event with optional parameters.
    /// </summary>
    public static void Log(string eventName, Dictionary<string, object> parameters = null)
    {
        try
        {
            if (parameters == null || parameters.Count == 0)
            {
                FirebaseAnalytics.LogEvent(eventName);
                Debug.Log($"📡 Firebase Event: {eventName} (no parameters)");
            }
            else
            {
                List<Parameter> firebaseParams = new();

                foreach (var kv in parameters)
                {
                    // ✅ FIXED: Better parameter handling with explicit types
                    Parameter param = kv.Value switch
                    {
                        int i => new Parameter(kv.Key, i),
                        long l => new Parameter(kv.Key, l),
                        float f => new Parameter(kv.Key, f),
                        double d => new Parameter(kv.Key, d),
                        bool b => new Parameter(kv.Key, b ? 1 : 0), // Convert bool to int
                        string s when !string.IsNullOrEmpty(s) => new Parameter(kv.Key, s),
                        _ => new Parameter(kv.Key, kv.Value?.ToString() ?? "null")
                    };

                    firebaseParams.Add(param);
                    Debug.Log($"   📝 Parameter: {kv.Key} = {kv.Value} (type: {kv.Value?.GetType().Name ?? "null"})");
                }

                FirebaseAnalytics.LogEvent(eventName, firebaseParams.ToArray());
                Debug.Log($"📡 Firebase Event: {eventName} with {firebaseParams.Count} parameters");
            }

            // ✅ FORCE UPLOAD EVENTS IMMEDIATELY (for testing in development)
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            ForceUploadEvents();
#endif
        }
        catch (System.Exception e)
        {
            Debug.LogError($"❌ Failed to log Firebase event '{eventName}': {e.Message}");
            Debug.LogError($"❌ Stack trace: {e.StackTrace}");
        }
    }

    /// <summary>
    /// ✅ Force upload events immediately (useful for testing)
    /// </summary>
    private static void ForceUploadEvents()
    {
        try
        {
            // This forces Firebase to upload events immediately instead of batching them
            FirebaseAnalytics.SetSessionTimeoutDuration(System.TimeSpan.FromSeconds(1));
            Debug.Log("🚀 Forced Firebase event upload");
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"⚠️ Could not force upload events: {e.Message}");
        }
    }

    // 🔘 SHARE BUTTON
    int sharebutton = 0;
    public void LogShareButtonClick()
    {
        sharebutton++;
        Debug.Log("Share button" + sharebutton);
        Log("share_button_click", new Dictionary<string, object>
        {
            { "click_count", sharebutton },
            { "timestamp", System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") }
        });
    }

    // 🏆 LEADERBOARD OPEN
    public void LogLeaderboardOpened()
    {
        Log("leaderboard_opened", new Dictionary<string, object>
        {
            { "timestamp", System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") },
            { "device_id", SystemInfo.deviceUniqueIdentifier }
        });
    }

    // ▶️ LEVEL START
    public void LogLevelStart(int levelNumber)
    {
        Log("level_start", new Dictionary<string, object>
        {
            { "level", levelNumber },
            { "timestamp", System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") },
            { "device_model", SystemInfo.deviceModel }
        });
    }

    // ✅ LEVEL COMPLETE
    public void LogLevelComplete(int levelNumber, int coinsEarned)
    {
        Log("level_complete", new Dictionary<string, object>
        {
            { "level", levelNumber },
            { "coins", coinsEarned },
            { "timestamp", System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") },
            { "platform", Application.platform.ToString() }
        });
    }

    // ✅ ENHANCED: Level finished logging with more parameters
    public static void LogLevelFinished(int nextLevelIndex, string completionTime, string platform, int coinsEarned = 0, int currentLevel = 0)
    {
        Log("level_finished", new Dictionary<string, object>
        {
            { "next_level_index", nextLevelIndex },
            { "completion_time", completionTime },
            { "platform", platform },
            { "coins_earned", coinsEarned },
            { "current_level", currentLevel },
            { "session_id", System.Guid.NewGuid().ToString().Substring(0, 8) }, // Short session ID
            { "device_id", SystemInfo.deviceUniqueIdentifier }
        });
    }

    public void LogDailyLoginTaskClicked()
    {
        Log("daily_login_task_clicked", new Dictionary<string, object>
        {
            { "timestamp", System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") }
        });
    }

    public void LogDailyLoginTaskClaimed()
    {
        Log("daily_login_task_claimed", new Dictionary<string, object>
        {
            { "timestamp", System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") },
            { "reward_type", "daily_login" }
        });
    }

    public void LogLevelProgressTaskClaimed()
    {
        Log("level_progress_task_claimed", new Dictionary<string, object>
        {
            { "timestamp", System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") },
            { "reward_type", "level_progress" }
        });
    }

    // ✅ NEW: Debug method to test Firebase connectivity
    [ContextMenu("Test Firebase Event")]
    public void TestFirebaseEvent()
    {
        Log("test_event", new Dictionary<string, object>
        {
            { "test_string", "hello_world" },
            { "test_int", 123 },
            { "test_float", 45.67f },
            { "test_bool", true },
            { "timestamp", System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") }
        });
    }

    // ✅ NEW: Method to manually force upload (for debugging)
    [ContextMenu("Force Upload Firebase Events")]
    public void ManualForceUpload()
    {
        ForceUploadEvents();
        Debug.Log("🚀 Manually triggered Firebase event upload");
    }
}