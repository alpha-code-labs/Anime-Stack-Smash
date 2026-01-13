using System.IO;
using UnityEngine;

public static class SaveSystem
{
    private static string fileName = "playerData.json";

  
    public static void SavePlayerData(PlayerData data)
    {
        // Convert the data object to a JSON string
        string json = JsonUtility.ToJson(data, prettyPrint: true);

        // Build the full file path
        string fullPath = Path.Combine(Application.persistentDataPath, fileName);

        // Write the JSON string to the file
        File.WriteAllText(fullPath, json);

        Debug.Log($"Data saved to {fullPath}");
    }

 
    public static PlayerData LoadPlayerData()
    {
        string fullPath = Path.Combine(Application.persistentDataPath, fileName);

        // Check if the file exists
        if (!File.Exists(fullPath))
        {
            Debug.LogWarning($"Save file not found at {fullPath}. Returning new PlayerData.");
            // Return default data if file doesn't exist
            return new PlayerData { coins = 0, tileBreakCount = 0, level = 2 };
        }

        // Read the JSON text from the file
        string json = File.ReadAllText(fullPath);

        // Deserialize the JSON into a PlayerData object
        PlayerData data = JsonUtility.FromJson<PlayerData>(json);

        Debug.Log($"Data loaded from {fullPath}. Coins: {data.coins}, Tiles: {data.tileBreakCount}, Level: {data.level}, Avatar:{data.avatars[0].title}");

        return data;
    }



}
