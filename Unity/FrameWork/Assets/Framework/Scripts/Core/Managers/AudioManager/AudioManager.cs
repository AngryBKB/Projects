using System;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Core {
    public sealed class AudioManager : Manager<AudioManager> {
        private GameObject gameObject;
        private AudioSourceData bgmAudioSource;
        private readonly List<AudioSourceData> effectAudioSources = new List<AudioSourceData>();

        private bool muteBGM;
        public bool MuteBGM {
            get { return muteBGM;}
            set {
                if (!value.Equals(muteBGM)) {
                    muteBGM = value;
                    bgmAudioSource.mute = muteBGM;
                    if (muteBGM) {
                        bgmAudioSource.ClipAsset = null;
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
                        if (muteEffect) {
                            audio.ClipAsset = null;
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
            
            var sources = new List<AudioSource>();
            gameObject.GetComponents(sources);

            var bgmSource = sources.Count > 0 ? sources[0] : gameObject.RequireComponent<AudioSource>();
            bgmAudioSource = new AudioSourceData(bgmSource) {loop = true, playOnAwake = true};

            for (int i = 1; i < sources.Count; i++)
            {
                var effectSource = new AudioSourceData(sources[i]) {loop = false, playOnAwake = false};
                effectAudioSources.Add(effectSource);
            }

            BGMVolume = 1.0f;
            EffectVolume = 1.0f;
        }
    
        public void PlayBGM(string filename, float? volume = null) {
            if (string.IsNullOrEmpty(filename) || MuteBGM) {
                return;
            }
            
//            if (MuteBGM) {
//                Log.Warning("[Audio Manager:PlayBGM] BGM is muting, can't play any bgm!");
//                return;
//            }

            Assets.LoadAsync<AudioClip>(filename, asset =>  PlayBGM(asset, volume));
        }

        public void PlayBGM(Asset asset, float? volume = null) {
            if (asset == null) {
                return;
            }

            if (MuteBGM) {
                //Log.Warning($"[Audio Manager:PlayBGM] BGM is muting, can't play any bgm and clip({asset.audioClip}) will unload!");
                asset.Release();
                return;
            }
            
            if (volume != null) {
                bgmAudioSource.volume = volume.Value;
            }

            bgmAudioSource.ClipAsset = asset;
            bgmAudioSource.Play();
        }

        public void ReplayBGM(float? volume = null) {
            if (MuteBGM || bgmAudioSource.ClipAsset == null) {
                return;
            }
        
            if (volume != null) {
                bgmAudioSource.volume = volume.Value;
            }

            bgmAudioSource.Play();
        }

        public void StopBGM() {
            bgmAudioSource.Stop();
        }

        public void PlayEffect(string file, float? volume = null) {
            if (MuteEffect || string.IsNullOrEmpty(file)) {
                return;
            }
            
//            if (MuteEffect) {
//                Log.Warning("[Audio Manager:PlayEffect] effect is muting, can't play any effect!");
//                return;
//            }

            Assets.LoadAsync<AudioClip>(file, asset => PlayEffect(asset, volume));
        }

        public void PlayEffect(Asset asset, float? volume = null) {  
            if (asset == null) {
                return;
            }

            if (MuteEffect) {
                //Log.Warning($"[Audio Manager:PlayEffect] effect is muting, can't play any effect and clip({asset.audioClip}) will unload!");
                asset.Release();
                return;
            }
            
            var effectSource = GetUnusedAudioSource();
            effectSource.ClipAsset = asset;
            effectSource.volume = volume ?? effectVolume;
            effectSource.Play();
        }

        private AudioSourceData GetUnusedAudioSource() {
            // TODO
            var effectSource = effectAudioSources.Find(audio => !audio.isPlaying);
            if (effectSource == null) {
                var source = gameObject.AddComponent<AudioSource>();
                effectSource = new AudioSourceData(source) {loop = false, playOnAwake = false};
                effectAudioSources.Add(effectSource);
            }
        
            return effectSource;
        }

        public override void Dispose() {
            gameObject = null;
            bgmAudioSource.ClipAsset = null;
            effectAudioSources.ForEach(effectSource => effectSource.ClipAsset = null);
            
            bgmAudioSource = null;
            effectAudioSources.Clear();
        
            base.Dispose();
        }
    }

    internal class AudioSourceData
    {
        private Asset clipAsset;
        private readonly AudioSource source;

        public Asset ClipAsset
        { 
            get { return clipAsset; }
            set
            {
                clipAsset?.Release();

                clipAsset = value;
                source.clip = clipAsset?.audioClip;
            }
        }

        public AudioSourceData(AudioSource source)
        {
            this.source = source;
        }

        public bool loop
        {
            get { return source.loop; }
            set { source.loop = value; }
        }

        public bool playOnAwake
        {
            get { return source.playOnAwake; }
            set { source.playOnAwake = value; }
        }

        public bool isPlaying
        {
            get { return source.isPlaying; }
        }

        public bool mute
        {
            get { return source.mute; }
            set { source.mute = value; }
        }
        
        public float volume
        {
            get { return source.volume; }
            set { source.volume = value; }
        }
        
        public void Play()
        {
            source.Play();
        }

        public void Stop()
        {
            source.Stop();
            ClipAsset = null;
        }

        public void Pause()
        {
            source.Pause();
        }

        public void UnPause()
        {
            source.UnPause();
        }
    }
}