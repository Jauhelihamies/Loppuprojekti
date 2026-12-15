using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class OvenController : MonoBehaviour
{
    [Header("Luukun asetukset")]
    public Transform doorTransform;
    public Vector3 openRotationAngle = new Vector3(90f, 0f, 0f);
    public float smoothSpeed = 5f;

    [Header("Trigger ja viive")]
    public Collider triggerCollider;
    [Tooltip("Viive sekunteina ennen kuin ovi sulkeutuu j‰‰n menty‰ sis‰‰n")]
    public float closeDelay = 0.5f;

    [Header("J‰‰n sulaminen")]
    [Tooltip("Kuinka monta sekuntia j‰‰ kutistuu ennen muuttumista")]
    public float meltDuration = 3f;
    [Tooltip("Prefab, joksi j‰‰ muuttuu (esim. vesil‰t‰kkˆ tai hˆyryefekti)")]
    public GameObject meltedPrefab;

    [Header("ƒ‰niefektit")]
    [Tooltip("AudioSource, josta uunin ‰‰net soitetaan (luodaan automaattisesti jos tyhj‰)")]
    public AudioSource audioSource;
    public AudioClip openSound;
    public AudioClip closeSound;
    public AudioClip meltSound;
    public UnityEvent onPuzzleSolved2;
    private Quaternion closedRotation;
    private Quaternion openRotation;
    private Coroutine moveCoroutine;
    private Coroutine delayCoroutine;
    private bool isOpen = false;

    public bool HasBeenOpenedOnce { get; private set; } = false;

    void Start()
    {
        if (doorTransform == null)
        {
            doorTransform = transform;
        }

        // Haetaan tai lis‰t‰‰n AudioSource automaattisesti
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }

        closedRotation = doorTransform.localRotation;
        openRotation = closedRotation * Quaternion.Euler(openRotationAngle);

        if (triggerCollider != null)
        {
            triggerCollider.isTrigger = true;
            OvenTrigger triggerScript = triggerCollider.gameObject.GetComponent<OvenTrigger>();
            if (triggerScript == null)
            {
                triggerScript = triggerCollider.gameObject.AddComponent<OvenTrigger>();
            }
            triggerScript.ovenController = this;
        }
    }

    // Flip-flop: joka toinen kutsu avaa, joka toinen sulkee
    public void OpenOven()
    {
        if (isOpen)
        {
            CloseOven();
        }
        else
        {
            isOpen = true;
            HasBeenOpenedOnce = true;
            PlaySound(openSound); // Soitetaan avaus‰‰ni
            MoveDoor(openRotation);
        }
    }

    public void CloseOven()
    {
        if (!isOpen) return;
        isOpen = false;
        PlaySound(closeSound); // Soitetaan sulkemis‰‰ni
        MoveDoor(closedRotation);
    }

    // Julkinen metodi, jota OvenTrigger kutsuu sulamisen alkaessa
    public void PlayMeltSound()
    {
        PlaySound(meltSound);
        onPuzzleSolved2.Invoke();
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    public void TriggerCloseWithDelay()
    {
        if (!isOpen || delayCoroutine != null) return;

        delayCoroutine = StartCoroutine(CloseAfterDelayRoutine());
    }

    private IEnumerator CloseAfterDelayRoutine()
    {
        yield return new WaitForSeconds(closeDelay);
        CloseOven();
        delayCoroutine = null;
    }

    private void MoveDoor(Quaternion targetRotation)
    {
        if (moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
        }
        moveCoroutine = StartCoroutine(AnimateDoor(targetRotation));
    }

    private IEnumerator AnimateDoor(Quaternion targetRotation)
    {
        while (Quaternion.Angle(doorTransform.localRotation, targetRotation) > 0.1f)
        {
            doorTransform.localRotation = Quaternion.Slerp(
                doorTransform.localRotation,
                targetRotation,
                Time.deltaTime * smoothSpeed
            );
            yield return null;
        }

        doorTransform.localRotation = targetRotation;
    }
}
