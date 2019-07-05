using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

public class AudioManager : Manager<AudioManager> {
    private GameObject gameObject;
    private readonly List<AudioSource> audioSourcess = new List<AudioSource>();

    private AudioManager() {
        
    }

    public override void Init(Callback callback, params object[] args) {
        gameObject = args[0] as GameObject;
        if (gameObject == null) {
            gameObject = GameObject.Find("AudioManager");
            if (gameObject == null) {
                gameObject = new GameObject("AudioManager");
            }

            Object.DontDestroyOnLoad(gameObject);
        }
        
        gameObject.GetComponents(audioSourcess);
        if (audioSourcess.Count == 0) {
            audioSourcess.Add(gameObject.AddComponent<AudioSource>());
        }

        AudioSource bgmAudioSource = BGMAudioSource;
        bgmAudioSource.loop = true;
        bgmAudioSource.playOnAwake = true;

        for (int i = 1; i < audioSourcess.Count; i++) {
            audioSourcess[i].loop = false;
            audioSourcess[i].playOnAwake = false;
        }
        
        callback?.Invoke();
    }

    public float BGMVolume {
        get { return BGMAudioSource.volume; }
        set { BGMAudioSource.volume = value; }
    }

    private float effectVolume;
    public float EffectVolume {
        get { return effectVolume; }
        set {
            if (Math.Abs(effectVolume - value) < 0.0001f) {
                return;
            }
            
            effectVolume = value;
            for (int i = 1; i < audioSourcess.Count; i++) {
                audioSourcess[i].volume = effectVolume;
            }
        }
    }

    public void PlayBGM(string filename, float? volume = null) {
        ResourcesManager.Load<AudioClip>(filename, clip => PlayBGM(clip, volume));
    }

    public void PlayBGM(AudioClip clip, float? volume = null) {
        if (clip == null) {
            return;
        }

        AudioSource audioSource = BGMAudioSource;
        if (volume != null) {
            audioSource.volume = volume.Value;
        }

        if (audioSource.clip != null && audioSource.clip.name == clip.name) {
            return;
        }
        
        //audioSource.Stop();
        audioSource.clip = clip;
        audioSource.Play();
    }

    public void ReplayBGM(float? volume = null) {
        AudioSource audioSource = BGMAudioSource;
        AudioClip clip = audioSource.clip;
        if (clip != null) {
            if (volume != null) {
                audioSource.volume = volume.Value;
            }
            
            audioSource.Play();
        }
    }

    public void StopBGM() {
        AudioSource audioSource = BGMAudioSource;
        audioSource.Stop();
        audioSource.clip = null;
    }

    public void MuteBGM() {
        BGMAudioSource.mute = true;
    }

    public void UnmuteBGM() {
        BGMAudioSource.mute = false;
    }

    public void PauseBGM() {
        BGMAudioSource.Pause();
    }

    public void UnPauseBGM() {
        BGMAudioSource.UnPause();
    }

    public void MuteEffect() {
        for (int i = 1; i < audioSourcess.Count; i++) {
            audioSourcess[i].mute = true;
        }
    }

    public void UnmuteEffect() {
        for (int i = 1; i < audioSourcess.Count; i++) {
            audioSourcess[i].mute = false;
        }
    }

    public void PlayEffect(string filename, float? volume = null) {
        ResourcesManager.Load<AudioClip>(filename, clip => PlayEffect(clip, volume));
    }

    public void PlayEffect(AudioClip clip, float? volume = null) {
        if (clip == null) {
            return;
        }

        AudioSource audioSource = GetUnusedAudioSource();
        audioSource.clip = clip;
        audioSource.volume = volume ?? effectVolume;
        audioSource.Play();
    }

    private AudioSource BGMAudioSource {
        get { return audioSourcess[0]; }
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
            audioSource.loop = false;
            audioSource.playOnAwake = false;
            audioSource.volume = EffectVolume;
            audioSourcess.Add(audioSource);
        }
        
        return audioSource;
    }

    public override void Dispose() {
        audioSourcess.Clear();
        gameObject = null;
        
        base.Dispose();
    }
}