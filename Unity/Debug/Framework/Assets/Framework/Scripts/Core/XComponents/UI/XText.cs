using Cysharp.Threading.Tasks;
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
                text = GameEntry.localization.Get(key); //Language.Get(key);
            }
        }

        private string fntPath;
        private Asset fontAsset;

        public Asset FontAsset
        {
            get { return fontAsset; }
            set
            {
                fontAsset?.Release();

                fontAsset = value;
                font = fontAsset?.font;

                fntPath = "";
            }
        }

        private string matPath;
        private Asset matAsset;

        public Asset MatAsset
        {
            get { return matAsset; }
            set
            {
                matAsset?.Release();

                matAsset = value;
                material = matAsset?.material;

                matPath = "";
            }
        }

        public static Callback<XText> onAwake;

        public static void OnAwake(XText text)
        {
            if (!string.IsNullOrEmpty(text.key))
            {
                text.text = GameEntry.localization.Get(text.key); //Language.Get(text.key);
            }
        }

        protected override void Awake()
        {
            base.Awake();
            onAwake.SInvoke(this);
        }

        public async UniTask Load(string fontPath, string materilaPath, Callback<XText> onLoaded = null)
        {
            await (LoadFont(fontPath), LoadMaterial(materilaPath));
            if (IsDestroyed())
            {
                return;
            }

            onLoaded.SInvoke(this);
        }

        public async UniTask LoadFont(string fontPath, Callback<XText> onLoaded = null)
        {
            if (string.IsNullOrEmpty(fontPath))
            {
                return;
            }

            fntPath = fontPath;
            var asset = await Assets.LoadAssetTask(fontPath);
            if (IsDestroyed() || fntPath != fontPath)
            {
                asset.Release();
            }
            else
            {
                FontAsset = asset;
                onLoaded.SInvoke(this);
            }
        }

        public async UniTask LoadMaterial(string materialPath, Callback<XText> onLoaded = null)
        {
            if (string.IsNullOrEmpty(materialPath))
            {
                return;
            }

            matPath = materialPath;
            var asset = await Assets.LoadAssetTask(materialPath);
            if (IsDestroyed() || matPath != materialPath)
            {
                asset.Release();
            }
            else
            {
                MatAsset = asset;
                onLoaded.SInvoke(this);
            }
        }

        protected override void OnDestroy()
        {
            MatAsset = null;
            FontAsset = null;
            base.OnDestroy();
        }
    }
}