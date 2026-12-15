using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class HorrorEasterEgg : MonoBehaviour
{
    [Header("Hirviön asetukset")]
    public GameObject monsterPrefab;
    public Transform spawnPoint;
    [Tooltip("Viive sekunteina filtterin alkamisesta ennen kuin hirviö ilmestyy")]
    public float monsterSpawnDelay = 1.5f;

    [Header("Global Volume -filtterit")]
    public Volume normalVolume;
    public Volume horrorVolume;
    public float fadeDuration = 3.0f;

    [Header("Lisäpelottelut (Valinnaiset)")]
    public Camera playerCamera;
    public float horrorFOV = 45f;
    public bool useHorrorFog = true;
    public Color horrorFogColor = new Color(0.15f, 0.0f, 0.0f);
    public float horrorFogDensity = 0.12f;

    [Header("Äänitehosteet")]
    [Tooltip("Ääni joka soi heti kun maailma alkaa muuttua")]
    public AudioSource ambienceScareAudio;
    [Tooltip("Ääni joka soi kun hirviö lopulta spawnaa")]
    public AudioSource monsterSpawnAudio;

    private float originalFOV;
    private Color originalFogColor;
    private float originalFogDensity;
    private static int Close = 0;

    void Start()
    {
        if (normalVolume != null) normalVolume.weight = 1f;
        if (horrorVolume != null) horrorVolume.weight = 0f;

        if (playerCamera != null) originalFOV = playerCamera.fieldOfView;
        originalFogColor = RenderSettings.fogColor;
        originalFogDensity = RenderSettings.fogDensity;
    }
    public void EventIsClose()
    {
        Close++;

        if (Close == 3)
        {
            TriggerHorrorEvent();
        }
    }


    public void TriggerHorrorEvent()
    {
        if (ambienceScareAudio != null) ambienceScareAudio.Play();

        StartCoroutine(FadeEnvironment());
        StartCoroutine(SpawnMonsterWithDelay());
    }

    private IEnumerator SpawnMonsterWithDelay()
    {
        yield return new WaitForSeconds(monsterSpawnDelay);

        if (monsterPrefab != null && spawnPoint != null)
        {
            Instantiate(monsterPrefab, spawnPoint.position, spawnPoint.rotation);
        }

        if (monsterSpawnAudio != null) monsterSpawnAudio.Play();
    }

    private IEnumerator FadeEnvironment()
    {
        float elapsedTime = 0f;
        if (horrorVolume != null) horrorVolume.gameObject.SetActive(true);
        if (useHorrorFog) RenderSettings.fog = true;

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / fadeDuration);

            if (normalVolume != null) normalVolume.weight = Mathf.Lerp(1f, 0f, t);
            if (horrorVolume != null) horrorVolume.weight = Mathf.Lerp(0f, 1f, t);

            // Klaustrofobinen kameran zoomaus
            if (playerCamera != null)
            {
                playerCamera.fieldOfView = Mathf.Lerp(originalFOV, horrorFOV, t);
            }

            // Sumun tihentyminen
            if (useHorrorFog)
            {
                RenderSettings.fogColor = Color.Lerp(originalFogColor, horrorFogColor, t);
                RenderSettings.fogDensity = Mathf.Lerp(originalFogDensity, horrorFogDensity, t);
            }

            yield return null;
        }
    }
}
