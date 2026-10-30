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
        }

        public void PlaySound(SoundConfig soundConfig)
        {
            var agent = RequireAgent(soundConfig.Priority);
            if (agent != null)
            {
                agent.PlaySound(soundConfig);
            }
        }

        public void PlaySound(string assetPath, bool replay)
        {
            var agent = RequireAgent(0);
            if (agent != null)
            {
                agent.PlaySound(assetPath, config.Volume, replay);
            }
        }

        public SoundAgent RequireAgent(int priority)
        {
            SoundAgent agent = null;
            if (soundAgents.Count < config.MaxAgentCount)
            {
                agent = CreateAgent();
                soundAgents.Add(agent);
            }
            else
            {
                var minPriority = int.MaxValue;
                foreach (var soundAgent in soundAgents)
                {
                    if (!soundAgent.isUsing && !soundAgent.GetControlled())
                    {
                        agent = soundAgent;
                        break;
                    }

                    var temp = soundAgent.Priority;
                    if (temp <= priority && temp < minPriority)
                    {
                        minPriority = temp;
                        agent = soundAgent;
                    }
                }
            }
            
            return agent;
        }

        private SoundAgent CreateAgent()
        {
            var go = new GameObject($"SoundAgent {soundAgents.Count}");
            var source = go.AddComponent<AudioSource>();
            source.outputAudioMixerGroup = mixerGroup;
            source.loop = config.Loop;
            source.playOnAwake = false;
            var agent = go.AddComponent<SoundAgent>();
            agent.SetParent(transform);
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
        
        internal void OnDispose()
        {
            foreach (var agent in soundAgents)
            {
                agent.OnDispose();
            }
            
            config = null;
            mixerGroup = null;
            soundAgents.Clear();

            Destroy(gameObject);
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