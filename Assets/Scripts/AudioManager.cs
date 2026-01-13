using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    private const string SOUND_STATE_KEY = "SoundState"; // 1: on, 0: off

    [Header("Audio Sources")]
    [SerializeField] AudioSource musicSource; // For background music
    [SerializeField] AudioSource SFXSource;   // For sound effects
    [SerializeField] AudioSource SFXSourcetwo;  // For additional sound effects (if needed)
    [SerializeField] AudioSource breakingSoundSource; // ✅ NEW: Dedicated for breaking/coin sounds

    [Header("Music Clips")]
    public AudioClip mainMenuMusic; // Music for Main Menu
    public AudioClip levelMusic;    // Music for Levels/Gameplay

    [Header("SFX Clips")]
    public AudioClip ballhit;       // SFX for ball hit
    public AudioClip stackbreak;    // SFX for tile break
    public AudioClip starWinSFX;    // ⭐ Celebration sound after win

    [Header("Special SFX Clips")]
    public AudioClip autoBreakSFX;  // Special sound for auto-break segments
    public AudioClip coinBreakSFX;  // ✅ NEW: Special sound for coin segments

    // Internal state tracking for sound on/off.
    private bool isSoundOn = true;
    private bool blockGameplaySFX = false;

    void Awake()
    {
        // Singleton setup: persists between scenes.
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        // Load sound preference from PlayerPrefs. Default to on (1) if not set.
        isSoundOn = PlayerPrefs.GetInt(SOUND_STATE_KEY, 1) == 1;
        ApplySoundSettings();
    }

    void Start()
    {
        ResetGameplaySFX();
        // Listen for scene changes.
        SceneManager.sceneLoaded += OnSceneLoaded;

        // ✅ NEW: Setup dedicated breaking sound source
        SetupBreakingSoundSource();

        // Initialize background music based on the current scene.
        UpdateBackgroundMusic(SceneManager.GetActiveScene().name);
        musicSource.Play();
    }

    // ✅ NEW: Setup the dedicated breaking sound AudioSource
    void SetupBreakingSoundSource()
    {
        if (breakingSoundSource == null)
        {
            // Create a new AudioSource if not assigned
            breakingSoundSource = gameObject.AddComponent<AudioSource>();
            Debug.Log("✅ Created dedicated breaking sound AudioSource");
        }

        // Configure the breaking sound source for optimal performance
        breakingSoundSource.playOnAwake = false;
        breakingSoundSource.volume = 0.8f; // Slightly louder than other SFX
        breakingSoundSource.priority = 64; // Higher priority (lower number = higher priority)
        breakingSoundSource.spatialBlend = 0f; // 2D sound
        breakingSoundSource.mute = !isSoundOn;

        Debug.Log($"🔧 Breaking sound source configured - Volume: {breakingSoundSource.volume}, Priority: {breakingSoundSource.priority}");
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateBackgroundMusic(scene.name);
    }

    void UpdateBackgroundMusic(string sceneName)
    {
        // For main menu and loading scenes.
        if (sceneName == "MainMenu" || sceneName == "LoadingScene")
        {
            if (musicSource.clip != mainMenuMusic)
            {
                musicSource.Stop();
                musicSource.clip = mainMenuMusic;
                musicSource.Play();
            }
        }
        // For gameplay/level scenes.
        else
        {
            if (musicSource.clip != levelMusic)
            {
                musicSource.Stop();
                musicSource.clip = levelMusic;
                musicSource.Play();
            }
        }
    }

    public void StopMusic()
    {
        if (musicSource.isPlaying)
        {
            musicSource.Stop();
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        if (!blockGameplaySFX && SFXSource != null && clip != null)
        {
            SFXSource.PlayOneShot(clip);
        }
    }

    // ✅ UPDATED: Enhanced Stackbreak method with dedicated AudioSource
    public void Stackbreak(AudioClip clip)
    {
        Debug.Log("🔍 Stackbreak called!");

        // Try dedicated breaking sound source first (highest priority)
        if (breakingSoundSource != null && clip != null)
        {
            breakingSoundSource.PlayOneShot(clip, 1f);
            Debug.Log("✅ Played via dedicated breaking sound source!");
            return;
        }

        // Fallback to regular SFX source
        if (!blockGameplaySFX && SFXSource != null && clip != null)
        {
            SFXSource.PlayOneShot(clip);
            Debug.Log("✅ Played via regular SFX source!");
            return;
        }

        Debug.LogWarning("❌ Could not play stackbreak sound!");
    }

    // ✅ NEW: Dedicated method for coin breaking sounds
    public void PlayCoinBreakSound()
    {
        AudioClip clipToPlay = coinBreakSFX != null ? coinBreakSFX : stackbreak;

        if (breakingSoundSource != null && clipToPlay != null)
        {
            // Play with slightly higher volume for coin sounds
            breakingSoundSource.PlayOneShot(clipToPlay, 0.9f);
            Debug.Log($"🪙 Coin break sound played! Clip: {clipToPlay.name}");
        }
        else
        {
            Debug.LogWarning("❌ Breaking sound source or clip missing!");
        }
    }

    // ✅ NEW: Special method for auto-break sound effect
    public void PlayAutoBreakSFX()
    {
        if (!blockGameplaySFX && breakingSoundSource != null)
        {
            AudioClip clipToPlay = autoBreakSFX != null ? autoBreakSFX : stackbreak;

            if (clipToPlay != null)
            {
                breakingSoundSource.PlayOneShot(clipToPlay, 1f);
                Debug.Log("🔊 Auto-break SFX played via dedicated source!");
            }
            else
            {
                Debug.LogWarning("No auto-break or stackbreak sound assigned!");
            }
        }
    }

    // ✅ UPDATED: Enhanced version with volume control for dramatic effect
    public void PlayAutoBreakSFXLoud()
    {
        if (!blockGameplaySFX && breakingSoundSource != null)
        {
            AudioClip clipToPlay = autoBreakSFX != null ? autoBreakSFX : stackbreak;

            if (clipToPlay != null)
            {
                // Play with higher volume for dramatic effect
                breakingSoundSource.PlayOneShot(clipToPlay, 1.2f); // 120% volume
                Debug.Log("🔊 Auto-break SFX played LOUD via dedicated source!");
            }
        }
    }

    // ✅ REMOVED: ResetVolumeAfterDelay coroutine (not needed with PlayOneShot volume parameter)

    public void TurnSoundOff()
    {
        isSoundOn = false;
        PlayerPrefs.SetInt(SOUND_STATE_KEY, 0);
        ApplySoundSettings();
    }

    public void TurnSoundOn()
    {
        isSoundOn = true;
        PlayerPrefs.SetInt(SOUND_STATE_KEY, 1);
        ApplySoundSettings();

        UpdateBackgroundMusic(SceneManager.GetActiveScene().name);
    }

    private void ApplySoundSettings()
    {
        if (musicSource != null)
            musicSource.mute = !isSoundOn;
        if (SFXSource != null)
            SFXSource.mute = !isSoundOn;
        if (SFXSourcetwo != null)
            SFXSourcetwo.mute = !isSoundOn;
        if (breakingSoundSource != null) // ✅ NEW: Include breaking sound source
            breakingSoundSource.mute = !isSoundOn;
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public void ToggleSound()
    {
        if (musicSource.mute) // if muted, then sound is off so turn it on.
        {
            TurnSoundOn();
            Debug.Log("sound play");
        }
        else
        {
            TurnSoundOff();
        }
    }

    public void PlayStarWinSFX()
    {
        // ✅ Stop background music (level or menu)
        StopMusic();

        // ✅ Play win/star sound
        if (SFXSource != null && starWinSFX != null)
        {
            SFXSource.PlayOneShot(starWinSFX);
            Debug.Log("⭐ Playing star win SFX!");
        }
    }

    public void StopGameplaySoundsOnWin()
    {
        blockGameplaySFX = true;

        if (SFXSource != null)
            SFXSource.Stop(); // Stops any currently playing ballhit, etc.

        // ✅ NEW: Also stop breaking sounds
        if (breakingSoundSource != null)
            breakingSoundSource.Stop();

        Debug.Log("🎮 Gameplay SFX blocked after win.");
    }

    public void ResetGameplaySFX()
    {
        blockGameplaySFX = false;

        Debug.Log("🎮 Gameplay SFX re-enabled.");

        // 🔁 Restart level music if it's not playing
        if (musicSource != null && !musicSource.isPlaying)
        {
            musicSource.clip = levelMusic;
            musicSource.Play();
            Debug.Log("🎵 Level music restarted");
        }
    }

    // ✅ NEW: Test method for debugging
    [ContextMenu("Test Breaking Sound")]
    public void TestBreakingSound()
    {
        Debug.Log("🧪 Testing breaking sound...");

        if (stackbreak != null)
        {
            PlayCoinBreakSound();
        }
        else
        {
            Debug.LogError("❌ stackbreak clip is null! Assign it in inspector!");
        }
    }
}