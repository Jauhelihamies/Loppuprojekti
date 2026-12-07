using UnityEngine;

public class ElevatorController : MonoBehaviour
{
    [Header("Liikeradan pisteet")]
    public Transform pointA;
    public Transform pointB;

    [Header("Asetukset")]
    public float speed = 3.0f;
    public string playerTag = "Player";

    private Vector3 targetPosition;
    private bool isMoving = false;
    private bool goingToB = true;
    private CharacterController playerController;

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
        if (isMoving)
        {
            Vector3 oldPosition = transform.position;
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

            // Lasketaan tarkka matka, jonka hissi liikkui t‰ll‰ ruudulla
            Vector3 movementDelta = transform.position - oldPosition;

            // Jos pelaaja on hississ‰, siirret‰‰n h‰nt‰ tismalleen saman verran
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
