using System;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Core {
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

                    if (muteBGM && bgmAudioSource.clip != null) {
                        //ResourceManager.Instance.UnloadAsset(bgmAudioSource.clip); todo
                        bgmAudioSource.clip = null;
                    }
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
                        if (muteEffect && audio.clip != null) {
                            //ResourceManager.Instance.UnloadAsset(audio.clip); todo
                            audio.clip = null;
                        }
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
                if (Mathf.Approximately(effectVolume, value))
                {
                    return;
                }

                effectVolume = Mathf.Clamp01(value);
                foreach (var audio in effectAudioSources) {
                    audio.volume = effectVolume;
                }
            }
        }

        private AudioManager() {
        
        }

        public override void Awake() {
            gameObject = Game.Instance.gameObject;
        
            bgmAudioSource = gameObject.GetComponent<AudioSource>();
            if (bgmAudioSource == null) {
                bgmAudioSource = gameObject.AddComponent<AudioSource>();
            }
                
            bgmAudioSource.loop = true;
            bgmAudioSource.playOnAwake = true;
        
            gameObject.GetComponents(effectAudioSources);
            effectAudioSources.Remove(bgmAudioSource);
            foreach (var audio in effectAudioSources) {
                audio.loop = false;
                audio.playOnAwake = false;
            }

            BGMVolume = 1.0f;
            EffectVolume = 1.0f;
        }
    
        public void PlayBGM(string filename, float? volume = null) {
            if (string.IsNullOrEmpty(filename)) {
                return;
            }
            
            if (MuteBGM) {
                Log.Warning("[Audio Manager:PlayBGM] BGM is muting, can't play any bgm!");
                return;
            }

            Assets.LoadAsync<AudioClip>(filename, asset =>  PlayBGM(asset, volume));
        }

        public void PlayBGM(Asset asset, float? volume = null) {
            if (asset == null) {
                return;
            }

            var clip = asset.audioClip;
            if (MuteBGM) {
                Log.Warning($"[Audio Manager:PlayBGM] BGM is muting, can't play any bgm and clip({clip}) will unload!");
                //ResourceManager.Instance.UnloadAsset(clip);
                
                return;
            }
            
            if (volume != null) {
                bgmAudioSource.volume = volume.Value;
            }
            
            if (bgmAudioSource.clip != clip) {
                //ResourceManager.Instance.UnloadAsset(bgmAudioSource.clip); todo
            }
        
            bgmAudioSource.clip = clip;
            bgmAudioSource.Play();
        }

        public void ReplayBGM(float? volume = null) {
            if (MuteBGM || bgmAudioSource.clip == null) {
                return;
            }
        
            if (volume != null) {
                bgmAudioSource.volume = volume.Value;
            }
        
            bgmAudioSource.Play();
        }

        public void StopBGM() {
            bgmAudioSource.Stop();
            AudioClip clip = bgmAudioSource.clip;
            bgmAudioSource.clip = null;

            if (clip != null) {
                //ResourceManager.Instance.UnloadAsset(clip); todo
            }
        }

        public void PlayEffect(string file, float? volume = null) {
            if (string.IsNullOrEmpty(file)) {
                return;
            }
            
            if (MuteEffect) {
                Log.Warning("[Audio Manager:PlayEffect] effect is muting, can't play any effect!");
                return;
            }

            Assets.LoadAsync<AudioClip>(file, asset => PlayEffect(asset, volume));
        }

        public void PlayEffect(Asset asset, float? volume = null) {  
            if (asset == null) {
                return;
            }

            var clip = asset.audioClip;
            if (MuteEffect) {
                Log.Warning($"[Audio Manager:PlayEffect] effect is muting, can't play any effect and clip({clip}) will unload!");
                //ResourceManager.Instance.UnloadAsset(clip);
                asset.Release();
                return;
            }
            
            AudioSource audioSource = GetUnusedAudioSource();
            if (audioSource.clip != clip) {
                //ResourceManager.Instance.UnloadAsset(audioSource.clip); todo
            }
            
            audioSource.clip = clip;
            audioSource.volume = volume ?? effectVolume;
            audioSource.Play();
        }

        private AudioSource GetUnusedAudioSource() {
            // TODO
            AudioSource audioSource = effectAudioSources.Find(audio => !audio.isPlaying);
            if (audioSource == null) {
                audioSource = gameObject.AddComponent<AudioSource>();
                audioSource.loop = false;
                audioSource.playOnAwake = false;
                effectAudioSources.Add(audioSource);
            }
        
            return audioSource;
        }

        public override void Dispose() {
            gameObject = null;
            if (bgmAudioSource.clip != null) {
                //ResourceManager.Instance.UnloadAsset(bgmAudioSource.clip); todo
                bgmAudioSource.clip = null;
            }
        
            bgmAudioSource = null;

            foreach (var audio in effectAudioSources) {
                if (audio.clip != null) {
                    // ResourceManager.Instance.UnloadAsset(audio.clip); todo
                }
            }
        
            effectAudioSources.Clear();
        
            base.Dispose();
        }
    }

    internal class AudioSourceData
    {
        public AudioSource audioSource;
        private Asset clipAsset;

        public Asset ClipAsset
        {
            get { return clipAsset; }
            set
            {
                clipAsset?.Release();

                clipAsset = value;
            }
        }

        public AudioSourceData(AudioSource audioSource)
        {
            this.audioSource = audioSource;
        }
    }
}