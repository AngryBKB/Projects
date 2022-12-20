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
        private bool controled;
        private Asset asset;

        public bool isUsing
        {
            get { return state != SoundAgentState.Idle; }
        }

        public int Priority
        {
            get
            {
                if (controled)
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

            asset = GameEntry.assets.LoadAsset(config.Asset);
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
                Log.Error($"asset is not AudioClip{asset.name}");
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

        private void LateUpdate()
        {
            
        }

        public bool GetControled()
        {
            return controled;
        }
        
        public void SetControled(bool newControled)
        {
            controled = newControled;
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

        private void OnDestroy()
        {
            if (asset != null)
            {
                asset.Release();
                asset.OnComplete -= OnAssetLoaded;
                asset = null;
            }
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