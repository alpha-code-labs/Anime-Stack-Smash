using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class Background : MonoBehaviour
{
    [SerializeField] private int levelIndex;
    [SerializeField] private VideoClip [] bgClips;
    private VideoPlayer videoPlayer;
    void Start()
    {
        videoPlayer = GetComponent<VideoPlayer>();
        
         levelIndex = SceneManager.GetActiveScene().buildIndex;
         levelIndex -= 1;
         ChangeVideo();
    }

    void Update()
    {
        
    }


    public void ChangeVideo()
    {
        levelIndex--;
        videoPlayer.clip = bgClips[levelIndex];
    }
}
