using UnityEngine;

public class HoleResetTrigger : MonoBehaviour
{
    [Tooltip("Viittaus TrackManager-objektiin, jossa MarbleTrackController on")]
    public MarbleTrackController trackController;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Marble"))
        {
            if (trackController != null)
            {
                trackController.ResetMarble();
            }
        }
    }
}
