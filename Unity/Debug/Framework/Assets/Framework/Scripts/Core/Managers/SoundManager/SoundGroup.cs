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

        public void SetMixerGroup(AudioMixerGroup inMixerGroup)
        {
            mixerGroup = inMixerGroup;
            mixerGroup.audioMixer.SetFloat(mixerGroup.name, config.Volume);
        }

        public bool PlaySound(SoundConfig soundConfig, Asset asset)
        {
            var agent = RequireAgent(soundConfig);
            if (agent == null)
            {
                return false;
            }
            
            agent.PlaySound(soundConfig, asset);
            return true;
        }

        private SoundAgent RequireAgent(SoundConfig soundConfig)
        {
            SoundAgent agent = null;
            foreach (var soundAgent in soundAgents)
            {
                if (!soundAgent.isPlaying)
                {
                    agent = soundAgent;
                    break;
                }

                if (soundAgent.Priority <= soundConfig.Priority)
                {
                    agent = soundAgent;
                }
            }

            if (agent == null || soundAgents.Count < config.MaxAgentCount)
            {
                var go = new GameObject($"SoundAgent {soundAgents.Count}");
                var source = go.AddComponent<AudioSource>();
                source.outputAudioMixerGroup = mixerGroup;
                source.loop = config.Loop;
                agent = go.AddComponent<SoundAgent>();
                agent.SetParent(transform);
                soundAgents.Add(agent);
            }
            
            return agent;
        }
    }
}