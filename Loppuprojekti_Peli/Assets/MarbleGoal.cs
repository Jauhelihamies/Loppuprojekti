using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class GoalWinTrigger : MonoBehaviour
{
    [Header("Viittaukset")]
    [Tooltip("Viittaus TrackManager-objektiin, jotta peli lukitaan voiton j‰lkeen")]
    public MarbleTrackController trackController;

    [Header("Voittopallon asetukset")]
    [Tooltip("Prefab, joksi pallo muuttuu maalissa")]
    public GameObject wonMarblePrefab;

    [Tooltip("Valinnainen: tarkka kohta mihin voittopallo ilmestyy")]
    public Transform winSpawnPoint;

    [Tooltip("Kuinka monta sekuntia kasvaminen tyhj‰st‰ t‰yteen kokoon kest‰‰")]
    public float growDuration = 0.6f;

    [Header("Voittotapahtumat")]
    public UnityEvent onPuzzleSolved;

    private bool isSolved = false;
    private void Start()
    {
        // Etsii TrackControllerin automaattisesti, jos se unohtui laittaa Inspectorissa
        if (trackController == null)
        {
            trackController = FindFirstObjectByType<MarbleTrackController>();
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (!isSolved && other.CompareTag("Marble"))
        {
            isSolved = true;

            // Lukitaan kuularata, jotta Start tai Reset eiv‰t en‰‰ toimi
            if (trackController != null)
            {
                trackController.CompletePuzzle();
            }

            Vector3 spawnPos = winSpawnPoint != null ? winSpawnPoint.position : other.transform.position;
            Quaternion spawnRot = winSpawnPoint != null ? winSpawnPoint.rotation : other.transform.rotation;

            Destroy(other.gameObject);

            if (wonMarblePrefab != null)
            {
                GameObject spawnedWinObj = Instantiate(wonMarblePrefab, spawnPos, spawnRot);
                StartCoroutine(GrowFromZero(spawnedWinObj.transform));
            }

            onPuzzleSolved?.Invoke();
        }
    }

    private IEnumerator GrowFromZero(Transform targetTransform)
    {
        // Tallentaa prefabin oman lopullisen koon ja pienent‰‰ sen heti nollaan
        Vector3 finalScale = targetTransform.localScale;
        targetTransform.localScale = Vector3.zero;

        float elapsed = 0f;

        while (elapsed < growDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / growDuration);

            // SmoothStep tekee kasvusta luonnollisen pehme‰n
            float smoothT = Mathf.SmoothStep(0f, 1f, t);
            targetTransform.localScale = Vector3.Lerp(Vector3.zero, finalScale, smoothT);

            yield return null;
        }

        targetTransform.localScale = finalScale;
    }
}
