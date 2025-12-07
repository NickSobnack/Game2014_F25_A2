using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public enum SampleRateDivisor : ushort
{
    Four = 4,
    Six = 6,
    Eight = 8,
    Twelve = 12,
    Sixteen = 16,
    TwentyFour = 24,
    ThirtyTwo = 32
}

[ System.Serializable]
public struct Song
{
    public AudioClip intro;
    public AudioClip loop;
    public SampleRateDivisor sampleRateDivisor;
}

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    [SerializeField] private Song[] music;
    [SerializeField] private AudioClip[] oneShot;
    private AudioSource sfxSource;
    private AudioSource musicSource;
    private AudioSource introSource;
    
    
    [SerializeField] private int sceneSongIndex = 1;
    [SerializeField, Range(0, 1)] private float volSFX = 0.75f, volBGM = 0.25f;
    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogError("Attempted to instantiate SoundManager(Singleton Pattern)");
            Destroy(gameObject);
            return;
        }
        
        instance = this;
        
        Initialize();
    }

    private void Initialize()
    {
        Debug.Log("Initializing SoundManager.");
        sfxSource = gameObject.AddComponent<AudioSource>();
        musicSource = gameObject.AddComponent<AudioSource>();
        introSource = gameObject.AddComponent<AudioSource>();

        if (PlayerPrefs.HasKey("MusicVolume"))
        {
            volBGM = PlayerPrefs.GetFloat("MusicVolume");
            volSFX = PlayerPrefs.GetFloat("SFXVolume");
        }
        
        sfxSource.volume = volSFX;
        musicSource.volume = volBGM;
        introSource.volume = volBGM;
        musicSource.loop = true;
        introSource.loop = false;
        
        PlayMusic(sceneSongIndex);
        Debug.Log("SoundManager initialized.");
    }

    public void PlaySoundFX(int soundIndex)
    {
        sfxSource.PlayOneShot(oneShot[soundIndex]);
    }
    
    public void PlayMusic(int soundIndex)
    {
        StartCoroutine(PlayNewSong(soundIndex));
    }

    IEnumerator PlayNewSong(int soundIndex) {
        introSource.Stop();
        introSource.clip = music[soundIndex].intro;
        introSource.Play();
        
        int introSamples = music[soundIndex].intro.samples;
        int sampleRate = music[soundIndex].intro.frequency;
        
        while (introSource.timeSamples < introSamples - sampleRate / (int)music[soundIndex].sampleRateDivisor) yield return null;
        
        musicSource.Stop();
        musicSource.clip = music[soundIndex].loop;
        musicSource.Play();
    }

    private void SaveVolumes()
    {
        PlayerPrefs.SetFloat("SFXVolume", volSFX);
        PlayerPrefs.SetFloat("MusicVolume", volBGM);
    }
    
    public void SetMusicVolume(float volume)
    {
        volBGM = volume;
        musicSource.volume = volBGM;
        introSource.volume = volBGM;
        SaveVolumes();
    }
    
    public void SetSFXVolume(float volume)
    {
        volSFX = volume;
        sfxSource.volume = volSFX;
        SaveVolumes();
    }

}