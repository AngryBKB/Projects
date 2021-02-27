using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Framework.Core {
    public class XText : Text {
        [SerializeField]
        private string key;

        public string Key {
            get { return key; }
            set {
                if (value == key) {
                    return;
                }

                key = value;
                text = Language.Get(key);
            }
        }

        private Asset fontAsset;
        public Asset FontAsset {
            get { return fontAsset; }
            set {
                fontAsset?.Release();

                fontAsset = value;
                font = fontAsset?.font;
            }
        }
        
        private Asset matAsset;
        public Asset MatAsset {
            get { return matAsset; }
            set {
                matAsset?.Release();
                
                matAsset = value;
                material = matAsset?.material;
            }
        }

        public static Callback<XText> onAwake;

        public static void OnAwake(XText text) {
            if (!string.IsNullOrEmpty(text.key)) {
                text.text = Language.Get(text.key);
            }
        }

        protected override void Awake() {
            base.Awake();
            onAwake.SInvoke(this);
        }

        public async UniTask Load(string fontPath, string materilaPath, Callback<XText> onLoaded = null) {
            await (LoadFont(fontPath), LoadMaterial(materilaPath));
            if (IsDestroyed()) {
                return;
            }

            onLoaded.SInvoke(this);
        }
        
        public async UniTask LoadFont(string fontPath, Callback<XText> onLoaded = null) {
            var asset = await Assets.LoadTask(fontPath);
            if (IsDestroyed()) {
                return;
            }
            
            FontAsset = asset;
            onLoaded.SInvoke(this);
        }

        public async UniTask LoadMaterial(string materialPath, Callback<XText> onLoaded = null) {
            var asset = await Assets.LoadTask(materialPath);
            if (IsDestroyed()) {
                return;
            }
            
            MatAsset = asset;
            onLoaded.SInvoke(this);
        }
        
        protected override void OnDestroy() {
            FontAsset = null;
            MatAsset = null;
            base.OnDestroy();
        }
    }
}