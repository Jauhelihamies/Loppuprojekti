using UnityEngine;

public class EasterEggZone : MonoBehaviour
{
    public string playerTag = "Player";

    // Muuttuu pysyvästi true-tilaan heti kun pelaaja koskettaa triggeriä
    [HideInInspector]
    public bool hasPlayerEntered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            hasPlayerEntered = true;
        }
    }
}
