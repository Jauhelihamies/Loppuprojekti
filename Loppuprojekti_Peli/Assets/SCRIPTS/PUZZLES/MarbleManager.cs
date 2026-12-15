using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class MarbleTrackController : MonoBehaviour
{
    [Header("Kuulan asetukset")]
    public GameObject marblePrefab;
    public Transform spawnPoint;

    [Header("Portin (GATE) asetukset")]
    public Transform gateTransform;
    public float closedY = 1.49722f;
    public float openY = 1.5721f;
    public float gateSpeed = 5f;

    [Header("Easter Egg -asetukset")]
    public int easterEggMarbleCount = 20;
    public float easterEggSpawnInterval = 0.02f;
    public UnityEvent onPuzzleSolved3;
    private enum PuzzleState { Playing, WonOnce, EasterEggActive, PermanentlyLocked }
    private PuzzleState currentState = PuzzleState.Playing;

    private GameObject currentMarble;
    private Coroutine gateCoroutine;

    // K‰ynnist‰‰ kuulan tai laukaisee Easter eggin ensimm‰isen voiton j‰lkeen
    public void StartMarble()
    {


        if (currentState == PuzzleState.PermanentlyLocked || currentState == PuzzleState.EasterEggActive)
            return;

        if (currentState == PuzzleState.WonOnce)
        {
            StartCoroutine(TriggerEasterEgg());
            return;
        }

        if (currentMarble == null)
        {
            currentMarble = Instantiate(marblePrefab, spawnPoint.position, spawnPoint.rotation);
        }

        MoveGate(openY);
    }

    // Nollaa kuulan tai laukaisee Easter eggin ensimm‰isen voiton j‰lkeen
    public void ResetMarble()
    {
        if (currentState == PuzzleState.PermanentlyLocked || currentState == PuzzleState.EasterEggActive)
            return;

        if (currentState == PuzzleState.WonOnce)
        {
            StartCoroutine(TriggerEasterEgg());
            return;
        }

        if (currentMarble != null)
        {
            Destroy(currentMarble);
        }

        currentMarble = Instantiate(marblePrefab, spawnPoint.position, spawnPoint.rotation);
        MoveGate(closedY);
    }

    // Kutsutaan maaliin osuessa
    public void CompletePuzzle()
    {
        onPuzzleSolved3.Invoke();
        // Siirtyy WonOnce-tilaan vain ensimm‰isest‰ voitosta, jotta Easter egg ei nollaa lopullista lukitusta
        if (currentState == PuzzleState.Playing)
        {
            currentState = PuzzleState.WonOnce;
            MoveGate(closedY);
        }
    }

    private IEnumerator TriggerEasterEgg()
    {
        currentState = PuzzleState.EasterEggActive;
        MoveGate(openY);

        for (int i = 0; i < easterEggMarbleCount; i++)
        {
            Instantiate(marblePrefab, spawnPoint.position, spawnPoint.rotation);
            yield return new WaitForSeconds(easterEggSpawnInterval);
        }

        currentState = PuzzleState.PermanentlyLocked;
    }

    private void MoveGate(float targetY)
    {
        if (gateTransform == null) return;

        if (gateCoroutine != null)
        {
            StopCoroutine(gateCoroutine);
        }
        gateCoroutine = StartCoroutine(AnimateGate(targetY));
    }

    private IEnumerator AnimateGate(float targetY)
    {
        Vector3 startPos = gateTransform.localPosition;
        Vector3 targetPos = new Vector3(startPos.x, targetY, startPos.z);

        while (Mathf.Abs(gateTransform.localPosition.y - targetY) > 0.0001f)
        {
            gateTransform.localPosition = Vector3.MoveTowards(
                gateTransform.localPosition,
                targetPos,
                gateSpeed * Time.deltaTime
            );
            yield return null;
        }

        gateTransform.localPosition = targetPos;
    }
}
