using UnityEngine;
using UnityEngine.Events;

public class ElevatorController : MonoBehaviour
{
    [Header("Liikeradan pisteet")]
    public Transform pointA;
    public Transform pointB;

    [Header("Asetukset")]
    public float speed = 3.0f;
    public string playerTag = "Player";

    [Header("Easter Egg -asetukset")]
    [Tooltip("Raahaa tähän scenestä erillinen trigger-objekti, jossa on EasterEggZone-skripti")]
    public EasterEggZone easterEggZone;
    [Tooltip("Kuinka monta sekuntia ensimmäisestä käynnistyksestä pelaajalla on aikaa koskettaa triggeriä")]
    public float timeLimit = 3.0f;
    public UnityEvent onEasterEggTriggered;

    private Vector3 targetPosition;
    private bool isMoving = false;
    private bool goingToB = true;
    private CharacterController playerController;

    // Kertaluontoisen ajastimen muuttujat
    private bool hasTimerStarted = false;
    private bool timerFinished = false;
    private float timer = 0f;

    void Start()
    {
        if (pointA != null)
        {
            transform.position = pointA.position;
            targetPosition = pointA.position;
        }
    }

    void Update()
    {
        // Kertaluontoinen Easter Egg -ajastin
        if (hasTimerStarted && !timerFinished)
        {
            // Jos pelaaja ehti koskettaa triggeriä, pysäytetään ja lukitaan ajastin lopullisesti
            if (easterEggZone != null && easterEggZone.hasPlayerEntered)
            {
                timerFinished = true;
            }
            else
            {
                timer += Time.deltaTime;

                // Jos aika loppui eikä pelaaja koskaan osunut triggeriin -> Easter Egg!
                if (timer >= timeLimit)
                {
                    timerFinished = true;
                    Debug.Log("EASTER EGG LAUKESI: Pelaaja ei koskettanut triggeriä ajoissa!");
                    onEasterEggTriggered?.Invoke();
                }
            }
        }

        // Hissin normaali liike
        if (isMoving)
        {
            Vector3 oldPosition = transform.position;
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

            Vector3 movementDelta = transform.position - oldPosition;

            if (playerController != null)
            {
                playerController.Move(movementDelta);
            }

            if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
            {
                transform.position = targetPosition;
                isMoving = false;
            }
        }
    }

    public void ActivateElevator()
    {
        if (isMoving) return;

        targetPosition = goingToB ? pointB.position : pointA.position;
        goingToB = !goingToB;
        isMoving = true;

        // Käynnistää ajastimen VAIN ensimmäisellä kerralla kun funktiota kutsutaan
        if (!hasTimerStarted)
        {
            hasTimerStarted = true;
            timer = 0f;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            playerController = other.GetComponent<CharacterController>();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            playerController = null;
        }
    }
}
