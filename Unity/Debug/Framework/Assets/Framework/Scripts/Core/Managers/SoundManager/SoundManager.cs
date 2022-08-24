using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace Framework.Core
{
    public sealed class SoundManager : Manager
    {
        [SerializeField]
        private AudioMixer audioMixer;
        
        private SoundAgent bgmAudio;
        private readonly List<SoundAgent> allEffectAudios = new List<SoundAgent>();
        private readonly Queue<SoundAgent> inactiveAudios = new Queue<SoundAgent>();
        private readonly Dictionary<int, SoundGroup> soundGroups = new Dictionary<int, SoundGroup>();
        
        public bool PauseBGM
        {
            get { return bgmAudio.Pause; }
            set { bgmAudio.Pause = value; }
        } 

        public float BGMVolume
        {
            get { return bgmAudio.volume; }
            set { bgmAudio.volume = value; }
        }

        private float effectVolume;

        public float EffectVolume
        {
            get { return effectVolume; }
            set
            {
                if (Mathf.Approximately(effectVolume, value))
                {
                    return;
                }

                effectVolume = Mathf.Clamp01(value);
                foreach (var audio in allEffectAudios)
                {
                    audio.volume = effectVolume;
                }
            }
        }

        public override void Awake()
        {
 
        }

        public void PlaySound(int id)
        {
            var config = GameEntry.config.Get<SoundConfig>(id);
            if (config == null)
            {
                Log.Error("not exist sound config for: " + id);
                return;
            }

            var group = RequireGroup(config.GroupId);
            if (group == null)
            {
                return;
            }

            var asset = GameEntry.resource.LoadAsset(config.Asset);
            asset.OnComplete += _ =>
            {
                if (!asset.audioClip || !group.PlaySound(config, asset))
                {
                    asset.Release();
                }
            };
        }

        private SoundGroup RequireGroup(int id)
        {
            if (!soundGroups.TryGetValue(id, out var group))
            {
                var config = GameEntry.config.Get<SoundGroupConfig>(id);
                if (config != null)
                {
                    var go = new GameObject($"SoundGroup {config.Name} {soundGroups.Count}");
                    go.SetParent(transform);
                    group = go.AddComponent<SoundGroup>();
                    group.SetConfig(config);
                    group.SetMixerGroup(audioMixer.FindMatchingGroups("Master/Music")[0]);
                    soundGroups.Add(config.ID, group);
                }
                else
                {
                    Log.Error("not exist sound group config for: " + id);
                }
            }
            
            return group;
        }

        public void PlayBGM(string filename, float? volume = null)
        {
            if (string.IsNullOrEmpty(filename))
            {
                return;
            }

            Assets.LoadAsset(filename).OnComplete += asset => PlayBGM(asset, volume);
        }

        public void PlayBGM(Asset asset, float? volume = null)
        {
            if (asset == null)
            {
                return;
            }

            if (volume != null)
            {
                bgmAudio.volume = volume.Value;
            }

            if (bgmAudio.ClipAsset == asset)
            {
                asset.Release();
                return;
            }
            
            bgmAudio.ClipAsset = asset;
        }

        public void ReplayBGM(float? volume = null)
        {
            if (volume != null)
            {
                bgmAudio.volume = volume.Value;
            }

            bgmAudio.Play();
        }

        public void StopBGM()
        {
            bgmAudio.ClipAsset = null;
        }

        public void PlayEffect(string file, float? volume = null)
        {
            if (string.IsNullOrEmpty(file))
            {
                return;
            }

            Assets.LoadAsset(file).OnComplete += asset => PlayEffect(asset, volume);
        }

        public void PlayEffect(Asset asset, float? volume = null)
        {
            if (asset == null)
            {
                return;
            }

            var effectAudio = GetUnusedAudio();
            effectAudio.volume = volume ?? effectVolume;
            effectAudio.ClipAsset = asset;
            if (effectAudio.isPlaying)
            {
                GameEntry.timer.AddTimer(() => inactiveAudios.Enqueue(effectAudio), asset.audioClip.length);
            }
            else
            {
                inactiveAudios.Enqueue(effectAudio);
            }
        }

        private SoundAgent GetUnusedAudio()
        {
            SoundAgent effectAudio;
            if (inactiveAudios.Count > 0)
            {
                effectAudio = inactiveAudios.Dequeue();
            }
            else
            {
                var source = gameObject.AddComponent<AudioSource>();
                effectAudio = new SoundAgent(source) {loop = false, playOnAwake = false};
                allEffectAudios.Add(effectAudio);
            }

            return effectAudio;
        }

        public override void Dispose()
        {
            bgmAudio.ClipAsset = null;
            allEffectAudios.ForEach(effectAudio => effectAudio.ClipAsset = null);

            bgmAudio = null;
            allEffectAudios.Clear();
            inactiveAudios.Clear();

            base.Dispose();
        }

#if UNITY_EDITOR
        public override string ToString()
        {
            return "";
            var builder = new System.Text.StringBuilder();
            builder.AppendLine($"[Audio Manager]---------------------------------------------");
            builder.AppendLine($"BGM Audio:");
            var clipAsset = bgmAudio.ClipAsset;
            builder.AppendLine($"isPlaying:{bgmAudio.isPlaying}   clipName:{(clipAsset != null && clipAsset.audioClip != null ? clipAsset.audioClip.name : "")}");

            builder.AppendLine($"\nAll Effect Audios:");
            for (var i = 0; i < allEffectAudios.Count; i++)
            {
                var effectAudio = allEffectAudios[i];
                clipAsset = effectAudio.ClipAsset;
                builder.AppendLine($"index:{i}   isPlaying:{effectAudio.isPlaying}   clipName:{(clipAsset != null && clipAsset.audioClip != null ? clipAsset.audioClip.name : "")}");
            }

            return builder.ToString().TrimEnd('\n', '\r');
        }
#endif
    }
}