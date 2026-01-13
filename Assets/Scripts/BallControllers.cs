//using UnityEngine;
//using UnityEngine.SceneManagement;
//using System.Collections;
//using UnityEngine.UI;

//public class BallController : MonoBehaviour
//{
//    public static BallController instance;
//    public float jumpSpeed;
//    public Rigidbody rb;
//    public bool clicking;
//    public float clickingSpeed;
//    public Transform coinNextPos;

//    private float holdTime = 0f;
//    private bool powerUpActive = false;
//    private float powerUpDuration = 2f;
//    private Coroutine powerUpCoroutine;

//    [SerializeField] private Image powerUpFillUI;
//    [SerializeField] private GameObject powerUpEffectVisual;

//    private bool powerUpUsedInThisPress = false;

//    [SerializeField] private GameObject destroyParticlePrefab;
//    [SerializeField] private AudioSource audioSource;
//    [SerializeField] private AudioClip powerUpSFX;
//    [SerializeField] private Color powerStartColor = Color.cyan;
//    [SerializeField] private Color powerEndColor = Color.red;
//    [SerializeField] private AudioClip powerActiveLoopSFX;


//    void Awake()
//    {
//        rb = GetComponent<Rigidbody>();
//        instance = this;
//    }

//    private void Start()
//    {
//        Vibration.Init(); // Initialize vibration engine
//        if (destroyParticlePrefab != null)
//            destroyParticlePrefab.GetComponent<ParticleSystem>().Stop(); // ✅ correct

//    }

//    void Update()
//    {
//        if (Input.GetMouseButtonDown(0))
//        {
//            clicking = true;
//            holdTime = 0f;
//            powerUpUsedInThisPress = false;
//            if (audioSource != null && powerUpSFX != null)
//            {
//                audioSource.clip = powerUpSFX;
//                audioSource.loop = true;
//                audioSource.Play();
//            }
//            Debug.Log("Mouse Down - Start Holding");
//        }

//        if (Input.GetMouseButtonUp(0))
//        {
//            clicking = false;
//            holdTime = 0f;
//            powerUpFillUI.fillAmount = 0f;

//            if (audioSource != null && powerUpSFX != null  )
//            {

//                audioSource.Stop();
//            }
//            Debug.Log("Mouse Up - Reset Hold Time");
//        }

//        if (clicking)
//        {
//            if (!powerUpUsedInThisPress && !powerUpActive)
//            {
//                holdTime += Time.deltaTime;
//                powerUpFillUI.fillAmount = Mathf.Clamp01(holdTime / 2f);

//                if (holdTime >= 2f)
//                {
//                    ActivatePowerUp();
//                    powerUpUsedInThisPress = true;
//                }
//            }
//            else
//            {
//                powerUpFillUI.fillAmount = 0f;
//            }

//            rb.velocity = Vector3.up * -clickingSpeed;
//        }
//    }

//    void OnCollisionEnter(Collision collision)
//    {
//        GameObject other = collision.gameObject;

//        if (clicking)
//        {
//            if (other.CompareTag("bad"))
//            {
//                if (powerUpActive)
//                {
//                    Debug.Log("POWER-UP: Destroying BAD tile");
//                    DestroyTile(collision);
//                }
//                else
//                {
//                    Debug.Log("Hit BAD tile while not in power-up");
//                    Vibration.Vibrate();


//                    if (powerUpFillUI != null)
//                        powerUpFillUI.gameObject.SetActive(false); // 🔴 disable fill UI

//                    StopPowerActiveLoop();
//                        UIManager.instance.UpdateFailedPanel();

//                        Debug.Log("GAME OVER");


//                    if (audioSource != null && audioSource.isPlaying  && powerActiveLoopSFX != null)
//                        audioSource.Stop();

//                    if (destroyParticlePrefab != null)
//                    {
//                        GameObject fx = Instantiate(destroyParticlePrefab, transform.position, Quaternion.identity);
//                        Destroy(fx, 2f); // Cleanup after effect plays
//                    }

//                    Destroy(gameObject, 0.2f); // give time for particle to play


//                    Debug.Log("GAME OVER");
//                }
//            }
//            else if (other.CompareTag("good"))
//            {
//                Debug.Log("Hit GOOD tile");
//                DestroyTile(collision);
//            }
//        }
//        else
//        {
//            rb.velocity = Vector3.up * jumpSpeed;
//            Debug.Log("Bounced up");

//            if (AudioManager.instance != null)
//                AudioManager.instance.PlaySFX(AudioManager.instance.ballhit);
//        }

//        if (other.CompareTag("Coin"))
//        {
//            Debug.Log("Hit a coin");

//            if (coinNextPos == null)
//            {
//                Debug.LogError("coinNextPos is not assigned!");
//                return;
//            }

//            Coins coinScript = other.GetComponent<Coins>();
//            if (coinScript != null)
//            {
//                coinScript.scoreMode = true;
//            }

//            Rigidbody coinRb = other.GetComponent<Rigidbody>();
//            if (coinRb != null)
//            {
//                coinRb.isKinematic = true;
//            }
//        }
//    }

//    void ActivatePowerUp()
//    {
//        powerUpActive = true;

//        if (audioSource != null && powerUpSFX != null)
//        {

//            audioSource.Stop();
//        }

//        // 🔊 Play loop for power-up mode
//        if (audioSource != null && powerActiveLoopSFX != null)
//        {
//            audioSource.clip = powerActiveLoopSFX;
//            audioSource.loop = true;
//            audioSource.Play();
//        }
//        Debug.Log("🔋 POWER-UP ACTIVATED for " + powerUpDuration + " seconds");

//        if (powerUpEffectVisual != null)
//            powerUpEffectVisual.SetActive(true);

//        if (powerUpCoroutine != null)
//            StopCoroutine(powerUpCoroutine);

//        powerUpCoroutine = StartCoroutine(DeactivatePowerUpAfterDelay());
//    }
//    IEnumerator DeactivatePowerUpAfterDelay()
//    {
//        float timeLeft = powerUpDuration;

//        while (timeLeft > 0f)
//        {
//            float t = timeLeft / powerUpDuration;

//            // 🔁 Update fill amount
//            powerUpFillUI.fillAmount = t;

//            // 🎨 Interpolate color from start to red
//            powerUpFillUI.color = Color.Lerp(powerEndColor, powerStartColor, t);

//            // 💥 Add popping effect as it nears 0
//            if (t < 0.3f)
//            {
//                float scale = 1f + Mathf.PingPong(Time.time * 2f, 0.1f); // slower + gentler

//                powerUpFillUI.transform.localScale = Vector3.one * scale;
//            }
//            else
//            {
//                powerUpFillUI.transform.localScale = Vector3.one;
//            }

//            Debug.Log("Power-up ends in: " + timeLeft.ToString("F1") + "s");

//            yield return new WaitForSeconds(0.05f);
//            timeLeft -= 0.05f;
//        }

//        // Reset
//        powerUpFillUI.fillAmount = 0f;
//        powerUpFillUI.color = powerStartColor;
//        powerUpFillUI.transform.localScale = Vector3.one;

//        powerUpActive = false;
//        if (powerUpEffectVisual != null)
//            powerUpEffectVisual.SetActive(false);

//        if (audioSource != null && powerActiveLoopSFX != null)
//        {
//            audioSource.clip = powerActiveLoopSFX;
//            audioSource.loop = true;
//            audioSource.Stop();
//        }

//        Debug.Log("🕓 POWER-UP ENDED");
//        if (clicking)
//        {
//            Debug.Log("🌀 Holding after power-up ended, restarting charge.");
//            holdTime = 0f; // reset hold timer
//            powerUpUsedInThisPress = false; // allow it to build up again


//            // ✅ Restart charging sound
//            if (audioSource != null && powerUpSFX != null)
//            {
//                audioSource.clip = powerUpSFX;
//                audioSource.loop = true;
//                audioSource.Play();
//                Debug.Log("🔊 Restarted power-up SFX after cycle.");
//            }
//        }

//    }


//    public void StopPowerUpVisualsAndSound()
//    {
//        if (powerUpFillUI != null)
//            powerUpFillUI.gameObject.SetActive(false);

//        if (powerUpEffectVisual != null)
//            powerUpEffectVisual.SetActive(false);

//        if (audioSource != null && audioSource.isPlaying)
//            audioSource.Stop();

//        // 🔇 Disable the AudioManager
//        if (audioSource != null && audioSource.gameObject.activeSelf)
//            audioSource.gameObject.SetActive(false);


//        Debug.Log("✅ Power-up visuals, sound, and AudioManager disabled");
//    }

//    public void StopPowerActiveLoop()
//    {
//        if (audioSource != null && audioSource.isPlaying && audioSource.clip == powerActiveLoopSFX)
//        {
//            audioSource.Stop();
//            audioSource.clip = null;
//            Debug.Log("🔇 Power-up loop sound stopped.");
//        }
//    }



//    void DestroyTile(Collision collision)
//    {
//        GameObject platform = collision.collider.transform.parent.gameObject;
//        StackController stackController = platform.GetComponent<StackController>();

//        if (stackController != null)
//        {
//            stackController.ShatterAllPart();

//            if (AudioManager.instance != null)
//                AudioManager.instance.Stackbreak(AudioManager.instance.stackbreak);

//            Debug.Log("Tile shattered: " + platform.name);
//        }
//        else
//        {
//            Debug.LogWarning("StackController not found on " + platform.name);
//        }
//    }
//}




using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.UI;

public class BallController : MonoBehaviour
{
    public static BallController instance;
    public float jumpSpeed;
    public Rigidbody rb;
    public bool clicking;
    public float clickingSpeed;
    public Transform coinNextPos;

    private float holdTime = 0f;
    private bool powerUpActive = false;
    private float powerUpDuration = 2f;
    private Coroutine powerUpCoroutine;

    [SerializeField] private Image powerUpFillUI;
    [SerializeField] private GameObject powerUpEffectVisual;

    private bool powerUpUsedInThisPress = false;

    [SerializeField] private GameObject destroyParticlePrefab;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip powerUpSFX;
    [SerializeField] private Color powerStartColor = Color.cyan;
    [SerializeField] private Color powerEndColor = Color.red;
    [SerializeField] private AudioClip powerActiveLoopSFX;

    private float lastClickTime = 0f;
    private float clickBufferTime = 0.2f; // forgiving buffer

    [SerializeField] private Animator ballAnimator;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        instance = this;
    }

    private void Start()
    {
        Vibration.Init();
        if (destroyParticlePrefab != null)
            destroyParticlePrefab.GetComponent<ParticleSystem>().Stop();
    }

    void Update()
    {
        ballAnimator.SetBool("isClicking", clicking);
        if (Input.GetMouseButtonDown(0))
        {
            clicking = true;
            lastClickTime = Time.time;
            holdTime = 0f;
            powerUpUsedInThisPress = false;
            if (audioSource != null && powerUpSFX != null)
            {
                audioSource.clip = powerUpSFX;
                audioSource.loop = true;
                audioSource.Play();
            }
            Debug.Log("Mouse Down - Start Holding");
        }

        if (Input.GetMouseButtonUp(0))
        {
            clicking = false;
            holdTime = 0f;
            powerUpFillUI.fillAmount = 0f;

            if (audioSource != null && powerUpSFX != null)
            {
                audioSource.Stop();
            }
            Debug.Log("Mouse Up - Reset Hold Time");
        }

        if (clicking)
        {
            if (!powerUpUsedInThisPress && !powerUpActive)
            {
                holdTime += Time.deltaTime;
                powerUpFillUI.fillAmount = Mathf.Clamp01(holdTime / 2f);

                if (holdTime >= 2f)
                {
                    ActivatePowerUp();
                    powerUpUsedInThisPress = true;
                }
            }
            else
            {
                powerUpFillUI.fillAmount = 0f;
            }

            rb.velocity = Vector3.up * -clickingSpeed;
        }
    }

    void FixedUpdate()
    {
        // Ensure clicking stays synced with physics
        clicking = Input.GetMouseButton(0);
    }

    void OnCollisionEnter(Collision collision)
    {
        GameObject other = collision.gameObject;
        bool recentClick = Time.time - lastClickTime <= clickBufferTime;

        Debug.Log($"Collision with: {other.name}, Tag: {other.tag}, Clicking: {clicking}, PowerUp: {powerUpActive}");

        if (clicking || recentClick)
        {
            if (other.CompareTag("bad"))
            {
                if (powerUpActive)
                {
                    Debug.Log("POWER-UP: Destroying BAD tile");
                    DestroyTile(collision);
                }
                else
                {
                    Debug.Log("Hit BAD tile while not in power-up");
                    Vibration.Vibrate();
                    if (powerUpFillUI != null)
                        powerUpFillUI.gameObject.SetActive(false);

                    StopPowerActiveLoop();
                    UIManager.instance.UpdateFailedPanel();

                    if (audioSource != null && audioSource.isPlaying && powerActiveLoopSFX != null)
                        audioSource.Stop();

                    if (destroyParticlePrefab != null)
                    {
                        GameObject fx = Instantiate(destroyParticlePrefab, transform.position, Quaternion.identity);
                        Destroy(fx, 2f);
                    }

                    Destroy(gameObject, 0.2f);
                    Debug.Log("GAME OVER");
                }
            }
            else if (other.CompareTag("good"))
            {
                Debug.Log("Hit GOOD tile");
                DestroyTile(collision);
            }
        }
        else
        {
            rb.velocity = Vector3.up * jumpSpeed;
            Debug.Log("Bounced up");

            if (AudioManager.instance != null)
                AudioManager.instance.PlaySFX(AudioManager.instance.ballhit);
        }

        if (other.CompareTag("Coin"))
        {
            Debug.Log("Hit a coin");

            if (coinNextPos == null)
            {
                Debug.LogError("coinNextPos is not assigned!");
                return;
            }

            Coins coinScript = other.GetComponent<Coins>();
            if (coinScript != null)
                coinScript.scoreMode = true;

            Rigidbody coinRb = other.GetComponent<Rigidbody>();
            if (coinRb != null)
                coinRb.isKinematic = true;
        }
    }

    void ActivatePowerUp()
    {
        powerUpActive = true;

        if (audioSource != null && powerUpSFX != null)
            audioSource.Stop();

        if (audioSource != null && powerActiveLoopSFX != null)
        {
            audioSource.clip = powerActiveLoopSFX;
            audioSource.loop = true;
            audioSource.Play();
        }
        Debug.Log($"🔋 POWER-UP ACTIVATED for {powerUpDuration} seconds");

        if (powerUpEffectVisual != null)
            powerUpEffectVisual.SetActive(true);

        if (powerUpCoroutine != null)
            StopCoroutine(powerUpCoroutine);

        powerUpCoroutine = StartCoroutine(DeactivatePowerUpAfterDelay());
    }

    IEnumerator DeactivatePowerUpAfterDelay()
    {
        float timeLeft = powerUpDuration;

        while (timeLeft > 0f)
        {
            float t = timeLeft / powerUpDuration;

            powerUpFillUI.fillAmount = t;
            powerUpFillUI.color = Color.Lerp(powerEndColor, powerStartColor, t);

            if (t < 0.3f)
            {
                float scale = 1f + Mathf.PingPong(Time.time * 2f, 0.1f);
                powerUpFillUI.transform.localScale = Vector3.one * scale;
            }
            else
            {
                powerUpFillUI.transform.localScale = Vector3.one;
            }

            Debug.Log($"Power-up ends in: {timeLeft:F1}s");

            yield return new WaitForSeconds(0.05f);
            timeLeft -= 0.05f;
        }

        powerUpFillUI.fillAmount = 0f;
        powerUpFillUI.color = powerStartColor;
        powerUpFillUI.transform.localScale = Vector3.one;

        powerUpActive = false;
        if (powerUpEffectVisual != null)
            powerUpEffectVisual.SetActive(false);

        if (audioSource != null && powerActiveLoopSFX != null)
            audioSource.Stop();

        Debug.Log("🕓 POWER-UP ENDED");
        if (clicking)
        {
            Debug.Log("🌀 Holding after power-up ended, restarting charge.");
            holdTime = 0f;
            powerUpUsedInThisPress = false;

            if (audioSource != null && powerUpSFX != null)
            {
                audioSource.clip = powerUpSFX;
                audioSource.loop = true;
                audioSource.Play();
                Debug.Log("🔊 Restarted power-up SFX after cycle.");
            }
        }
    }

    public void StopPowerUpVisualsAndSound()
    {
        if (powerUpFillUI != null)
            powerUpFillUI.gameObject.SetActive(false);

        if (powerUpEffectVisual != null)
            powerUpEffectVisual.SetActive(false);

        if (audioSource != null && audioSource.isPlaying)
            audioSource.Stop();

        if (audioSource != null && audioSource.gameObject.activeSelf)
            audioSource.gameObject.SetActive(false);

        Debug.Log("✅ Power-up visuals, sound, and AudioManager disabled");
    }

    public void StopPowerActiveLoop()
    {
        if (audioSource != null && audioSource.isPlaying && audioSource.clip == powerActiveLoopSFX)
        {
            audioSource.Stop();
            audioSource.clip = null;
            Debug.Log("🔇 Power-up loop sound stopped.");
        }
    }

    void DestroyTile(Collision collision)
    {
        GameObject platform = collision.collider.transform.parent != null ? collision.collider.transform.parent.gameObject : collision.gameObject;
        StackController stackController = platform.GetComponent<StackController>();

        if (stackController == null && platform.transform.parent != null)
            stackController = platform.transform.parent.GetComponent<StackController>();

        if (stackController != null)
        {
            stackController.ShatterAllPart();

            if (AudioManager.instance != null)
                AudioManager.instance.Stackbreak(AudioManager.instance.stackbreak);

            Debug.Log("Tile shattered: " + platform.name);
        }
        else
        {
            Debug.LogWarning("StackController not found on " + platform.name);
        }
    }
}
