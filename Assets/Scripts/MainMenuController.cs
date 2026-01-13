using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    [Header("Daily Task Button")]
    public Button dailyTaskButton;

    [Header("Daily Task UI Elements - Assign These in Inspector")]
    public GameObject dailyTaskPanel;
    public Button dailyLoginTaskButton;
    public Button levelProgressTaskButton;
    public TMP_Text dailyLoginTaskText;
    public TMP_Text levelProgressTaskText;
    public Button closeDailyTaskButton;



    [Header("Sound Effects")]
    public AudioSource audioSource; // Assign an AudioSource component
    public AudioClip buttonClickSound; // Assign your button click sound
    public AudioClip panelOpenSound; // Assign panel open sound (optional)
    public AudioClip panelCloseSound; // Assign panel close sound (optional)
    [Range(0f, 1f)]
    public float soundVolume = 1f; // Control volume

    void Start()
    {
        // Setup AudioSource if not assigned
        SetupAudioSource();

        // Manually assign UI references to GameManager
        if (GameManager.instance != null)
        {
            SetGameManagerUIReferences();
        }

        // Setup daily task button with sound
        if (dailyTaskButton != null)
        {
            dailyTaskButton.onClick.AddListener(() => {
                PlayButtonSound();
                OpenDailyTaskPanel();
            });
        }

        // Add sound effects to daily task buttons
        SetupDailyTaskButtonSounds();
    }

    void SetupAudioSource()
    {
        // Create AudioSource if not assigned
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }

        // Configure AudioSource
        audioSource.playOnAwake = false;
        audioSource.volume = soundVolume;
    }

    void SetupDailyTaskButtonSounds()
    {
        // Add sound effects to daily login task button
        if (dailyLoginTaskButton != null)
        {
            dailyLoginTaskButton.onClick.AddListener(() => {
                PlayButtonSound();
            });
        }

        // Add sound effects to level progress task button
        if (levelProgressTaskButton != null)
        {
            levelProgressTaskButton.onClick.AddListener(() => {
                PlayButtonSound();
            });
        }

        // Add sound effects to close button
        if (closeDailyTaskButton != null)
        {
            closeDailyTaskButton.onClick.AddListener(() => {
                PlayPanelCloseSound();
            });
        }
    }

    void SetGameManagerUIReferences()
    {
        // Manually assign the Daily Task UI elements to GameManager
        GameManager.instance.dailyTaskPanel = dailyTaskPanel;
        GameManager.instance.dailyLoginTaskButton = dailyLoginTaskButton;
        GameManager.instance.levelProgressTaskButton = levelProgressTaskButton;
        GameManager.instance.dailyLoginTaskText = dailyLoginTaskText;
        GameManager.instance.levelProgressTaskText = levelProgressTaskText;
        GameManager.instance.closeDailyTaskButton = closeDailyTaskButton;

        // Now refresh/initialize the daily systems
        GameManager.instance.RefreshUIReferences();
    }

    public void OpenDailyTaskPanel()
    {
        // Play panel open sound
        PlayPanelOpenSound();

        if (GameManager.instance != null)
        {
            GameManager.instance.ShowDailyTaskManual();
        }
        else
        {
            Debug.LogError("GameManager instance not found!");
        }
    }

    // Sound effect methods
    public void PlayButtonSound()
    {
        if (audioSource != null && buttonClickSound != null)
        {
            audioSource.PlayOneShot(buttonClickSound, soundVolume);
        }
    }

    public void PlayPanelOpenSound()
    {
        if (audioSource != null && panelOpenSound != null)
        {
            audioSource.PlayOneShot(panelOpenSound, soundVolume);
        }
    }

    public void PlayPanelCloseSound()
    {
        if (audioSource != null && panelCloseSound != null)
        {
            audioSource.PlayOneShot(panelCloseSound, soundVolume);
        }
    }

    // Method to add sound to any button (call this for other buttons)
    public void AddSoundToButton(Button button)
    {
        if (button != null)
        {
            button.onClick.AddListener(() => {
                PlayButtonSound();
            });
        }
    }

    // Method to add sound to multiple buttons at once
    public void AddSoundToButtons(Button[] buttons)
    {
        foreach (Button button in buttons)
        {
            AddSoundToButton(button);
        }
    }
}