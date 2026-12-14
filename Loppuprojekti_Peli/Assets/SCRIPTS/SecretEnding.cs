using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI; // Tarvitaan Image-komponenttia varten

public class SecretEnding : MonoBehaviour
{
    [Header("Scene Settings")]
    public string LevelName;

    [Header("Fade Settings")]
    public Image whiteFadeImage;         // Valkoinen UI Image suoraan Canvasilta
    public float fadeDuration = 2.0f;    // Kauanko h‰ivytys kest‰‰ (sekunteina)
    public float delayBeforeLoad = 0.5f; // Lis‰viive valkoisen ruudun j‰lkeen

    [Header("Audio Settings")]
    public AudioSource audioSource;      // Objekti, joka toistaa ‰‰nen
    public AudioClip secretSound;        // Toistettava ‰‰nitiedosto

    private bool isTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player") && !isTriggered)
        {
            isTriggered = true;
            StartCoroutine(TriggerEndingSequence());
        }
    }

    private IEnumerator TriggerEndingSequence()
    {
        // 1. Soitetaan ‰‰ni
        if (audioSource != null && secretSound != null)
        {
            audioSource.PlayOneShot(secretSound);
        }

        // 2. H‰ivytet‰‰n Image valkoiseksi
        if (whiteFadeImage != null)
        {
            // Varmistetaan, ett‰ kuva on p‰‰ll‰
            whiteFadeImage.gameObject.SetActive(true);

            // Otetaan talteen nykyinen v‰ri (pit‰isi olla valkoinen)
            Color fadeColor = whiteFadeImage.color;
            fadeColor.a = 0f; // Aloitetaan t‰ysin l‰pin‰kyv‰n‰
            whiteFadeImage.color = fadeColor;

            float elapsedTime = 0f;
            while (elapsedTime < fadeDuration)
            {
                elapsedTime += Time.deltaTime;
                // Muutetaan pelk‰st‰‰n v‰rin Alpha-arvoa (0 -> 1)
                fadeColor.a = Mathf.Clamp01(elapsedTime / fadeDuration);
                whiteFadeImage.color = fadeColor;
                yield return null;
            }

            // Varmistetaan lopuksi t‰ysi peitt‰vyys
            fadeColor.a = 1f;
            whiteFadeImage.color = fadeColor;
        }

        // 3. Odotetaan lis‰viive
        yield return new WaitForSeconds(delayBeforeLoad);

        // 4. Ladataan uusi scene
        SceneManager.LoadScene(LevelName);
    }
}
