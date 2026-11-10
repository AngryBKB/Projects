using System.Collections;
using System.Collections.Generic;
using Framework.Logger;
using UnityEngine;
using UnityEngine.Audio;

namespace Framework.Core.Game
{
    public sealed class SoundManager : Manager
    {
        [SerializeField]
        private string audioMixerPath;

        private AudioMixer audioMixer;
        private Asset audioMixerAsset;
        private bool isPaused;
        private Dictionary<int, SoundGroup> soundGroups;// = new Dictionary<int, SoundGroup>();

        protected internal override IEnumerator OnStart()
        {
            audioMixerAsset = Assets.current.LoadAssetAsync<AudioMixer>(audioMixerPath);
            yield return audioMixerAsset;
            
            audioMixer = (AudioMixer)audioMixerAsset.asset;

            var configs = GameContext.config.GetAll<SoundGroupConfig>();
            soundGroups = new Dictionary<int, SoundGroup>(configs.Length);
            foreach (var config in configs)
            {
                var go = new GameObject($"SoundGroup {config.Name} {soundGroups.Count}");
                go.SetParent(transform);
                
                var group = go.AddComponent<SoundGroup>();
                group.Init(config, GetAudioMixerGroup(config.Name));

                SetVolume(group, config.Volume);
                soundGroups.Add(config.ID, group);
            }
        }

        public void PlaySound(int id)
        {
            var config = GameContext.config.Get<SoundConfig>(id);
            if (config == null)
            {
                Log.ErrorFormat("not exist sound config for: {0}", id);
                return;
            }
            
            PlaySound(config.CreateSoundParams());
        }

        public void PlaySound(in SoundParams soundParams)
        {
            if (!soundGroups.TryGetValue(soundParams.GroupId, out var group))
            {
                Log.ErrorFormat("not exist sound group for: {0}", soundParams.GroupId);
                return;
            }
            
            group.PlaySound(soundParams);
        }

        public SoundAgent GetAgent(int groupId, int priority = 0)
        {
            if (!soundGroups.TryGetValue(groupId, out var group))
            {
                Log.ErrorFormat("not exist sound group for: {0}", groupId);
                return null;
            }

            return group.RequireAgent(priority);
        }

        // P：百分比 a：当前音量分贝值 m：最大音量分贝值
        // P＝ 10 ^ [ (a - m) / 10 ]
        // a = 10lgP + m
        //
        // 例如，假设最大音量为0dB，当音量为10%时，分贝值为：
        // a = 10lg0.1 +0 = -10dB，即
        // 10% = 10 ^ [ ( -10 - 0) / 10]
        public float GetVolume(int id)
        {
            if (!soundGroups.TryGetValue(id, out var group))
            {
                Log.ErrorFormat("not exist sound group for: {0}", id);
                return 0;
            }

            if (audioMixer != null && audioMixer.GetFloat($"{group.GetConfig().Name}-Volume", out var db))
            {
                return Mathf.Pow(10, db / 10);
            }

            return 0;
        }

        public float GetDefaultVolume(int id)
        {
            if (!soundGroups.TryGetValue(id, out var group))
            {
                Log.ErrorFormat("not exist sound group for: {0}", id);
                return 0;
            }

            return group.GetConfig().Volume;
        }

        public void SetVolume(int id, float percent)
        {
            if (!soundGroups.TryGetValue(id, out var group))
            {
                Log.ErrorFormat("not exist sound group for: {0}", id);
                return;
            }
            
            SetVolume(group, percent);
        }

        private void SetVolume(SoundGroup group, float percent)
        {
            if (audioMixer == null)
            {
                return;
            }
            
            percent = Mathf.Clamp(percent, float.Epsilon, 1);
            var db = 10 * Mathf.Log10(percent);
            audioMixer.SetFloat($"{group.GetConfig().Name}-Volume", db);
        }

        private void Update()
        {
            if (soundGroups == null)
            {
                return;
            }
            
            foreach (var group in soundGroups.Values)
            {
                group.Tick();
            }
        }

        private AudioMixerGroup GetAudioMixerGroup(string groupName)
        {
            if (audioMixer != null)
            {
                var groups = audioMixer.FindMatchingGroups($"Master/{groupName}");
                if (groups.Length > 0)
                {
                    return groups[0];
                }
            }

            return null;
        }
        
        public void Pause()
        {
            if (isPaused)
            {
                Log.Warning("SoundManager is already paused");
                return;
            }

            isPaused = true;
            foreach (var group in soundGroups.Values)
            {
                group.Pause();
            }
        }

        public void UnPause()
        {
            if (!isPaused)
            {
                Log.Warning("SoundManager is not paused");
                return;
            }

            isPaused = false;
            foreach (var group in soundGroups.Values)
            {
                group.UnPause();
            }
        }

        protected internal override void OnDispose()
        {
            if (soundGroups != null)
            {
                foreach (var soundGroup in soundGroups.Values)
                {
                    soundGroup.OnDispose();
                }

                soundGroups = null;
            }
            
            isPaused = false;
            soundGroups = null;
            if (audioMixerAsset != null && audioMixerAsset.hasRef)
            {
                audioMixerAsset.Release();
                audioMixerAsset = null;
            }

            audioMixer = null;
        }

#if UNITY_EDITOR
        public override void ToString(System.Text.StringBuilder builder)
        {
            if (soundGroups == null)
            {
                return;
            }

            builder.AppendLine("Sound Manager:");
            foreach (var group in soundGroups.Values)
            {
                group.ToString(builder);
            }
        }
#endif
    }
}