using System.Collections;
using UnityEngine;

public class OneRotator : MonoBehaviour
{
    [Header("Kääntöasetukset")]
    [Tooltip("Kääntökulma asteina (käytä miinusmerkkiä vastakkaiseen suuntaan)")]
    public float rotationAngle = 90f;

    [Tooltip("Paikallinen akseli, jonka ympäri pyöritään (esim. Z = (0,0,1) tai Y = (0,1,0))")]
    public Vector3 localRotationAxis = new Vector3(0f, 0f, 1f);

    [Tooltip("Käännön nopeus (astetta sekunnissa)")]
    public float rotationSpeed = 250f;

    private Quaternion initialRotation;
    private Quaternion rotatedRotation;
    private bool isRotated = false;
    private Coroutine rotateCoroutine;

    void Start()
    {
        // Tallentaa putken alkuasennon ja laskee kohdeasennon suoraan Quaternion-muodossa
        initialRotation = transform.localRotation;
        rotatedRotation = initialRotation * Quaternion.AngleAxis(rotationAngle, localRotationAxis.normalized);
    }

    // Kutsuttava funktio: vaihtaa asentoa edestakaisin (A <-> B)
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

    // Kutsuttava funktio: palauttaa putken aina lähtöasentoon (esim. Resetin yhteydessä)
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
