using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IceGridSpawner : MonoBehaviour
{
    [Header("Prefabit")]
    public GameObject realIcePrefab;
    public GameObject fakeIcePrefab;

    [Header("Ruudukon koko (kuutioiden m‰‰r‰)")]
    public int columns = 4;
    public int rows = 3;
    public int depth = 1;

    [Header("V‰listys")]
    [Tooltip("Yhden kuution koko + pieni rako (esim. 1.02)")]
    public Vector3 spacing = new Vector3(1.02f, 1.02f, 1.02f);

    [Header("Vakautus")]
    [Tooltip("Kuinka monta sekuntia kuutiot pidet‰‰n paikoillaan spawnin j‰lkeen")]
    public float freezeTimeOnSpawn = 0.5f;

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

        int totalCubes = columns * rows * depth;
        if (totalCubes <= 0) return;

        int winningIndex = Random.Range(0, totalCubes);
        int currentIndex = 0;

        List<Rigidbody> spawnedRigidbodies = new List<Rigidbody>();

        for (int z = 0; z < depth; z++)
        {
            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < columns; x++)
                {
                    Vector3 localPos = new Vector3(
                        x * spacing.x,
                        y * spacing.y,
                        z * spacing.z
                    );

                    Vector3 spawnPos = transform.TransformPoint(localPos);
                    GameObject prefabToSpawn = (currentIndex == winningIndex) ? realIcePrefab : fakeIcePrefab;

                    GameObject cube = Instantiate(prefabToSpawn, spawnPos, transform.rotation, transform);

                    // Haetaan Rigidbody ja vakautetaan se
                    Rigidbody rb = cube.GetComponent<Rigidbody>();
                    if (rb != null)
                    {
                        rb.linearVelocity = Vector3.zero;
                        rb.angularVelocity = Vector3.zero;
                        rb.isKinematic = true; // Lukitaan fysiikka hetkeksi
                        spawnedRigidbodies.Add(rb);
                    }

                    currentIndex++;
                }
            }
        }

        // Vapautetaan fysiikat pienen hetken kuluttua ja laitetaan kuutiot "nukkumaan"
        StartCoroutine(StabilizeCubesRoutine(spawnedRigidbodies));
    }

    private IEnumerator StabilizeCubesRoutine(List<Rigidbody> rigidbodies)
    {
        yield return new WaitForSeconds(freezeTimeOnSpawn);

        foreach (Rigidbody rb in rigidbodies)
        {
            if (rb != null)
            {
                rb.isKinematic = false;
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                rb.Sleep(); // Pakottaa fysiikkamoottorin pit‰m‰‰n kuution paikallaan kosketukseen asti
            }
        }
    }
}
