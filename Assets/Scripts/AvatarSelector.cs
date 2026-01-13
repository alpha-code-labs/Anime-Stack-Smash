using UnityEngine;

public class AvatarSelector : MonoBehaviour
{
    public GameObject[] avatarObjects;      // Assign in Inspector (same order as in GameManager.avatars)
    public FollowCamera followCamera;       // Assign Main Camera's FollowCamera script
    private int scoreValue = 0;
    void Start()
    {
        int selectedAvatarIndex = -1;

        // Find the selected & purchased avatar
        for (int i = 0; i < GameManager.instance.avatars.Count; i++)
        {
            if (GameManager.instance.avatars[i].isPurchased && GameManager.instance.avatars[i].isSelected)
            {
                selectedAvatarIndex = i;
                
                break;
            }
        }

        // Activate only the selected avatar, disable others
        for (int i = 0; i < avatarObjects.Length; i++)
        {
            bool isActive = (i == selectedAvatarIndex);
            avatarObjects[i].SetActive(isActive);

            if (isActive)
            {
                followCamera.SetTarget(avatarObjects[i].transform);
                Debug.Log($"Activated avatar index: {i} - {GameManager.instance.avatars[i].title}");
            }
        }

        // Log if no avatar was selected
        if (selectedAvatarIndex == -1)
        {
            Debug.LogWarning("No purchased avatar was selected in GameManager.");
        }
    }
}
