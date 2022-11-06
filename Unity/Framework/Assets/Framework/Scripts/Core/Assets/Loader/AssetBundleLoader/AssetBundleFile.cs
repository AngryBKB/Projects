using UnityEngine;

namespace Framework.Core
{
    internal class AssetBundleFile : RefCounter
    {
        public AssetBundle assetBundle { get; private set; }
        private AssetBundleCreateRequest createRequest;

        public bool isDone { get; private set; }

        public bool isError { get; private set; }
        
        public float progress { get; protected set; }

        public string assetBundleName { get; private set; }
        
        public string assetBundlePath { get; private set; }

        public override bool inUse
        {
            get
            {
                return !isError && base.inUse;
            }
        }

        public AssetBundleFile(string assetBundleName, string assetBundlePath)
        {
            this.assetBundleName = assetBundleName;
            this.assetBundlePath = assetBundlePath;
        }

        public void Load(bool async)
        {
            if (isDone)
            {
                return;
            }

            if (async)
            {
                if (createRequest == null)
                {
                    createRequest = AssetBundle.LoadFromFileAsync(assetBundlePath);
                }
            }
            else
            {
                if (createRequest == null)
                {
                    assetBundle = AssetBundle.LoadFromFile(assetBundlePath);
                }
                else
                {
                    assetBundle = createRequest.assetBundle;
                    createRequest = null;
                }

                OnAssetBundleLoaded();
            }
        }

        public bool Update()
        {
            if (isDone)
            {
                return false;
            }

            if (!createRequest.isDone)
            {
                progress = createRequest.progress;
                return true;
            }

            assetBundle = createRequest.assetBundle;
            OnAssetBundleLoaded();

            createRequest = null;
            return false;
        }

        private void OnAssetBundleLoaded()
        {
            isDone = true;
            progress = 1;
            isError = assetBundle == null;
        }

        public override void Dispose()
        {
            if (assetBundle != null)
            {
                assetBundle.Unload(true);
                assetBundle = null;
            }

            progress = 0;
            isDone = false;
            isError = false;
            createRequest = null;
            assetBundleName = "";
        }

#if UNITY_EDITOR
        public override string ToString()
        {
            return $"name:{assetBundleName}   ref:{refCount}   done:{isDone}   error:{isError}";
        }
#endif
    }
}