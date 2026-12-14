using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class PuzzleManager : MonoBehaviour
{
    [SerializeField] private List<PuzzleScript> puzzleScripts;
    private bool tehty = false; //onko jo anettu kuula?

    //varastin toisesta koodista, koska en jaksa teh‰ j‰rkev‰sti
    [SerializeField] private GameObject prefabToSpawn; // Ved‰ prefabi t‰h‰n
    [SerializeField] private Transform spawnPoint;     // Ved‰ tyhj‰ GameObject t‰h‰n Inspectorissa

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;  // Ved‰ AudioSource-komponentti t‰h‰n
    [SerializeField] private AudioClip spawnSound;     // Ved‰ ‰‰nitiedosto t‰h‰n


    //Katsoo onko puzzle tehty ja laukaisee toisen koodin, joka antaa pelaajalle kuulan.
    private void Start()
    {
        puzzleScripts = new List<PuzzleScript>();
        GameObject[] rootObjects = SceneManager.GetActiveScene().GetRootGameObjects();
        foreach (GameObject ro in rootObjects)
        {
            PuzzleScript[] puzzles = ro.GetComponentsInChildren<PuzzleScript>();
            puzzleScripts.AddRange(puzzles);
        }
        foreach (PuzzleScript p in puzzleScripts)
        {
            //Kytke tapahtumaan funktio
            p.SolvedAllAction += PuzzleTehty;
        }
    }

    /// <summary>
    /// Laukaisee, jos puzzle skripti on ratkaistu.
    /// </summary>
    private void PuzzleTehty()
    {
        Debug.Log("Manager sai viestin!");
        //tarkista ett‰ onko kuula jo annettu
        if (!tehty)
        {
            //anna kuula
            tehty = true;

            //varastin t‰n spawnrewardista, koska en jaks teh‰ j‰rkev‰sti
            Instantiate(prefabToSpawn, spawnPoint.position, spawnPoint.rotation);

            // Soitetaan ‰‰ni kerran (OneShot), jos ‰‰ni ja l‰hde on asetettu
            if (audioSource != null && spawnSound != null)
            {
                audioSource.PlayOneShot(spawnSound);
            }
        }
    }
}
