using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    [Header("Music Settings")]
    public AudioSource musicSource;
    public float normalMusicVolume = 0.5f;
    public float duckedMusicVolume = 0.15f;

    [Header("Effect Settings")]
    public float volumeDuckDuration = 0.2f;

    private Coroutine volumeRoutine;
    private List<AudioSource> activeEffects = new List<AudioSource>();

    private static AudioManager instance;
    public static AudioManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindObjectOfType<AudioManager>();
                if (instance == null)
                {
                    GameObject go = new GameObject("AudioManager");
                    instance = go.AddComponent<AudioManager>();
                }
            }
            return instance;
        }
    }

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        if (musicSource == null)
            musicSource = GetComponent<AudioSource>();

        if (musicSource != null)
            musicSource.volume = normalMusicVolume;
    }

    public void PlayMusic(AudioClip clip, float volume = 0.5f, bool loop = true)
    {
        if (clip == null)
        {
            return;
        }

        if (musicSource == null)
        {
            Debug.LogWarning("MusicSource is null");
            return;
        }

        musicSource.Stop();
        musicSource.clip = clip;
        musicSource.volume = volume;
        musicSource.loop = loop;
        musicSource.Play();
    }

    public void PlayEffect(AudioClip clip, float volume = 1f)
    {
        if (clip == null)
        {
            Debug.LogWarning("Empty AudioClip");
            return;
        }

        GameObject tempGO = new GameObject("TempAudio_" + clip.name);
        AudioSource tempSource = tempGO.AddComponent<AudioSource>();
        tempSource.clip = clip;
        tempSource.volume = volume;
        tempSource.spatialBlend = 0f;
        tempSource.Play();

        activeEffects.Add(tempSource);
        DuckMusic();

        Destroy(tempGO, clip.length + 0.1f);
        StartCoroutine(RemoveFromActiveEffects(tempSource, clip.length));
    }

    private IEnumerator RemoveFromActiveEffects(AudioSource source, float delay)
    {
        yield return new WaitForSeconds(delay);
        activeEffects.Remove(source);

        if (activeEffects.Count == 0)
            UnduckMusic();
    }

    private void DuckMusic()
    {
        if (volumeRoutine != null)
            StopCoroutine(volumeRoutine);

        volumeRoutine = StartCoroutine(ChangeMusicVolume(duckedMusicVolume, volumeDuckDuration));
    }

    private void UnduckMusic()
    {
        if (volumeRoutine != null)
            StopCoroutine(volumeRoutine);

        volumeRoutine = StartCoroutine(ChangeMusicVolume(normalMusicVolume, volumeDuckDuration));
    }

    private IEnumerator ChangeMusicVolume(float targetVolume, float duration)
    {
        if (musicSource == null)
            yield break;

        float startVolume = musicSource.volume;
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / duration;
            musicSource.volume = Mathf.Lerp(startVolume, targetVolume, t);
            yield return null;
        }

        musicSource.volume = targetVolume;
        volumeRoutine = null;
    }
}