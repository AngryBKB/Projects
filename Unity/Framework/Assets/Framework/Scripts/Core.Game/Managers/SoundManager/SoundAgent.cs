using Framework.Logger;
using UnityEngine;

namespace Framework.Core.Game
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
        private bool controlled;
        private Asset asset;

        public bool isUsing
        {
            get { return state != SoundAgentState.Idle; }
        }

        public int Priority
        {
            get
            {
                if (controlled)
                {
                    return int.MaxValue;
                }
                
                return source.priority;
            }
        }

        private void Awake()
        {
            source = GetComponent<AudioSource>();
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

            asset = Assets.current.LoadAssetAsync<AudioClip>(config.Asset);
            state = SoundAgentState.LoadingAsset;
            asset.OnComplete += OnAssetLoaded;
        }

        private void OnAssetLoaded(Asset _)
        {
            state = SoundAgentState.Playing;
            if (asset.isError)
            {
                Clear();
            }
            else if (asset.audioClip == null)
            {
                Log.ErrorFormat("asset is not AudioClip {0}", asset.name);
                Clear();
            }
            else if (source.clip != asset.audioClip)
            {
                source.clip = asset.audioClip;
                source.Play();
            }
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

        public bool GetControlled()
        {
            return controlled;
        }
        
        public void SetControlled(bool newControlled)
        {
            controlled = newControlled;
        }

        private void Clear()
        {
            source.Stop();
            source.clip = null;
                
            if (asset != null)
            {
                asset.Release();
                asset.OnComplete -= OnAssetLoaded;
                asset = null;   
            }

            state = SoundAgentState.Idle;
        }

        private void OnDestroy()
        {
            Clear();
        }

#if UNITY_EDITOR
        public void ToString(System.Text.StringBuilder builder)
        {
            builder.AppendFormat("state:{0}", state);
            if (isUsing)
            {
                builder.AppendFormat("   clipName:{0}", asset != null && asset.audioClip != null ? asset.audioClip.name : "");
            }

            builder.Append('\n');
        }
#endif
    }
}