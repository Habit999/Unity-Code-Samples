using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class SoundFXManager : MonoBehaviour
{
    public static SoundFXManager Instance { get; private set; }

    [SerializeField] private AudioSource soundFXPrefab;
    [Space(20)]
    [SerializeField] private float audioSourcePositionUpdateInterval = 0.1f;

    private Dictionary<int, AudioSource> audioSourcePool = new Dictionary<int, AudioSource>();
    private int nextAudioSourceId = 0;

    private Dictionary<AudioSource[], Transform> fixedTargetAudioSources = new Dictionary<AudioSource[], Transform>();

    private float timeSinceLastSourceUpdate = 0f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        timeSinceLastSourceUpdate += Time.deltaTime;
        if (timeSinceLastSourceUpdate >= audioSourcePositionUpdateInterval)
        {
            UpdateAudioSourcePositions();
            timeSinceLastSourceUpdate = 0f;
        }
    }

    private void UpdateAudioSourcePositions()
    {
        foreach (var kvp in fixedTargetAudioSources)
        {
            AudioSource[] audioSourceObjects = kvp.Key;
            Transform targetTransform = kvp.Value;
            if (audioSourceObjects != null && targetTransform != null)
            {
                foreach (var source in audioSourceObjects)
                {
                    if (source != null)
                    {
                        source.transform.position = targetTransform.position;
                    }
                }
            }
        }
    }

    // Singleton instance
    public int PlaySoundFX(AudioClip clip, Vector3 position, float volume, bool destroyOnComplete)
    {
        AudioSource soundFX = Instantiate(soundFXPrefab, position, Quaternion.identity, transform);
        soundFX.clip = clip;
        soundFX.volume = volume;
        soundFX.Play();
        if (destroyOnComplete)
        {
            Destroy(soundFX.gameObject, clip.length);
            return -1;
        }
        else
        {
            soundFX.loop = true;
            audioSourcePool.Add(nextAudioSourceId, soundFX);
            nextAudioSourceId++;
            return nextAudioSourceId - 1;
        }
    }

    // Overloaded method to play sound FX at a target transform
    public int PlaySoundFX(AudioClip clip, Transform target, float volume, bool destroyOnComplete)
    {
        AudioSource soundFX = Instantiate(soundFXPrefab, target.position, Quaternion.identity, transform);
        fixedTargetAudioSources.Add(new AudioSource[] { soundFX }, target);
        soundFX.clip = clip;
        soundFX.volume = volume;
        soundFX.Play();
        if (destroyOnComplete)
        {
            Destroy(soundFX.gameObject, clip.length);
            return -1;
        }
        else
        {
            soundFX.loop = true;
            audioSourcePool.Add(nextAudioSourceId, soundFX);
            nextAudioSourceId++;
            return nextAudioSourceId - 1;
        }
    }

    // Overloaded method to play sound FX at a target transform using an AudioSource
    public int PlaySoundFX(AudioSource audioSource, Transform target, bool destroyOnComplete)
    {
        AudioSource soundFX = Instantiate(audioSource, target.position, Quaternion.identity, transform);
        fixedTargetAudioSources.Add(new AudioSource[] { soundFX }, target);
        soundFX.Play();
        if (destroyOnComplete)
        {
            Destroy(soundFX.gameObject, soundFX.clip.length);
            return -1;
        }
        else
        {
            soundFX.loop = true;
            audioSourcePool.Add(nextAudioSourceId, soundFX);
            nextAudioSourceId++;
            return nextAudioSourceId - 1;
        }
    }

    // Overloaded method to play grouped audio sources at a target transform
    public int[] PlaySoundFX(AudioSource[] audioSourceGroup, Transform target, bool destroyOnComplete)
    {

        AudioSource[] soundFXGroup = new AudioSource[audioSourceGroup.Length];
        for (int i = 0; i < audioSourceGroup.Length; i++)
        {
            soundFXGroup[i] = Instantiate(audioSourceGroup[i], target.position, Quaternion.identity, transform);
            soundFXGroup[i].Play();
        }
        fixedTargetAudioSources.Add(soundFXGroup, target);
        if (destroyOnComplete)
        {
            foreach (var soundFX in soundFXGroup)
            {
                Destroy(soundFX.gameObject, soundFX.clip.length);
            }
            return new int[] { -1 };
        }
        else
        {
            int[] audioSourceIDs = new int[soundFXGroup.Length];
            int index = 0;
            foreach (var soundFX in soundFXGroup)
            {
                soundFX.loop = true;
                audioSourcePool.Add(nextAudioSourceId, soundFX);
                audioSourceIDs[index] = nextAudioSourceId;
                index++;
                nextAudioSourceId++;
            }
            return audioSourceIDs;
        }
    }

    // Overloaded method to play sound FX at a target transform using an AudioSource, with volume control
    public int PlaySoundFX(AudioSource audioSource, Transform target, float volume, bool destroyOnComplete)
    {
        AudioSource soundFX = Instantiate(audioSource, target.position, Quaternion.identity, transform);
        fixedTargetAudioSources.Add(new AudioSource[] { soundFX }, target);
        soundFX.volume = volume;
        soundFX.Play();
        if (destroyOnComplete)
        {
            Destroy(soundFX.gameObject, soundFX.clip.length);
            return -1;
        }
        else
        {
            soundFX.loop = true;
            audioSourcePool.Add(nextAudioSourceId, soundFX);
            nextAudioSourceId++;
            return nextAudioSourceId - 1;
        }
    }

    // Overloaded method to play grouped audio sources at a target transform, with volume control
    public int[] PlaySoundFX(AudioSource[] audioSourceGroup, Transform target, float volume, bool destroyOnComplete)
    {

        AudioSource[] soundFXGroup = new AudioSource[audioSourceGroup.Length];
        for(int i = 0; i < audioSourceGroup.Length; i++)
        {
            soundFXGroup[i] = Instantiate(audioSourceGroup[i], target.position, Quaternion.identity, transform);
            soundFXGroup[i].Play();
            soundFXGroup[i].volume = volume;
        }
        fixedTargetAudioSources.Add(soundFXGroup, target);
        if (destroyOnComplete)
        {
            foreach (var soundFX in soundFXGroup)
            {
                Destroy(soundFX.gameObject, soundFX.clip.length);
            }
            return new int[] { -1 };
        }
        else
        {
            int[] audioSourceIDs = new int[soundFXGroup.Length];
            int index = 0;
            foreach (var soundFX in soundFXGroup)
            {
                soundFX.loop = true;
                audioSourcePool.Add(nextAudioSourceId, soundFX);
                audioSourceIDs[index] = nextAudioSourceId;
                index++;
                nextAudioSourceId++;
            }
            return audioSourceIDs;
        }
    }

    // Stop a sound FX by its audio source ID
    public void StopSoundFX(int audioSourceID)
    {
        if (audioSourcePool.TryGetValue(audioSourceID, out AudioSource audioSource))
        {
            if (audioSource != null)
            {
                Destroy(audioSource.gameObject);
                audioSourcePool.Remove(audioSourceID);
            }
        }
    }

    // Stop multiple sound FX by their audio source IDs
    public void StopSoundFX(int[] audioSourceIDs)
    {
        foreach (var audioSourceID in audioSourceIDs)
        {
            if (audioSourcePool.TryGetValue(audioSourceID, out AudioSource audioSource))
            {
                if (audioSource != null)
                {
                    Destroy(audioSource.gameObject);
                    audioSourcePool.Remove(audioSourceID);
                }
            }
        }
    }

    public void AdjustSFXVolumeByID(int audioSourceID, float volume)
    {
        if (audioSourcePool.TryGetValue(audioSourceID, out AudioSource audioSource))
        {
            if (audioSource != null)
            {
                audioSource.volume = volume;
            }
        }
    }

    public void AdjustSFXVolumeByID(int[] audioSourceID, float volume)
    {
        foreach (var id in audioSourceID)
        {
            if (audioSourcePool.TryGetValue(id, out AudioSource audioSource))
            {
                if (audioSource != null)
                {
                    audioSource.volume = volume;
                }
            }
        }
    }
}
