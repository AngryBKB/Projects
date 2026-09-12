using System;
using System.IO;
using Framework.Logger;
using UnityEngine;
using UnityEngine.Networking;

namespace Framework.Core
{
    public class WebAsset : Asset
    {
        private UnityWebRequest webRequest;

        internal WebAsset(string name, Type type) : base(name, type)
        {
        }

        internal override void Load(bool async)
        {
            if (!async)
            {
                throw new Exception("web asset must be loaded asynchronously");
            }

            if (isDone || webRequest != null)
            {
                return;
            }

            webRequest = UnityWebRequest.Get(name);
            webRequest.downloadHandler = GetHandler();
            webRequest.SendWebRequest();
        }

        private DownloadHandler GetHandler()
        {
            DownloadHandler handler;
            var extension = Path.GetExtension(name);
            if (string.IsNullOrEmpty(extension))
            {
                handler = new DownloadHandlerBuffer();
            }
            else
            {
                switch (extension.ToLower())
                {
                    case ".mp3":
                        handler = new DownloadHandlerAudioClip(name, AudioType.MPEG);
                        break;
                    case ".ogg":
                        handler = new DownloadHandlerAudioClip(name, AudioType.OGGVORBIS);
                        break;
                    case ".wav":
                        handler = new DownloadHandlerAudioClip(name, AudioType.WAV);
                        break;
                    case ".png":
                    case ".jpg":
                    case ".tga":
                    case ".psd":
                        handler = new DownloadHandlerTexture();
                        break;
                    default:
                        handler = new DownloadHandlerBuffer();
                        break;
                }
            }

            return handler;
        }

        internal override bool Update()
        {
            if (isDone)
            {
                return false;
            }

            if (!webRequest.isDone)
            {
                progress = webRequest.downloadProgress;
                return true;
            }

            if (webRequest.IsError())
            {
                Log.Error(webRequest.error);
            }
            else
            {
                if (type == typeof(AudioClip))
                {
                    asset = DownloadHandlerAudioClip.GetContent(webRequest);
                }
                else if (type == typeof(Texture))
                {
                    asset = DownloadHandlerTexture.GetContent(webRequest);
                }
                else if (type == typeof(Sprite))
                {
                    var texture2d = DownloadHandlerTexture.GetContent(webRequest);
                    asset = Sprite.Create(texture2d, new Rect(0, 0, texture2d.width, texture2d.height), Vector2.zero);
                }
                else
                {
                    asset = new TextAsset(DownloadHandlerBuffer.GetContent(webRequest));
                }
            }
            
            AssetLoadCompleted();
            return false;
        }

        protected override void OnAssetLoadCompleted()
        {
            isError = asset == null;
        }

        public override void Dispose()
        {
            if (webRequest != null)
            {
                webRequest.Dispose();
                webRequest = null;
            }
            
            base.Dispose();
        }
    }
}