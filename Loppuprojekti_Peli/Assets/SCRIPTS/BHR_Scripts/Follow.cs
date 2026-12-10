using System.Collections.Generic;
using UnityEngine;

public class Follow : MonoBehaviour
{
    [System.Serializable]
    public class SoundEntry
    {
        public string name;
        public AudioClip clip;

        [Range(0f, 1f)]
        public float volume = 1f;

        [Range(0.1f, 3f)]
        public float pitch = 1f;

        [Tooltip("0 = Pure 2D (plays everywhere), 1 = Pure 3D (fades with distance)")]
        [Range(0f, 1f)]
        public float spatialBlend = 1f;

        public bool loop = true;

        [Header("3D Distance Settings")]
        public float minDistance = 1f;
        public float maxDistance = 25f;

        [HideInInspector]
        public AudioSource source;
    }

    [Header("Target Settings")]
    public bool useTrueCenter = true;

    [Header("Movement & Rotation")]
    public float speed = 5f;
    public bool faceTarget = true;
    public float turnSpeed = 10f;

    [Header("Shake Settings")]
    public float shakeAmount = 0.1f;
    public float shakeSpeed = 25f;

    [Header("Audio Settings")]
    public SoundEntry[] sounds;
    [Range(0f, 1f)]
    public float masterVolume = 1f;
    public bool muteOtherSounds = true;

    private Transform target;
    private Vector3 truePosition;
    private List<AudioSource> myAudioSources = new List<AudioSource>();

    void Start()
    {
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            target = playerObj.transform;
        }

        truePosition = transform.position;

        if (sounds != null)
        {
            foreach (SoundEntry entry in sounds)
            {
                if (entry != null && entry.clip != null)
                {
                    AudioSource newSource = gameObject.AddComponent<AudioSource>();
                    newSource.clip = entry.clip;
                    newSource.loop = entry.loop;
                    newSource.ignoreListenerPause = true;
                    newSource.playOnAwake = false;

                    entry.source = newSource;
                    myAudioSources.Add(newSource);

                    ApplySoundSettings(entry);
                    newSource.Play();
                }
            }
        }

        if (muteOtherSounds)
        {
            MuteAllOtherAudio();
        }
    }

    void Update()
    {
        if (sounds != null)
        {
            foreach (SoundEntry entry in sounds)
            {
                if (entry != null && entry.source != null)
                {
                    ApplySoundSettings(entry);
                }
            }
        }

        if (target == null || Time.timeScale == 0f) return;

        Vector3 destination = useTrueCenter ? GetTargetCenter() : target.position;

        if (faceTarget)
        {
            Vector3 direction = (destination - truePosition).normalized;
            if (direction != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
            }
        }

        truePosition = Vector3.MoveTowards(truePosition, destination, speed * Time.deltaTime);

        if (Vector3.Distance(truePosition, destination) > 0.01f && shakeAmount > 0f)
        {
            float time = Time.time * shakeSpeed;
            float offsetX = (Mathf.PerlinNoise(time, 0f) - 0.5f) * 2f * shakeAmount;
            float offsetY = (Mathf.PerlinNoise(0f, time) - 0.5f) * 2f * shakeAmount;
            float offsetZ = (Mathf.PerlinNoise(time, time) - 0.5f) * 2f * shakeAmount;

            transform.position = truePosition + new Vector3(offsetX, offsetY, offsetZ);
        }
        else
        {
            transform.position = truePosition;
        }
    }

    public void StopAllChaseSounds()
    {
        foreach (AudioSource src in myAudioSources)
        {
            if (src != null) src.Stop();
        }
    }

    private void ApplySoundSettings(SoundEntry entry)
    {
        AudioSource src = entry.source;
        src.volume = entry.volume * masterVolume;
        src.pitch = entry.pitch;
        src.spatialBlend = entry.spatialBlend;
        src.loop = entry.loop;

        if (entry.spatialBlend <= 0.01f)
        {
            src.rolloffMode = AudioRolloffMode.Logarithmic;
        }
        else
        {
            float safeMin = Mathf.Max(0.1f, entry.minDistance);
            float safeMax = Mathf.Max(safeMin + 0.1f, entry.maxDistance);

            src.minDistance = safeMin;
            src.maxDistance = safeMax;

            float normalizedMin = safeMin / safeMax;
            src.rolloffMode = AudioRolloffMode.Custom;
            AnimationCurve linearCurve = AnimationCurve.Linear(normalizedMin, 1f, 1f, 0f);
            src.SetCustomCurve(AudioSourceCurveType.CustomRolloff, linearCurve);
        }
    }

    private void MuteAllOtherAudio()
    {
        AudioSource[] allAudioSources = FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
        foreach (AudioSource source in allAudioSources)
        {
            if (!myAudioSources.Contains(source))
            {
                source.mute = true;
            }
        }
    }

    void OnDestroy()
    {
        if (muteOtherSounds)
        {
            AudioSource[] allAudioSources = FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
            foreach (AudioSource source in allAudioSources)
            {
                if (source != null)
                {
                    source.mute = false;
                }
            }
        }
    }

    private Vector3 GetTargetCenter()
    {
        Renderer targetRenderer = target.GetComponent<Renderer>();
        if (targetRenderer != null) return targetRenderer.bounds.center;

        Collider targetCollider = target.GetComponent<Collider>();
        if (targetCollider != null) return targetCollider.bounds.center;

        return target.position;
    }
}