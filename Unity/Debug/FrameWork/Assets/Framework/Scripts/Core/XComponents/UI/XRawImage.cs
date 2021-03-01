using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace Framework.Core {
    public class XRawImage : RawImage {
        private string texPath;
        private Asset texAsset;
        public Asset TexAsset {
            get { return texAsset; }
            set {
                texAsset?.Release();
                
                texAsset = value;
                texture = texAsset?.texture;
                color = texture == null ? Color.clear : Color.white;
            }
        }

        private string matPath;
        private Asset matAsset;
        public Asset MatAsset {
            get { return matAsset; }
            set {
                matAsset?.Release();
                
                matAsset = value;
                material = matAsset?.material;
            }
        }

        public async UniTask Load(string texturePath, string materilaPath, Callback<XRawImage> onLoaded = null) {
            await (LoadTexture(texturePath), LoadMaterial(materilaPath));
            if (IsDestroyed()) {
                return;
            }

            onLoaded.SInvoke(this);
        }
        
        public async UniTask LoadTexture(string texturePath, Callback<XRawImage> onLoaded = null) {
            texPath = texturePath;
            var asset = await Assets.LoadTask(texturePath);
            if (IsDestroyed() || texPath != texturePath) {
                asset.Release();
            }
            else {
                TexAsset = asset;
                onLoaded.SInvoke(this); 
            }
        }

        public async UniTask LoadMaterial(string materialPath, Callback<XRawImage> onLoaded = null) {
            matPath = materialPath;
            var asset = await Assets.LoadTask(materialPath);
            if (IsDestroyed() || matPath != materialPath) {
                asset.Release();
            }
            else {
                MatAsset = asset;
                onLoaded.SInvoke(this);
            }
        }

        protected override void OnDestroy() {
            texPath = "";
            matPath = "";
            TexAsset = null;
            MatAsset = null;
            base.OnDestroy();
        }
        
    }
}