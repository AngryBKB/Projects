using System.Collections.Generic;
using UnityEngine;

public class AudioManager : Singleton<AudioManager> {
    private GameObject gameObject;
    private readonly List<AudioSource> audioSourcess = new List<AudioSource>();

    private AudioManager() {
        
    }

    public override void OnSingletonInit() {
        base.OnSingletonInit();

        gameObject = GameObject.Find("AudioManager");
        if (gameObject == null) {
            gameObject = new GameObject("AudioManager");
        }

        Object.DontDestroyOnLoad(gameObject);
        //gameObject.hideFlags = HideFlags.HideInHierarchy;
        gameObject.GetComponents(audioSourcess);

        if (audioSourcess.Count == 0) {
            audioSourcess.Add(gameObject.AddComponent<AudioSource>());
        }

        audioSourcess[0].loop = true;
    }

    public float BGMVolume {
        get { return audioSourcess[0].volume; }
        set { audioSourcess[0].volume = value; }
    }

    public void PlayBGM(string filename, float volume = 1) {
        AudioClip clip = ResourcesManager.Load<AudioClip>(filename);
        PlayBGM(clip, volume);
    }

    public void PlayBGM(AudioClip clip, float volume = 1) {
        if (clip == null) {
            return;
        }

        AudioSource audioSource = audioSourcess[0];
        audioSource.volume = volume;
        if (audioSource.clip != null && audioSource.clip.name == clip.name) {
            return;
        }
        
        audioSource.Stop();
        audioSource.clip = clip;
        audioSource.Play();
    }

    public void StopBGM() {
        AudioSource audioSource = audioSourcess[0];
        audioSource.Stop();
        audioSource.clip = null;
    }

    public void PlayEffect(string filename, float volume = 1) {
        AudioClip clip = ResourcesManager.Load<AudioClip>(filename);
        PlayEffect(clip, volume);
    }

    public void PlayEffect(AudioClip clip, float volume = 1) {
        if (clip == null) {
            return;
        }

        AudioSource audioSource = GetUnusedAudioSource();
        audioSource.clip = clip;
        audioSource.PlayOneShot(clip, volume);
    }

    private AudioSource GetUnusedAudioSource() {
        AudioSource audioSource = null;
        for (int i = 1; i < audioSourcess.Count; i++) {
            if (!audioSourcess[i].isPlaying) {
                audioSource = audioSourcess[i];
            }
        }

        if (audioSource == null) {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSourcess.Add(audioSource);
        }
        
        return audioSource;
    }
}