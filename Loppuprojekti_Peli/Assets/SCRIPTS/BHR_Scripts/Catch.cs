using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class JumpscareOnCatch : MonoBehaviour
{
    [Header("Catch Settings")]
    [Tooltip("How close this object needs to get to the Player to trigger the jumpscare.")]
    public float catchDistance = 0.6f;

    [Tooltip("Check this to measure distance to the Player's center instead of feet/pivot.")]
    public bool useTrueCenter = true;

    [Header("Timing Settings")]
    [Tooltip("How many seconds the screen stays pitch black and silent before the face and audio appear.")]
    public float blackScreenDelay = 2.5f;

    [Tooltip("How many seconds the face and scare sound stay on screen before closing the game.")]
    public float faceDisplayDuration = 2f;

    [Header("Jumpscare Visuals")]
    [Tooltip("Drag your face Sprite here (set Texture Type to 'Sprite (2D and UI)' in Inspector).")]
    public Sprite faceSprite;

    [Tooltip("Background color behind the face image (default is pitch black).")]
    public Color backgroundColor = Color.black;

    [Tooltip("How much of the screen height the face image should fill (0.1 to 1.0).")]
    [Range(0.1f, 1f)]
    public float faceScreenHeight = 0.85f;

    [Header("Jumpscare Audio")]
    [Tooltip("Loud sound that plays at the exact moment the face appears.")]
    public AudioClip scareSound;

    [Range(0f, 1f)]
    public float scareSoundVolume = 1f;

    private Transform playerTransform;
    private bool triggered = false;

    void Start()
    {
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }
    }

    void Update()
    {
        if (triggered || playerTransform == null || Time.timeScale == 0f) return;

        Vector3 targetPos = useTrueCenter ? GetPlayerCenter() : playerTransform.position;

        if (Vector3.Distance(transform.position, targetPos) <= catchDistance)
        {
            StartCoroutine(TriggerJumpscare());
        }
    }

    private IEnumerator TriggerJumpscare()
    {
        triggered = true;

        // 1. Immediately stop movement and silence all chase sounds
        Follow followScript = GetComponent<Follow>();
        if (followScript != null)
        {
            followScript.StopAllChaseSounds();
            followScript.enabled = false;
        }

        // Mute any remaining audio in the scene during the pitch-black pause
        AudioListener.volume = 0f;

        // 2. Create full-screen overlay Canvas with ONLY the pitch-black background first
        GameObject canvasObj = new GameObject("JumpscareCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 9999;
        canvasObj.AddComponent<CanvasScaler>();

        GameObject bgObj = new GameObject("DarkBackground");
        bgObj.transform.SetParent(canvasObj.transform, false);
        Image bgImage = bgObj.AddComponent<Image>();
        bgImage.color = backgroundColor;
        RectTransform bgRect = bgImage.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;

        // 3. Wait in complete darkness and silence
        yield return new WaitForSecondsRealtime(blackScreenDelay);

        // 4. Restore master audio volume and flash the face image
        AudioListener.volume = 1f;

        if (faceSprite != null)
        {
            GameObject faceObj = new GameObject("FaceImage");
            faceObj.transform.SetParent(canvasObj.transform, false);
            Image faceImage = faceObj.AddComponent<Image>();
            faceImage.sprite = faceSprite;
            faceImage.preserveAspect = true;

            RectTransform faceRect = faceImage.GetComponent<RectTransform>();
            float halfHeight = faceScreenHeight * 0.5f;
            faceRect.anchorMin = new Vector2(0.1f, 0.5f - halfHeight);
            faceRect.anchorMax = new Vector2(0.9f, 0.5f + halfHeight);
            faceRect.offsetMin = Vector2.zero;
            faceRect.offsetMax = Vector2.zero;
        }

        // 5. Play the jumpscare sound at the exact same frame the face appears
        if (scareSound != null)
        {
            AudioSource scareSource = gameObject.AddComponent<AudioSource>();
            scareSource.clip = scareSound;
            scareSource.volume = scareSoundVolume;
            scareSource.spatialBlend = 0f;
            scareSource.ignoreListenerPause = true;
            scareSource.Play();
        }

        // 6. Wait while the face and sound play, then close the game
        yield return new WaitForSecondsRealtime(faceDisplayDuration);

        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private Vector3 GetPlayerCenter()
    {
        Renderer r = playerTransform.GetComponent<Renderer>();
        if (r != null) return r.bounds.center;

        Collider c = playerTransform.GetComponent<Collider>();
        if (c != null) return c.bounds.center;

        return playerTransform.position;
    }
}