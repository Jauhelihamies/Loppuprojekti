using UnityEngine;
using UnityEngine.Events;

public class OnlyOnce : MonoBehaviour
{
    public UnityEvent onPuzzleSolved4;
    private bool isTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!isTriggered && other.CompareTag("Player"))
        {
            isTriggered = true;
            onPuzzleSolved4.Invoke();
            Destroy(gameObject); // Tuhoaa koko GameObjectin
        }
    }
}
