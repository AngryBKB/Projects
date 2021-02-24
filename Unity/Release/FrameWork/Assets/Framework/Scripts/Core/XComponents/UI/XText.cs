using Cysharp.Threading.Tasks;
using UnityEngine.UI;

namespace Framework.Core {
    public class XText : Text {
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

        public async UniTask Load(string fontPath, string materilaPath, Callback<XText> onLoaded = null) {
            await (LoadFont(fontPath), LoadMaterial(materilaPath));
            if (IsDestroyed()) {
                return;
            }

            onLoaded?.Invoke(this);
        }
        
        public async UniTask LoadFont(string fontPath, Callback<XText> onLoaded = null) {
            var asset = await Assets.LoadTask(fontPath);
            if (IsDestroyed()) {
                return;
            }
            
            FontAsset = asset;
            onLoaded?.Invoke(this);
        }

        public async UniTask LoadMaterial(string materialPath, Callback<XText> onLoaded = null) {
            var asset = await Assets.LoadTask(materialPath);
            if (IsDestroyed()) {
                return;
            }
            
            MatAsset = asset;
            onLoaded?.Invoke(this);
        }
        
        protected override void OnDestroy() {
            FontAsset = null;
            MatAsset = null;
            base.OnDestroy();
        }
    }
}