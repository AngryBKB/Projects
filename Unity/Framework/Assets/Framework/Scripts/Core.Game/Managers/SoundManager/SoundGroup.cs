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

        public void Init(SoundGroupConfig inConfig, AudioMixerGroup inMixerGroup)
        {
            config = inConfig;
            mixerGroup = inMixerGroup;
            var count = config.MaxAgentCount;
            for (var i = 0; i < count; i++)
            {
                var agent = CreateAgent();
                soundAgents.Add(agent);
            }
        }
        
        public void PlaySound(in SoundParams soundParams)
        {
            var agent = RequireAgent(soundParams.Priority);
            if (agent != null)
            {
                agent.PlaySound(soundParams);
            }
        }

        public SoundAgent RequireAgent(int priority)
        {
            SoundAgent agent = null;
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
            
            return agent;
        }

        private SoundAgent CreateAgent()
        {
            var go = new GameObject($"SoundAgent {soundAgents.Count}");
            var source = go.AddComponent<AudioSource>();
            source.outputAudioMixerGroup = mixerGroup;
            source.playOnAwake = false;
            var agent = go.AddComponent<SoundAgent>();
            agent.SetParent(transform);
            return agent;
        }

        internal void Tick()
        {
            foreach (var agent in soundAgents)
            {
                agent.Tick();
            }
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

        public SoundGroupConfig GetConfig()
        {
            return config;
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