using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AvatarChanger : MonoBehaviour
{
    public GameObject avatar1;
    public GameObject avatar2;
    public FollowCamera followCamera;

    void Start()
    {
        // Initially: avatar1 is active, avatar2 is inactive
        avatar1.SetActive(true);
        avatar2.SetActive(false);
        followCamera.SetTarget(avatar1.transform);

        // Simulate backend data after 2 seconds
        Invoke("SimulateBackendData", 2f);
    }

    void SimulateBackendData()
    {
        // Simulated condition: backend says avatar 2 should be active
        bool shouldUseAvatar2 = true; // This would come from backend normally

        if (shouldUseAvatar2)
        {
            avatar1.SetActive(false);
            avatar2.SetActive(true);
            followCamera.SetTarget(avatar2.transform);
        }
    }
}
