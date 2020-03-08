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
                        ResourcesManager.Instance.UnloadAsset(bgmAudioSource.clip);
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
                            ResourcesManager.Instance.UnloadAsset(audio.clip);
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

        public override void Init() {
            gameObject = GameManager.Instance.gameObject;
        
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
            if (MuteBGM) {
                Log.Warning("[Audio Manager:PlayBGM] BGM is muting, can't play any bgm!");
                return;
            }

            if (string.IsNullOrEmpty(filename)) {
                throw new ArgumentNullException();
            }

            ResourcesManager.Instance.LoadAssetAsync<AudioClip>(filename, obj =>  PlayBGM((AudioClip)obj, volume));
        }

        public void PlayBGM(AudioClip clip, float? volume = null) {
            if (MuteBGM) {
                Log.Warning($"[Audio Manager:PlayBGM] BGM is muting, can't play any bgm and clip({clip}) will unload!");
                ResourcesManager.Instance.UnloadAsset(clip);
                return;
            }
        
            if (clip == null) {
                throw new ArgumentNullException();
            }

            if (volume != null) {
                bgmAudioSource.volume = volume.Value;
            }

            AudioClip oldClip = bgmAudioSource.clip;
            if (oldClip != null) {
                ResourcesManager.Instance.UnloadAsset(oldClip);
                if (oldClip.name == clip.name) {
                    return;
                }
            }
        
            bgmAudioSource.clip = clip;
            bgmAudioSource.Play();
        }

        public void ReplayBGM(float? volume = null) {
            if (MuteBGM) {
                return;
            }
        
            if (bgmAudioSource.clip != null) {
                if (volume != null) {
                    bgmAudioSource.volume = volume.Value;
                }
            
                bgmAudioSource.Play();
            }
        }

        public void StopBGM() {
            bgmAudioSource.Stop();
            AudioClip clip = bgmAudioSource.clip;
            bgmAudioSource.clip = null;

            if (clip != null) {
                ResourcesManager.Instance.UnloadAsset(clip);
            }
        }

        public void PlayEffect(string file, float? volume = null) {
            if (MuteEffect) {
                Log.Warning("[Audio Manager:PlayEffect] effect is muting, can't play any effect!");
                return;
            }
        
            if (string.IsNullOrEmpty(file)) {
                throw new ArgumentNullException();
            }

            ResourcesManager.Instance.LoadAssetAsync<AudioClip>(file, obj => PlayEffect((AudioClip)obj, volume));
        }

        public void PlayEffect(AudioClip clip, float? volume = null) {
            if (MuteEffect) {
                Log.Warning($"[Audio Manager:PlayEffect] effect is muting, can't play any effect and clip({clip}) will unload!");
                ResourcesManager.Instance.UnloadAsset(clip);
                return;
            }

            if (clip == null) {
                throw new ArgumentNullException();
            }

            AudioSource audioSource = GetUnusedAudioSource();
            if (audioSource.clip != null) {
                ResourcesManager.Instance.UnloadAsset(audioSource.clip);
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
                ResourcesManager.Instance.UnloadAsset(bgmAudioSource.clip);
                bgmAudioSource.clip = null;
            }
        
            bgmAudioSource = null;

            foreach (var audio in effectAudioSources) {
                if (audio.clip != null) {
                    ResourcesManager.Instance.UnloadAsset(audio.clip);
                }
            }
        
            effectAudioSources.Clear();
        
            base.Dispose();
        }
    }
}