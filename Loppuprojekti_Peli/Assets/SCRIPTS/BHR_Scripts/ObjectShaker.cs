using UnityEngine;

public class ObjectShaker : MonoBehaviour
{
    [Header("Shake Settings")]
    [Tooltip("How fast the object moves back and forth.")]
    public float shakeSpeed = 15f;

    [Tooltip("How far the object moves from its original position (set Y for up and down).")]
    public Vector3 shakeAmount = new Vector3(0f, 0.05f, 0f);

    [Tooltip("Should the object also rotate dynamically?")]
    public bool shakeRotation = true;

    [Tooltip("How far the object rotates.")]
    public Vector3 rotationAmount = new Vector3(1f, 1f, 1f);

    [Header("Motion Style")]
    [Tooltip("Adds a slight phase offset to X and Z so motion feels organic rather than robotic.")]
    public bool organicOffset = true;

    // Internal tracking variables
    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private float phaseOffsetX;
    private float phaseOffsetY;
    private float phaseOffsetZ;
    private float waveTime;

    void OnEnable()
    {
        // Save the starting positions whenever the script is enabled
        originalPosition = transform.localPosition;
        originalRotation = transform.localRotation;

        // Randomize starting phase so multiple objects don't move in exact unison
        float randomStart = Random.Range(0f, Mathf.PI * 2f);
        phaseOffsetY = randomStart;
        phaseOffsetX = organicOffset ? randomStart + 1.1f : randomStart;
        phaseOffsetZ = organicOffset ? randomStart + 2.3f : randomStart;
    }

    void OnDisable()
    {
        // Reset cleanly back to the starting transform when disabled
        transform.localPosition = originalPosition;
        transform.localRotation = originalRotation;
    }

    void Update()
    {
        // Advance wave timer smoothly
        waveTime += Time.deltaTime * shakeSpeed;

        // Calculate smooth oscillating waves (-1 to 1 range) that never stall in the middle
        float waveX = Mathf.Sin(waveTime + phaseOffsetX);
        float waveY = Mathf.Sin(waveTime + phaseOffsetY);
        float waveZ = Mathf.Sin(waveTime + phaseOffsetZ);

        // Apply positional movement relative to starting position
        Vector3 posOffset = new Vector3(
            waveX * shakeAmount.x,
            waveY * shakeAmount.y,
            waveZ * shakeAmount.z
        );
        transform.localPosition = originalPosition + posOffset;

        // Apply rotational movement if enabled
        if (shakeRotation)
        {
            Vector3 rotOffset = new Vector3(
                waveY * rotationAmount.x,
                waveZ * rotationAmount.y,
                waveX * rotationAmount.z
            );
            transform.localRotation = originalRotation * Quaternion.Euler(rotOffset);
        }
    }
}