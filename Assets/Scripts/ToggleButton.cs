using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ToggleButton : MonoBehaviour
{
    public AudioManager audioManager;

    void Start()
    {
      
    }
    public void playSound()
    {
        AudioManager.instance.ToggleSound();
    }
}
