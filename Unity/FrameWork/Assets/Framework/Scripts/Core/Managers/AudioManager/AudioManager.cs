using System;
using UnityEngine;
using System.Collections.Generic;
using Object = UnityEngine.Object;

public sealed class AudioManager : Manager<AudioManager> {
    private GameObject gameObject;
    private AudioSource bgmAudioSource;
    private readonly List<AudioSource> effectAudioSources = new List<AudioSource>();

    private bool muteBGM;
    public bool MuteBGM {
        get { return muteBGM;}
        set {
            if (!value.Equals(muteBGM)) {
                muteBGM = value;
                bgmAudioSource.mute = muteBGM;
            }
        }
    }

    private bool muteEffect;
    public bool MuteEffect {
        get { return muteEffect; }
        set {
            if (!value.Equals(muteEffect)) {
                muteEffect = value;
                foreach (var audio in effectAudioSources) {
                    audio.mute = muteEffect;
                }
            }
        }
    }

    private bool pauseBGM;
    public bool PauseBGM {
        get { return pauseBGM; }
        set {
            if (value.Equals(pauseBGM)) {
                pauseBGM = value;
                if (pauseBGM) {
                    bgmAudioSource.Pause();
                }
                else {
                    bgmAudioSource.UnPause();
                }
            }
        }
    }
    
    public float BGMVolume {
        get { return bgmAudioSource.volume; }
        set { bgmAudioSource.volume = value; }
    }

    private float effectVolume;
    public float EffectVolume {
        get { return effectVolume; }
        set {
            if (Math.Abs(effectVolume - value) < 0.0001f) {
                return;
            }
            
            effectVolume = value;
            foreach (var audio in effectAudioSources) {
                audio.volume = effectVolume;
            }
        }
    }

    private AudioManager() {
        
    }

    public override void Init(Callback callback, params object[] args) {
        if (args != null && args.Length > 0) {
            gameObject = args[0] as GameObject;
        }

        if (gameObject == null) {
            gameObject = GameObject.Find("AudioManager");
            if (gameObject == null) {
                gameObject = new GameObject("AudioManager");
            }

            Object.DontDestroyOnLoad(gameObject);
        }
        
        gameObject.GetComponents(effectAudioSources);
        if (effectAudioSources.Count == 0) {
            bgmAudioSource = gameObject.AddComponent<AudioSource>();
        }
        else {
            bgmAudioSource = effectAudioSources[0];
            effectAudioSources.RemoveAt(0);
        }
        
        bgmAudioSource.loop = true;
        bgmAudioSource.playOnAwake = true;

        foreach (var audio in effectAudioSources) {
            audio.loop = false;
            audio.playOnAwake = false;
        }

        BGMVolume = 1.0f;
        EffectVolume = 1.0f;
        callback?.Invoke();
    }
    
    public void PlayBGM(string filename, float? volume = null) {
        if (MuteBGM) {
            return;
        }

        ResourcesManager.Load<AudioClip>(filename, obj =>  PlayBGM((AudioClip)obj, volume));
    }

    public void PlayBGM(AudioClip clip, float? volume = null) {
        if (MuteBGM) {
            return;
        }
        
        if (clip == null) {
            throw new ArgumentNullException();
        }

        AudioSource audioSource = bgmAudioSource;
        if (volume != null) {
            audioSource.volume = volume.Value;
        }

        if (audioSource.clip != null) {
            if (audioSource.clip.name == clip.name) {
                return;
            }

            ResourcesManager.Instance.Unload(audioSource.clip);
        }
        
        audioSource.clip = clip;
        audioSource.Play();
    }

    public void ReplayBGM(float? volume = null) {
        if (MuteBGM) {
            return;
        }

        AudioSource audioSource = bgmAudioSource;
        AudioClip clip = audioSource.clip;
        if (clip != null) {
            if (volume != null) {
                audioSource.volume = volume.Value;
            }
            
            audioSource.Play();
        }
    }

    public void StopBGM() {
        AudioSource audioSource = bgmAudioSource;
        audioSource.Stop();
        audioSource.clip = null;
    }

    public void PlayEffect(string filename, float? volume = null) {
        if (MuteEffect) {
            return;
        }
        
        ResourcesManager.Load<AudioClip>(filename, obj => PlayEffect((AudioClip)obj, volume));
    }

    public void PlayEffect(AudioClip clip, float? volume = null) {
        if (MuteEffect) {
            return;
        }

        if (clip == null) {
            throw new ArgumentNullException();
        }

        AudioSource audioSource = GetUnusedAudioSource();
        if (audioSource.clip != null) {
            ResourcesManager.Instance.Unload(audioSource.clip);
        }
        audioSource.clip = clip;
        audioSource.volume = volume ?? effectVolume;
        audioSource.Play();
    }

    private AudioSource GetUnusedAudioSource() {
        AudioSource audioSource = null;
        foreach (var audio in effectAudioSources) {
            if (!audio.isPlaying) {
                audioSource = audio;
            }
        }

        if (audioSource == null) {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.loop = false;
            audioSource.playOnAwake = false;
            effectAudioSources.Add(audioSource);
        }
        
        return audioSource;
    }

    public override void Dispose() {
        effectAudioSources.Clear();
        gameObject = null;
        
        base.Dispose();
    }
}