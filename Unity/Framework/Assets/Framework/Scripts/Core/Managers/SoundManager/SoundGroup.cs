using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace Framework.Core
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
            var agent = RequireAgent(soundConfig);
            if (agent != null)
            {
                agent.PlaySound(soundConfig);
            }
        }

        private SoundAgent RequireAgent(SoundConfig soundConfig)
        {
            SoundAgent agent = null;
            foreach (var soundAgent in soundAgents)
            {
                if (!soundAgent.isUsing)
                {
                    agent = soundAgent;
                    break;
                }

                if (soundAgent.Priority <= soundConfig.Priority)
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

        #if UNITY_EDITOR
        public override string ToString()
        {
            var builder = new System.Text.StringBuilder();
            builder.AppendLine($"{config.Name}:");
            foreach (var agent in soundAgents)
            {
                builder.AppendLine($"{agent}:");
            }
            
            return builder.ToString();
        }
        #endif
    }
}