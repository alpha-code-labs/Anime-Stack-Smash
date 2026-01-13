using System;
using System.Collections.Generic;

[Serializable]
public class PlayerData
{
    public int coins;
    public int tileBreakCount;
    public int level;
    public string selectedCharacter;    // Currently selected character (can be an avatar)
    public List<Avatar> avatars;        // List of all available avatars

    public string userName;
}

[Serializable]
public class Avatar
{
    public string title;
    public int price;
    public bool isPurchased;
    public bool isSelected;
}