using UnityEngine;
using UnityEngine.InputSystem;

public class FootstepAudio : MonoBehaviour
{
    [Header("Audio Settings")]
    public AudioSource audioSource;
    public AudioClip footstepClip;
    public float stepInterval = 0.45f;

    [Header("Ground Check")]
    public float groundCheckDistance = 1.1f; // Adjust based on your player's height
    public LayerMask groundLayer; // Make sure this is NOT set to "Nothing" in the Inspector!

    private float stepTimer;

    void Update()
    {
        // Safety check to ensure a keyboard is connected
        if (Keyboard.current == null) return;

        // 1. Check for WASD input using the New Input System
        bool isPressingMove = Keyboard.current.wKey.isPressed ||
                              Keyboard.current.aKey.isPressed ||
                              Keyboard.current.sKey.isPressed ||
                              Keyboard.current.dKey.isPressed;

        // 2. Shoot a ray straight down from the center of the player to check for the floor
        bool isGrounded = Physics.Raycast(transform.position, Vector3.down, groundCheckDistance, groundLayer);

        // DEBUG: Draws a green line in the Scene tab if hitting the floor, red if missing
        Debug.DrawRay(transform.position, Vector3.down * groundCheckDistance, isGrounded ? Color.green : Color.red);

        // DEBUG: Warns you in the Console if you are trying to walk but the floor isn't detected
        if (isPressingMove && !isGrounded)
        {
            Debug.Log("Pressing WASD, but the raycast isn't hitting the floor!");
        }

        if (isPressingMove && isGrounded)
        {
            stepTimer += Time.deltaTime;
            if (stepTimer >= stepInterval)
            {
                // Slight pitch shift so light footsteps don't sound robotic
                audioSource.pitch = Random.Range(0.95f, 1.05f);
                audioSource.PlayOneShot(footstepClip);
                stepTimer = 0f;
            }
        }
        else
        {
            // Instantly mute if you stop pressing keys OR start falling
            audioSource.Stop();
            stepTimer = stepInterval;
        }
    }
}