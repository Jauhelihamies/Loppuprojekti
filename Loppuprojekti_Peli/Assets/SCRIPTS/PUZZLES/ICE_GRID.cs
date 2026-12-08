using UnityEngine;

public class IceGridSpawner : MonoBehaviour
{
    [Header("Prefabit")]
    [Tooltip("Oikea j‰‰kuutio (jonka sis‰ll‰ on esine ja tagi ICE)")]
    public GameObject realIcePrefab;

    [Tooltip("V‰‰r‰ j‰‰kuutio (tyhj‰ ja tagi FAKE_ICE)")]
    public GameObject fakeIcePrefab;

    [Header("Ruudukon koko (kuutioiden m‰‰r‰)")]
    [Tooltip("Kuinka monta kuutiota rinnakkain (X-akseli)")]
    public int columns = 4;

    [Tooltip("Kuinka monta kuutiota p‰‰llekk‰in (Y-akseli)")]
    public int rows = 3;

    [Tooltip("Kuinka monta kerrosta syvyyssuunnassa (Z-akseli, 1 = pelkk‰ sein‰m‰)")]
    public int depth = 1;

    [Header("V‰listys")]
    [Tooltip("Yhden kuution koko + pieni rako (esim. jos kuutio on 1x1x1, laita 1.05)")]
    public Vector3 spacing = new Vector3(1.05f, 1.05f, 1.05f);

    void Start()
    {
        SpawnIceGrid();
    }

    public void SpawnIceGrid()
    {
        if (realIcePrefab == null || fakeIcePrefab == null)
        {
            Debug.LogWarning("Aseta sek‰ Real Ice Prefab ett‰ Fake Ice Prefab Inspectorissa!");
            return;
        }

        // Lasketaan kuutioiden kokonaism‰‰r‰
        int totalCubes = columns * rows * depth;
        if (totalCubes <= 0) return;

        // Arvotaan t‰sm‰lleen yksi indeksi, johon oikea kuutio tulee
        int winningIndex = Random.Range(0, totalCubes);
        int currentIndex = 0;

        for (int z = 0; z < depth; z++)
        {
            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < columns; x++)
                {
                    // Lasketaan paikallinen sijainti suhteessa t‰h‰n objektiin
                    Vector3 localPos = new Vector3(
                        x * spacing.x,
                        y * spacing.y,
                        z * spacing.z
                    );

                    // Muutetaan sijainti maailman koordinaateiksi (huomioi spawnerin k‰‰ntˆkulman!)
                    Vector3 spawnPos = transform.TransformPoint(localPos);

                    // Valitaan oikea prefab vain arvotulle indeksille
                    GameObject prefabToSpawn = (currentIndex == winningIndex) ? realIcePrefab : fakeIcePrefab;

                    // Luodaan kuutio ja asetetaan se t‰m‰n objektin lapseksi siisteyden vuoksi
                    Instantiate(prefabToSpawn, spawnPos, transform.rotation, transform);

                    currentIndex++;
                }
            }
        }
    }
}
