using System;
using UnityEngine;

namespace Framework.Core
{
    public enum SoundAgentState
    {
        Idle,
        LoadingAsset,
        Playing,
    }
    public class SoundAgent : MonoBehaviour
    {
        private AudioSource source;
        private SoundAgentState state;
        private Asset asset;

        public SoundAgent(AudioSource source)
        {
            this.source = source;
        }

        private void Awake()
        {
            source = GetComponent<AudioSource>();
        }

        public bool isUsing
        {
            get { return state != SoundAgentState.Idle; }
        }

        public int Priority
        {
            get
            {
                return source.priority;
            }
        }

        public void PlaySound(SoundConfig config)
        {
            state = SoundAgentState.Idle;
            
            if (asset != null)
            {
                asset.Release();
                asset = null;
            }
            
            source.volume = config.Volume;
            source.priority = config.Priority;
            source.spatialBlend = config.SpatialBlend;

            asset = GameEntry.assets.LoadAsset(config.Asset);
            state = SoundAgentState.LoadingAsset;
            asset.OnComplete += _ =>
            {
                state = SoundAgentState.Playing;
                if (asset.isError)
                {
                    Clear();
                }
                else if (asset.audioClip == null)
                {
                    Log.Error($"asset is not AudioClip{asset.name}");
                    Clear();
                }
                else if (source.clip != asset.audioClip)
                {
                    source.clip = asset.audioClip;
                    source.Play();
                }
            };
        }

        private void Update()
        {
            if (state == SoundAgentState.Playing && !source.isPlaying)
            {
#if UNITY_EDITOR
                //TODO
                if (UnityEditor.EditorApplication.isPaused)
                {
                    return;
                }
#endif
                Clear();
            }
        }

        private void LateUpdate()
        {
            
        }

        private void Clear()
        {
            source.Stop();
            source.clip = null;
                
            if (asset != null)
            {
                asset.Release();
                asset = null;   
            }

            state = SoundAgentState.Idle;
        }
        
#if UNITY_EDITOR
        public override string ToString()
        {
            var res = $"state:{state}";
            if (isUsing)
            {
                res += $"   clipName:{(asset != null && asset.audioClip != null ? asset.audioClip.name : "")}";
            }

            return res;
        }
#endif
    }
}