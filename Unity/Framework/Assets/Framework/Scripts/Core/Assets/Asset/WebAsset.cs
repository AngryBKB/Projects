using System;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
using Object = UnityEngine.Object;

namespace Framework.Core
{
    public class WebAsset : Asset
    {
        private UnityWebRequest webRequest;

        internal WebAsset(string name) : base(name)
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

            OnAssetsLoaded();
            return false;
        }

        protected override void OnAssetsLoaded(Object[] assets = null)
        {
            progress = 1;
            isDone = true;
            isError = webRequest.IsError();

            if (isError)
            {
                Log.Error($"load asset failed: {name}  {webRequest.error}");
            }
            
            InvokeComplete();
        }

        private AudioClip clip;

        public override AudioClip audioClip
        {
            get
            {
                if (isError)
                {
                    return null;
                }

                if (clip == null)
                {
                    clip = DownloadHandlerAudioClip.GetContent(webRequest);
                }

                return clip;
            }
        }

        public override Texture texture
        {
            get { return texture2D; }
        }

        private Texture2D text2d;

        public override Texture2D texture2D
        {
            get
            {
                if (isError)
                {
                    return null;
                }

                if (text2d == null)
                {
                    text2d = DownloadHandlerTexture.GetContent(webRequest);
                }

                return text2d;
            }
        }

        private Sprite sp;

        public override Sprite sprite
        {
            get
            {
                if (isError)
                {
                    return null;
                }

                if (sp == null)
                {
                    var texture2d = texture2D;
                    sp = Sprite.Create(texture2d, new Rect(0, 0, texture2d.width, texture2d.height), Vector2.zero);
                }

                return sp;
            }
        }

        // public override Sprite GetSprite(string spriteName)
        // {
        //     return sprite;
        // }

        public override void Dispose()
        {
            if (webRequest != null)
            {
                webRequest.Dispose();
                webRequest = null;
            }

            sp = null;
            clip = null;
            text2d = null;
            base.Dispose();
        }
    }
}