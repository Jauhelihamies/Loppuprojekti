using System.Collections;
using UnityEngine;

public class PipeRotator : MonoBehaviour
{
    [Header("Rotaatioarvot (Inspectorin Transform-arvot)")]
    [Tooltip("Alkuperäinen asento (kuva 1)")]
    public Vector3 initialEulerAngles = new Vector3(-78.14f, -148.178f, 96.0f);

    [Tooltip("Muutettu asento (kuva 2)")]
    public Vector3 rotatedEulerAngles = new Vector3(-93.439f, -120.977f, 68.716f);

    [Header("Nopeus")]
    public float rotationSpeed = 250f;

    private Quaternion initialRotation;
    private Quaternion rotatedRotation;
    private bool isRotated = false;
    private Coroutine rotateCoroutine;

    void Start()
    {
        // Muuntaa syötetyt X, Y, Z -luvut tarkaksi Quaternion-muodoksi
        initialRotation = Quaternion.Euler(initialEulerAngles);
        rotatedRotation = Quaternion.Euler(rotatedEulerAngles);

        // Varmistaa, että putki alkaa täsmälleen alkuperäisestä asennosta
        transform.localRotation = initialRotation;
    }

    // Kutsuttava funktio: vaihtaa asentoa edestakaisin
    public void TogglePipe()
    {
        isRotated = !isRotated;
        Quaternion target = isRotated ? rotatedRotation : initialRotation;

        if (rotateCoroutine != null)
        {
            StopCoroutine(rotateCoroutine);
        }
        rotateCoroutine = StartCoroutine(AnimateRotation(target));
    }

    // Kutsuttava funktio: palauttaa putken aina lähtöasentoon
    public void ResetPipe()
    {
        isRotated = false;

        if (rotateCoroutine != null)
        {
            StopCoroutine(rotateCoroutine);
        }
        rotateCoroutine = StartCoroutine(AnimateRotation(initialRotation));
    }

    private IEnumerator AnimateRotation(Quaternion targetRotation)
    {
        while (Quaternion.Angle(transform.localRotation, targetRotation) > 0.1f)
        {
            transform.localRotation = Quaternion.RotateTowards(
                transform.localRotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
            yield return null;
        }

        transform.localRotation = targetRotation;
    }
}
