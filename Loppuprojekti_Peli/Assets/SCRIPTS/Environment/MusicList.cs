using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class RandomMusicPlaylist : MonoBehaviour
{
    [Header("Drag your raw sound files here")]
    [SerializeField] private AudioClip[] playlist;

    [Header("Playback Settings")]
    [SerializeField] private bool playOnStart = true;
    [SerializeField] private bool avoidImmediateRepeats = true;

    private AudioSource audioSource;
    private int lastIndex = -1;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false; // We handle moving to the next track ourselves
    }

    private void Start()
    {
        if (playOnStart && playlist.Length > 0)
        {
            PlayNextRandomTrack();
        }
    }

    private void Update()
    {
        if (playlist == null || playlist.Length == 0) return;

        // When the current track finishes, pick and play another one
        if (!audioSource.isPlaying)
        {
            PlayNextRandomTrack();
        }
    }

    public void PlayNextRandomTrack()
    {
        if (playlist == null || playlist.Length == 0)
        {
            Debug.LogWarning("Playlist is empty! Add AudioClips in the Inspector.");
            return;
        }

        int nextIndex = Random.Range(0, playlist.Length);

        // If there are 2+ songs, try not to pick the exact same song twice in a row
        if (avoidImmediateRepeats && playlist.Length > 1)
        {
            while (nextIndex == lastIndex)
            {
                nextIndex = Random.Range(0, playlist.Length);
            }
        }

        lastIndex = nextIndex;
        audioSource.clip = playlist[nextIndex];
        audioSource.Play();
    }
}