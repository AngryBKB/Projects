using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Video;

namespace Framework.Core
{
    public partial class Asset : RefCounter, IEnumerator
    {
        public string name { get; private set; }

        public bool isDone { get; protected set; }

        public bool isError { get; protected set; }

        public Object asset { get; protected set; }
        
        public float progress { get; protected set; }
        
#if UNITY_EDITOR
        public string rootPath { get; set; }
#endif
        
        public override bool inUse
        {
            get
            {
                return !isError && base.inUse;
            }
        }

        protected readonly List<Object> subAssets = new List<Object>();

        private Callback<Asset> onComplete;

        public event Callback<Asset> OnComplete
        {
            add
            {
                if (isDone)
                {
                    value.TryInvoke(this);
                }
                else
                {
                    onComplete += value;
                }
            }
            remove { onComplete -= value; }
        }

        internal static Asset Empty(string name)
        {
            var asset = new Asset(name) {isDone = true, isError = true};
            asset.Retain();
            return asset;
        }

        internal Asset(string name)
        {
            this.name = name;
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

        protected virtual void OnAssetsLoaded(Object[] assets = null)
        {
            if (assets != null && assets.Length > 0)
            {
                asset = assets[0];
                for (var i = 1; i < assets.Length; i++)
                {
                    subAssets.Add(assets[i]);
                }
            }
            else
            {
                isError = true;
                Log.Error($"load asset failed: {name}");
            }

            progress = 1;
            isDone = true;
            InvokeComplete();
        }

        protected void InvokeComplete()
        {
            if (base.inUse)
            {
                onComplete.TryInvoke(this);
            }

            onComplete = null;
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
            progress = 0;
            isDone = false;
            isError = false;
            asset = null;
            subAssets.Clear();
            onComplete = null;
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

            assetData.RefCount = refCount;
            return assetData;
        }
#endif
        
#if UNITY_EDITOR
        public override string ToString()
        {
            var temp = name;
            if (temp.StartsWith(rootPath))
            {
                temp = temp.Substring(rootPath.Length);
            }
            
            return $"name:{temp}   ref:{refCount}   done:{isDone}   error:{isError}";
        }
#endif
    }

    public partial class Asset
    {
        public T GetAsset<T>() where T : Object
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

        public GameObject prefab
        {
            get { return asset as GameObject; }
        }

        public GameObject Instantiate()
        {
            if (prefab == null)
            {
                return null;
            }

            var go = Object.Instantiate(prefab);
            var keeper = go.AddComponent<AssetKeeper>();
            keeper.Init(this);
            go.name = prefab.name;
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

        public virtual Sprite GetSprite(string spriteName)
        {
            if (string.IsNullOrEmpty(spriteName))
            {
                return null;
            }

            foreach (var subAsset in subAssets)
            {
                if (subAsset.name == spriteName && subAsset is Sprite s)
                {
                    return s;
                }
            }

            return null;
        }
    }
}