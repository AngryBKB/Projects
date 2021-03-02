using System.Collections.Generic;
using UnityEngine;

namespace Framework.Core {
    public sealed class AudioManager : Manager<AudioManager> {
        private GameObject gameObject;
        private AudioSourceData bgmAudio;
        private readonly List<AudioSourceData> allEffectAudios = new List<AudioSourceData>();
        private readonly Queue<AudioSourceData> inactiveAudios = new Queue<AudioSourceData>();

        public bool MuteBGM {
            get { return bgmAudio.mute;}
            set { bgmAudio.mute = value; }
        }

        private bool muteEffect;
        public bool MuteEffect {
            get { return muteEffect; }
            set {
                if (muteEffect == value) {
                    return;
                }
                
                muteEffect = value;
                foreach (var audio in allEffectAudios) {
                    audio.mute = muteEffect;
                }
            }
        }

        public bool PauseBGM {
            get { return bgmAudio.Pause; }
            set { bgmAudio.Pause = value; }
        }
    
        public float BGMVolume {
            get { return bgmAudio.volume; }
            set { bgmAudio.volume = value; }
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
                foreach (var audio in allEffectAudios) {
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
            bgmAudio = new AudioSourceData(bgmSource) {loop = true, playOnAwake = true};

            for (var i = 1; i < sources.Count; i++) {
                var effectSource = new AudioSourceData(sources[i]) {loop = false, playOnAwake = false};
                allEffectAudios.Add(effectSource);
                inactiveAudios.Enqueue(effectSource);
            }

            BGMVolume = 0.5f;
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

            Assets.LoadAsset(filename).OnComplete += asset => PlayBGM(asset, volume);
        }

        public void PlayBGM(Asset asset, float? volume = null) {
            if (asset == null) {
                return;
            }

            if (MuteBGM || bgmAudio == null) {
                //Log.Warning($"[Audio Manager:PlayBGM] BGM is muting, can't play any bgm and clip({asset.audioClip}) will unload!");
                asset.Release();
                return;
            }
            
            if (volume != null) {
                bgmAudio.volume = volume.Value;
            }

            bgmAudio.ClipAsset = asset;
        }

        public void ReplayBGM(float? volume = null) {
            if (MuteBGM || bgmAudio.ClipAsset == null) {
                return;
            }
        
            if (volume != null) {
                bgmAudio.volume = volume.Value;
            }

            bgmAudio.Play();
        }

        public void StopBGM() {
            bgmAudio.ClipAsset = null;
        }

        public void PlayEffect(string file, float? volume = null) {
            if (MuteEffect || string.IsNullOrEmpty(file)) {
                return;
            }
            
//            if (MuteEffect) {
//                Log.Warning("[Audio Manager:PlayEffect] effect is muting, can't play any effect!");
//                return;
//            }

            Assets.LoadAsset(file).OnComplete += asset => PlayEffect(asset, volume);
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
            
            var effectAudio = GetUnusedAudio();
            effectAudio.volume = volume ?? effectVolume;
            effectAudio.ClipAsset = asset;
            if (effectAudio.isPlaying) {
                TimerManager.Instance.AddTimer(() => inactiveAudios.Enqueue(effectAudio), asset.audioClip.length);
            }
            else {
                inactiveAudios.Enqueue(effectAudio);
            }
        }

        private AudioSourceData GetUnusedAudio() {
            AudioSourceData effectAudio;
            if (inactiveAudios.Count > 0) {
                effectAudio = inactiveAudios.Dequeue();
            }
            else {
                var source = gameObject.AddComponent<AudioSource>();
                effectAudio = new AudioSourceData(source) {loop = false, playOnAwake = false};
                allEffectAudios.Add(effectAudio);
            }
        
            return effectAudio;
        }

        public override void Dispose() {
            gameObject = null;
            bgmAudio.ClipAsset = null;
            allEffectAudios.ForEach(effectAudio => effectAudio.ClipAsset = null);
            
            bgmAudio = null;
            allEffectAudios.Clear();
            inactiveAudios.Clear();
        
            base.Dispose();
        }

#if UNITY_EDITOR
        public override string ToString() {
            var builder = new System.Text.StringBuilder();
            builder.AppendLine($"[Audio Manager]---------------------------------------------");
            builder.AppendLine($"BGM Audio:");
            var clipAsset = bgmAudio.ClipAsset;
            builder.AppendLine($"isPlaying:{bgmAudio.isPlaying}   clipName:{(clipAsset != null && clipAsset.audioClip != null ? clipAsset.audioClip.name : "")}");

            builder.AppendLine($"\nAll Effect Audios:");
            for (var i = 0; i < allEffectAudios.Count; i++) {
                var effectAudio = allEffectAudios[i];
                clipAsset = effectAudio.ClipAsset;
                builder.AppendLine($"index:{i}   isPlaying:{effectAudio.isPlaying}   clipName:{(clipAsset != null && clipAsset.audioClip != null ? clipAsset.audioClip.name : "")}");
            }

            return builder.ToString().TrimEnd('\n', '\r');
        }
#endif
    }

    internal class AudioSourceData {
        private Asset clipAsset;
        private readonly AudioSource source;

        public Asset ClipAsset {
            get { return clipAsset; }
            set {
                clipAsset?.Release();

                clipAsset = value;
                source.clip = clipAsset?.audioClip;
                if (source.clip != null) {
                    Play();
                }
                else {
                    Stop();
                }
            }
        }

        public AudioSourceData(AudioSource source) {
            this.source = source;
        }

        public bool loop {
            get { return source.loop; }
            set { source.loop = value; }
        }

        public bool playOnAwake {
            get { return source.playOnAwake; }
            set { source.playOnAwake = value; }
        }

        public bool isPlaying {
            get { return source.isPlaying; }
        }

        public bool mute {
            get { return source.mute; }
            set { source.mute = value; }
        }
        
        public float volume {
            get { return source.volume; }
            set { source.volume = value; }
        }
        
        public void Play() {
            source.Play();
        }

        public void Stop() {
            source.Stop();
        }

        private bool pause;

        public bool Pause {
            get { return pause; }
            set {
                if (pause == value) {
                    return;
                }

                pause = value;
                if (pause) {
                    source.Pause();
                }
                else {
                    source.UnPause();
                }
            }
        }
    }
}