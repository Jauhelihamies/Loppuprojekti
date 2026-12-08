using System.Collections;
using UnityEngine;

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

    private Quaternion closedRotation;
    private Quaternion openRotation;
    private Coroutine moveCoroutine;
    private Coroutine delayCoroutine;
    private bool isOpen = false;

    // UUSI: Pit‰‰ kirjaa siit‰, onko ovea avattu koskaan
    public bool HasBeenOpenedOnce { get; private set; } = false;

    void Start()
    {
        if (doorTransform == null)
        {
            doorTransform = transform;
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
            HasBeenOpenedOnce = true; // Merkit‰‰n ovi avatuksi!
            MoveDoor(openRotation);
        }
    }

    public void CloseOven()
    {
        if (!isOpen) return;
        isOpen = false;
        MoveDoor(closedRotation);
    }

    public void TriggerCloseWithDelay()
    {
        // Jos ovi on jo kiinni tai sulkemisajastin on jo k‰ynniss‰, ei aloiteta alusta
        if (!isOpen || delayCoroutine != null) return;

        delayCoroutine = StartCoroutine(CloseAfterDelayRoutine());
    }

    private IEnumerator CloseAfterDelayRoutine()
    {
        yield return new WaitForSeconds(closeDelay);
        CloseOven();
        delayCoroutine = null; // Nollataan ajastin seuraavaa kertaa varten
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
