using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace Framework.Core {
    public class XRawImage : RawImage {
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
            var asset = await Assets.LoadTask(texturePath);
            if (IsDestroyed()) {
                return;
            }

            TexAsset = asset;
            onLoaded.SInvoke(this);
        }

        public async UniTask LoadMaterial(string materialPath, Callback<XRawImage> onLoaded = null) {
            var asset = await Assets.LoadTask(materialPath);
            if (IsDestroyed()) {
                return;
            }

            MatAsset = asset;
            onLoaded.SInvoke(this);
        }

        public async UniTask LoadTextureFrom(string url, Callback<XRawImage> onLoaded = null) {
            var webRequest = UnityWebRequest.Get(url);
            var handler = new DownloadHandlerTexture(true);
            webRequest.downloadHandler = handler;

            try {
                await webRequest.SendWebRequest();
            }
            catch (Exception e) {
                Log.Exception(e);
            }
  
            if (IsDestroyed()) {
                return;
            }

            if (texAsset != null) {
                texAsset.Release();
                texAsset = null;
            }
            
            if (webRequest.result > UnityWebRequest.Result.Success) {
                Log.Error(webRequest.error);
                texture = null;
            }
            else {
                texture = handler.texture;
            }
 
            color = texture == null ? Color.clear : Color.white;
            onLoaded.SInvoke(this);
        }

        protected override void OnDestroy() {
            TexAsset = null;
            MatAsset = null;
            base.OnDestroy();
        }
        
    }
}