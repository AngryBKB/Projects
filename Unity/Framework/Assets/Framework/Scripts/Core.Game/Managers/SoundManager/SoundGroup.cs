using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace Framework.Core.Game
{
    public class SoundGroup : MonoBehaviour
    {
        private SoundGroupConfig config;
        private AudioMixerGroup mixerGroup;
        private readonly List<SoundAgent> soundAgents = new List<SoundAgent>();

        public void SetConfig(SoundGroupConfig inConfig)
        {
            config = inConfig;
        }

        public SoundGroupConfig GetConfig()
        {
            return config;
        }

        public void SetMixerGroup(AudioMixerGroup inMixerGroup)
        {
            mixerGroup = inMixerGroup;
           //mixerGroup.audioMixer.SetFloat($"{config.Name}-Volume", config.Volume);
        }

        public void PlaySound(SoundConfig soundConfig)
        {
            var agent = RequireAgent(soundConfig.Priority);
            if (agent != null)
            {
                agent.PlaySound(soundConfig);
            }
        }

        public void PlaySound(string assetPath)
        {
            var agent = RequireAgent(0);
            if (agent != null)
            {
                agent.PlaySound(assetPath, config.Volume);
            }
        }

        public SoundAgent RequireAgent(int priority)
        {
            SoundAgent agent = null;
            foreach (var soundAgent in soundAgents)
            {
                if (!soundAgent.isUsing && !soundAgent.GetControlled())
                {
                    agent = soundAgent;
                    break;
                }

                if (soundAgent.Priority <= priority)
                {
                    agent = soundAgent;
                }
            }

            if (agent == null && soundAgents.Count < config.MaxAgentCount)
            {
                var go = new GameObject($"SoundAgent {soundAgents.Count}");
                var source = go.AddComponent<AudioSource>();
                source.outputAudioMixerGroup = mixerGroup;
                source.loop = config.Loop;
                source.playOnAwake = config.PlayOnAwake;
                agent = go.AddComponent<SoundAgent>();
                agent.SetParent(transform);
                soundAgents.Add(agent);
            }
            
            return agent;
        }

        public void Pause()
        {
            foreach (var agent in soundAgents)
            {
                agent.Pause();
            }
        }

        public void UnPause()
        {
            foreach (var agent in soundAgents)
            {
                agent.UnPause();
            }
        }

#if UNITY_EDITOR
        public void ToString(System.Text.StringBuilder builder)
        {
            builder.AppendFormat("{0}:\n", config.Name);
            foreach (var agent in soundAgents)
            {
                agent.ToString(builder);
            }
            
            builder.Append('\n');
        }
#endif
    }
}