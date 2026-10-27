using System;
using Framework.Logger;
using UnityEngine;

namespace Framework.Core.Game
{
    public enum SoundAgentState
    {
        Idle,
        LoadingAsset,
        Playing,
        Paused,
    }

    public class SoundAgent : MonoBehaviour
    {
        private AudioSource source;
        private SoundAgentState state;
        private bool controlled;
        private Asset asset;
        private bool pauseAfterLoading;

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
            if (config.Replay)
            {
                Clear();
            }
            else
            {
                ClearAsset();
            }
            
            source.volume = config.Volume;
            source.priority = config.Priority;
            source.spatialBlend = config.SpatialBlend;

            state = SoundAgentState.LoadingAsset;
            asset = Assets.current.LoadAssetAsync<AudioClip>(config.Asset);
            asset.OnComplete += OnAssetLoaded;
        }

        public void PlaySound(string assetPath, float volume, bool replay)
        {
            if (replay)
            {
                Clear();
            }
            else
            {
                ClearAsset();
            }
            
            source.volume = volume;

            state = SoundAgentState.LoadingAsset;
            asset = Assets.current.LoadAssetAsync<AudioClip>(assetPath);
            asset.OnComplete += OnAssetLoaded;
        }

        private void OnAssetLoaded(Asset _)
        {
            if (asset.isError)
            {
                Clear();
            }
            else
            {
                var audioClip = asset.audioClip;
                if (audioClip == null)
                {
                    Log.ErrorFormat("asset is not AudioClip {0}", asset.name);
                    Clear();
                }
                else
                {
                    if (source.clip != audioClip)
                    {
                        source.clip = audioClip;
                        source.Play();
                    }

                    if (pauseAfterLoading)
                    {
                        pauseAfterLoading = false;
                        source.Pause();
                        state = SoundAgentState.Paused;
                    }
                    else
                    {
                        state = SoundAgentState.Playing;
                    }
                }
            }
        }

        public void Pause()
        {
            if (state == SoundAgentState.Playing)
            {
                source.Pause();
                state = SoundAgentState.Paused;
            }
            else if (state == SoundAgentState.LoadingAsset)
            {
                pauseAfterLoading = true;
            }
        }

        public void UnPause()
        {
            if (state == SoundAgentState.Paused)
            {
                source.UnPause();
                state = SoundAgentState.Playing;
            }
            else if (state == SoundAgentState.LoadingAsset)
            {
                pauseAfterLoading = false;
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
            ClearAsset();
        }

        private void ClearAsset()
        {
            if (asset != null)
            {
                asset.OnComplete -= OnAssetLoaded;
                asset.Release();
                asset = null;
            }
            
            state = SoundAgentState.Idle;
            pauseAfterLoading = false;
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