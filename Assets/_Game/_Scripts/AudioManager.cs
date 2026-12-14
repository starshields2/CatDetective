using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance { get; private set; }

    [SerializeField] private GameObject musicSource;
    [SerializeField] private GameObject sfxSource;

    private AudioSource music;
    private AudioSource sfx;
    
    public AudioMixer audioMixer;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        GameObject musicObject = Instantiate(musicSource, transform);
        GameObject sfxObject = Instantiate(sfxSource, transform);

        music = musicObject.GetComponent<AudioSource>();
        sfx = sfxObject.GetComponent<AudioSource>();
        
        DontDestroyOnLoad(gameObject);
        DontDestroyOnLoad(musicObject);
        DontDestroyOnLoad(sfxObject);
    }
    

    public void SetVolume(string mixerName, float volume)
    {
        volume = Mathf.Log10(volume/100) * 20f;
        audioMixer.SetFloat(mixerName, volume);
    }

    public void PlaySfx(AudioClip clip)
    {
        if (!clip) return;
        sfx.PlayOneShot(clip);
    }

    public void PlayMusic(AudioClip clip)
    {
        if (music.clip == clip) return;
        music.clip = clip;
        music.Play();
    }

    public IEnumerator Crossfade(AudioClip next, float time)
    {
        float start = music.volume;
        for (float t = 0; t < time; t += Time.deltaTime)
        {
            music.volume = Mathf.Lerp(start, 0f, t / time);
            yield return null;
        }
        music.clip = next;
        music.Play();
        for (float t = 0; t < time; t += Time.deltaTime)
        {
            music.volume = Mathf.Lerp(0f, start, t / time);
            yield return null;
        }
    }
}
