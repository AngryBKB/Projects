using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

public class AudioManager : Manager<AudioManager> {
    private GameObject gameObject;
    private readonly List<AudioSource> audioSources = new List<AudioSource>();

    private bool muteBGM;
    public bool MuteBGM {
        get { return muteBGM;}
        set {
            if (!value.Equals(muteBGM)) {
                muteBGM = value;
                BGMAudioSource.mute = muteBGM;
            }
        }
    }

    private bool muteEffect;
    public bool MuteEffect {
        get { return muteEffect; }
        set {
            if (!value.Equals(muteEffect)) {
                muteEffect = value;
                for (int i = 1; i < audioSources.Count; i++) {
                    audioSources[i].mute = muteEffect;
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
                    BGMAudioSource.Pause();
                }
                else {
                    BGMAudioSource.UnPause();
                }
            }
        }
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
            for (int i = 1; i < audioSources.Count; i++) {
                audioSources[i].volume = effectVolume;
            }
        }
    }
    
    private AudioManager() {
        
    }

    public override void Init(Callback callback, params object[] args) {
        if (args != null && args.Length > 1) {
            gameObject = args[0] as GameObject;
        }

        if (gameObject == null) {
            gameObject = GameObject.Find("AudioManager");
            if (gameObject == null) {
                gameObject = new GameObject("AudioManager");
            }

            Object.DontDestroyOnLoad(gameObject);
        }
        
        gameObject.GetComponents(audioSources);
        if (audioSources.Count == 0) {
            audioSources.Add(gameObject.AddComponent<AudioSource>());
        }

        AudioSource bgmAudioSource = BGMAudioSource;
        bgmAudioSource.loop = true;
        bgmAudioSource.playOnAwake = true;

        for (int i = 1; i < audioSources.Count; i++) {
            audioSources[i].loop = false;
            audioSources[i].playOnAwake = false;
        }
        
        callback?.Invoke();
    }
    
    public void PlayBGM(string filename, float? volume = null) {
        if (MuteBGM) {
            return;
        }

        ResourcesManager.Load<AudioClip>(filename, clip => {
            if (clip == null) {
                throw new LoadAssetFailedException("clip", filename);
            }
            
            PlayBGM(clip, volume);
        });
    }

    public void PlayBGM(AudioClip clip, float? volume = null) {
        if (MuteBGM) {
            return;
        }
        
        if (clip == null) {
            throw new Exception("null clip is not allowed to play!");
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
        if (MuteBGM) {
            return;
        }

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

    public void PlayEffect(string filename, float? volume = null) {
        if (MuteEffect) {
            return;
        }
        
        ResourcesManager.Load<AudioClip>(filename, clip => {
            if (clip == null) {
                throw new LoadAssetFailedException("clip", filename);
            }
            
            PlayEffect(clip, volume);
        });
    }

    public void PlayEffect(AudioClip clip, float? volume = null) {
        if (MuteEffect) {
            return;
        }

        if (clip == null) {
            throw new Exception("null clip is not allowed to play!");
        }

        AudioSource audioSource = GetUnusedAudioSource();
        audioSource.clip = clip;
        audioSource.volume = volume ?? effectVolume;
        audioSource.Play();
    }

    private AudioSource BGMAudioSource {
        get { return audioSources[0]; }
    }

    private AudioSource GetUnusedAudioSource() {
        AudioSource audioSource = null;
        for (int i = 1; i < audioSources.Count; i++) {
            if (!audioSources[i].isPlaying) {
                audioSource = audioSources[i];
            }
        }

        if (audioSource == null) {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.loop = false;
            audioSource.playOnAwake = false;
            audioSources.Add(audioSource);
        }
        
        return audioSource;
    }

    public override void Dispose() {
        audioSources.Clear();
        gameObject = null;
        
        base.Dispose();
    }
}