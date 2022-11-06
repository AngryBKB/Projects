//using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Framework.Core
{
    public class XText : Text
    {
        [SerializeField]
        private string key;

        public string Key
        {
            get { return key; }
            set
            {
                if (value == key)
                {
                    return;
                }

                key = value;
                text = GameEntry.localization.Get(key);
            }
        }

        private string fntPath;
        private string matPath;
        private Asset fntAsset;
        private Asset matAsset;

        protected override void Awake()
        {
            base.Awake();
            if (!string.IsNullOrEmpty(key))
            {
#if UNITY_EDITOR
                if (Application.isPlaying)
                {
                    text = GameEntry.localization.Get(key);
                }
#else
                text = GameEntry.localization.Get(key);

#endif
            }
        }

        // public async UniTask Load(string fontPath, string materilaPath, Callback<XText> onLoaded = null)
        // {
        //     await (LoadFont(fontPath), LoadMaterial(materilaPath));
        //     if (IsDestroyed())
        //     {
        //         return;
        //     }
        //
        //     onLoaded.SInvoke(this);
        // }

        public Asset LoadFont(string fontPath, Callback<XText> onLoaded = null)
        {
            if (string.IsNullOrEmpty(fontPath))
            {
                return null;
            }

            fntAsset?.Release();
            fntPath = fontPath;
            
            var asset = GameEntry.assets.LoadAsset(fontPath);
            //await asset;
            asset.OnComplete += _ =>
            {
                if (IsDestroyed() || fntPath != fontPath)
                {
                    asset.Release();
                }
                else
                {
                    fntAsset = asset;
                    font = fntAsset?.font;
                    onLoaded.TryInvoke(this);
                }
            };

            return asset;
        }

        public void UnloadFont()
        {
            font = null;
            fntPath = "";
            if (fntAsset != null)
            {
                fntAsset.Release();
                fntAsset = null;
            }
        }

        public Asset LoadMaterial(string materialPath, Callback<XText> onLoaded = null)
        {
            if (string.IsNullOrEmpty(materialPath))
            {
                return null;
            }

            matAsset?.Release();
            matPath = materialPath;
            
            var asset = GameEntry.assets.LoadAsset(materialPath);
            //await asset;
            asset.OnComplete += _ =>
            {
                if (IsDestroyed() || matPath != materialPath)
                {
                    asset.Release();
                }
                else
                {
                    matAsset = asset;
                    material = matAsset?.material;
                    onLoaded.TryInvoke(this);
                }
            };

            return asset;
        }
        
        public void UnloadMaterial()
        {
            material = null;
            matPath = "";
            if (matAsset != null)
            {
                matAsset.Release();
                matAsset = null;
            }
        }

        protected override void OnDestroy()
        {
            UnloadFont();
            UnloadMaterial();
            base.OnDestroy();
        }
    }
}