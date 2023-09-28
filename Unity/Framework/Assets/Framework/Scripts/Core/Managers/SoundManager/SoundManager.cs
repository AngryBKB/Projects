using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace Framework.Core
{
    public sealed class SoundManager : Manager
    {
        [SerializeField]
        private string audioMixerPath;

        private AudioMixer audioMixer;
        private Dictionary<int, SoundGroup> soundGroups;// = new Dictionary<int, SoundGroup>();

        public override IEnumerator Entry()
        {
            //yield return base.Entry();
            var assets = GameEntry.assets.LoadAsset(audioMixerPath, typeof(AudioMixer));
            yield return assets;
            
            audioMixer = assets.asset as AudioMixer;

            var configs = GameEntry.config.GetAll<SoundGroupConfig>();
            soundGroups = new Dictionary<int, SoundGroup>(configs.Length);
            foreach (var config in configs)
            {
                var go = new GameObject($"SoundGroup {config.Name} {soundGroups.Count}");
                go.SetParent(transform);
                var group = go.AddComponent<SoundGroup>();
                soundGroups.Add(config.ID, group);
                group.SetConfig(config);
                
                var groups = audioMixer.FindMatchingGroups($"Master/{config.Name}");
                if (groups.Length > 0)
                {
                    group.SetMixerGroup(groups[0]);
                }

                SetVolume(group, config.Volume);
            }
        }

        public void PlaySound(int id)
        {
            var config = GameEntry.config.Get<SoundConfig>(id);
            if (config == null)
            {
                Log.Error($"not exist sound config for: {id}");
                return;
            }
            
            if (!soundGroups.TryGetValue(config.GroupId, out var group))
            {
                Log.Error($"not exist sound group for: {id}");
                return;
            }

            group.PlaySound(config);
        }

        public SoundAgent GetAgent(int groupId, int priority = 0)
        {
            if (!soundGroups.TryGetValue(groupId, out var group))
            {
                Log.Error($"not exist sound group for: {groupId}");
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
                Log.Error($"not exist sound group for: {id}");
                return 0;
            }

            audioMixer.GetFloat($"{group.GetConfig().Name}-Volume", out var db);
            return Mathf.Pow(10, db / 10);
        }

        public float GetDefaultVolume(int id)
        {
            if (!soundGroups.TryGetValue(id, out var group))
            {
                Log.Error("not exist sound group for: " + id);
                return 0;
            }

            return group.GetConfig().Volume;
        }

        public void SetVolume(int id, float percent)
        {
            if (!soundGroups.TryGetValue(id, out var group))
            {
                Log.Error($"not exist sound group for: {id}");
                return;
            }
            
            SetVolume(group, percent);
        }

        private void SetVolume(SoundGroup group, float percent)
        {
            percent = Mathf.Clamp(percent, float.Epsilon, 1);
            var db = 10 * Mathf.Log10(percent);
            audioMixer.SetFloat($"{group.GetConfig().Name}-Volume", db);
        }

        public override void Dispose()
        {
            soundGroups = null;
            base.Dispose();
        }

#if UNITY_EDITOR
        public override string ToString()
        {
            if (soundGroups == null)
            {
                return "";
            }
            
            var builder = new System.Text.StringBuilder();
            builder.AppendLine("Sound Manager:");
            foreach (var group in soundGroups.Values)
            {
                builder.AppendLine($"{group}");
            }

            return builder.ToString().TrimEnd('\n', '\r');
        }
#endif
    }
}