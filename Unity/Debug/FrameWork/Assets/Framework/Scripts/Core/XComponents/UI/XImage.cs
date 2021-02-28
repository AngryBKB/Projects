using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace Framework.Core {
    public class XImage : Image {
        private string spName;
        
        private Asset imgAsset;
        public Asset ImgAsset {
            get { return imgAsset; }
            set {
                imgAsset?.Release();
        
                imgAsset = value;
                sprite = imgAsset?.GetSprite(spName);
                color = sprite == null ? Color.clear : Color.white;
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
        
        public async UniTask Load(string spritePath, string spriteName, string materilaPath, Callback<XImage> onLoaded = null) {
            await (LoadSprite(spritePath, spriteName), LoadMaterial(materilaPath));
            if (IsDestroyed()) {
                return;
            }
            
            onLoaded.SInvoke(this);
        }
        
        public async UniTask LoadSprite(string spritePath, string spriteName, Callback<XImage> onLoaded = null) {
            var asset = await Assets.LoadTask(spritePath);
            if (IsDestroyed()) {
                return;
            }

            spName = spriteName;
            ImgAsset = asset;
            onLoaded.SInvoke(this);
        }
        
        public async UniTask LoadMaterial(string materialPath, Callback<XImage> onLoaded = null) {
            var asset = await Assets.LoadTask(materialPath);
            if (IsDestroyed()) {
                return;
            }

            MatAsset = asset;
            onLoaded.SInvoke(this);
        }
        
        public async UniTask LoadImageFrom(string url, Callback<XImage> onLoaded = null) {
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

            spName = "";
            if (imgAsset != null) {
                imgAsset.Release();
                imgAsset = null;
            }
            
            if (webRequest.result > UnityWebRequest.Result.Success) {
                Log.Error(webRequest.error);
                sprite = null;
            }
            else {
                var texture = handler.texture;
                sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.zero, 1f);
            }

            color = sprite == null ? Color.clear : Color.white;
            onLoaded.SInvoke(this);
        }
        
        protected override void OnDestroy() {
            spName = "";
            ImgAsset = null;
            MatAsset = null;
            base.OnDestroy();
        }
    }
}