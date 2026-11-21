using System;
using UnityEngine;
using System.Collections;
using Framework.ActionLists;
using Framework.Logger;
using UnityEngine.Video;
using Object = UnityEngine.Object;

namespace Framework.Core
{
    public partial class Asset : RefCounter, IEnumerator
    {
        public string name { get; private set; }
        
        public string key { get; private set; }
        
        public Type type { get; private set; }

        public bool isDone { get; protected set; }

        public bool isError { get; protected set; }

        public Object asset { get; protected set; }
        
        public Object[] allAssets { get; protected set; }
        
        public float progress { get; protected set; }

        public bool stayInMemory;

#if UNITY_EDITOR
        public string rootPath { get; set; }
#endif
        
        public override bool inUse
        {
            get
            {
                return !isError && (stayInMemory || base.inUse);
            }
        }

        private ActionTList<Asset> onComplete;

        public event Action<Asset> OnComplete
        {
            add
            {
                if (isDone)
                {
                    try
                    {
                        value.Invoke(this);
                    }
                    catch (Exception e)
                    {
                        Log.Exception(e);
                    }
                }
                else
                {
                    if (onComplete == null)
                    {
                        onComplete = new ActionTList<Asset>();
                    }
                    
                    onComplete.Add(value);
                }
            }
            remove
            {
                if (onComplete != null)
                {
                    onComplete.Remove(value);
                }
            }
        }

        internal static Asset Empty(string name, Type type)
        {
            var asset = new Asset(name, type) { isDone = true, isError = true };
            asset.Retain();
            return asset;
        }

        internal Asset(string name, Type type) : this(name, name, type)
        {
            
        }

        internal Asset(string name, string key, Type type)
        {
            this.name = name;
            this.key = key;
            this.type = type;
        }

        internal virtual void Load(bool async)
        {
        }

        public virtual void WaitForAsyncComplete()
        {
            Load(false);
        }

        internal virtual bool Update()
        {
            return false;
        }

        protected void AssetLoadCompleted()
        {
            OnAssetLoadCompleted();
            
            if (isError)
            {
                Log.ErrorFormat("load asset failed: {0}", name);
            }
            
            progress = 1;
            isDone = true;
            InvokeComplete();
        }

        protected virtual void OnAssetLoadCompleted()
        {
            isError = asset == null || allAssets == null || allAssets.Length == 0;
        }

        protected void InvokeComplete()
        {
            if (onComplete != null)
            {
                onComplete.Invoke(this);
                onComplete = null;
            }
        }

        public bool MoveNext()
        {
            return !isDone;
        }

        public void Reset()
        {
        }

        public object Current
        {
            get { return null; }
        }

        public override void Dispose()
        {
            name = "";
            key = "";
            type = null;
            progress = 0;
            isDone = false;
            isError = false;
            asset = null;
            allAssets = null;
            onComplete = null;
            
            if (AssetsMapper.hasInstance)
            {
                AssetsMapper.Instance.RemoveAsset(this);
            }
            
            base.Dispose();
        }
        
        
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        internal virtual AssetsDebuggerAssetData CreateAssetsDebuggerAssetData()
        {
            var assetData = new AssetsDebuggerAssetData
            {
                assetPath = name
            };
            if (isDone)
            {
                if (isError)
                {
                    assetData.status = "Failed";
                }
                else
                {
                    assetData.status = "Success";
                }
            }
            else
            {
                assetData.status = "Loading";
            }

            assetData.refCount = refCount;
            return assetData;
        }
#endif
        
#if UNITY_EDITOR
        public virtual void ToString(System.Text.StringBuilder builder)
        {
            var temp = name;
            if (temp.StartsWith(rootPath))
            {
                temp = temp.Substring(rootPath.Length);
            }

            builder.AppendFormat("name:{0}   ref:{1}   type:{2}   done:{3}   error:{4}\n", temp, refCount, type.Name, isDone, isError);
        }
#endif
    }

    public partial class Asset
    {
        public T Cast<T>() where T : Object
        {
            return asset as T;
        }
        
        public TextAsset textAsset
        {
            get { return asset as TextAsset; }
        }

        public Font font
        {
            get { return asset as Font; }
        }

        public Material material
        {
            get { return asset as Material; }
        }

        public virtual Texture texture
        {
            get { return asset as Texture; }
        }

        public virtual Texture2D texture2D
        {
            get { return asset as Texture2D; }
        }

        public Texture3D texture3D
        {
            get { return asset as Texture3D; }
        }

        public virtual Sprite sprite
        {
            get
            {
                return asset as Sprite;
            }
        }

        public GameObject gameObject
        {
            get { return asset as GameObject; }
        }

        public GameObject Instantiate(Transform parent = null, bool worldPositionStays = false)
        {
            if (gameObject == null)
            {
                return null;
            }

            var go = Object.Instantiate(gameObject, parent, worldPositionStays);
            var keeper = go.AddComponent<AssetKeeper>();
            keeper.Set(this);
            go.name = gameObject.name;
            return go;
        }

        public virtual AudioClip audioClip
        {
            get { return asset as AudioClip; }
        }

        public AnimationClip animationClip
        {
            get { return asset as AnimationClip; }
        }

        public VideoClip videoClip
        {
            get
            {
                return asset as VideoClip;
            }
        }

        public T Find<T>(string assetName) where T : Object
        {
            AssetsMapper.Instance.FindAsset<T>(this, assetName, out var t);
            return t;
        }

        public virtual Sprite GetSprite(string spriteName)
        {
            AssetsMapper.Instance.FindAsset<Sprite>(this, spriteName, out var outSprite);
            return outSprite;
        }
    }
}