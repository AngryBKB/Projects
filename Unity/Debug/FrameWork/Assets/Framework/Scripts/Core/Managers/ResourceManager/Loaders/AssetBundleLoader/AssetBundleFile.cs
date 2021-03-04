using UnityEngine;

namespace Framework.Core
{
    internal class AssetBundleFile : RefCounter
    {
        public AssetBundle assetBundle;
        private AssetBundleCreateRequest createRequest;

        public bool isDone { get; private set; }

        public bool isError { get; private set; }

        public string assetBundleName { get; private set; }

        public AssetBundleFile(string assetBundleName)
        {
            this.assetBundleName = assetBundleName;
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
                    createRequest = (AssetBundleCreateRequest) LoadFromFile(true);
                }
            }
            else
            {
                if (createRequest == null)
                {
                    assetBundle = (AssetBundle) LoadFromFile();
                }
                else
                {
                    assetBundle = createRequest.assetBundle;
                    createRequest = null;
                }

                OnAssetBundleLoaded();
            }
        }

        private object LoadFromFile(bool async = false)
        {
            var assetBundlePath = AssetBundleLoader.GetAssetBundlePath(assetBundleName);
            if (async)
            {
                return AssetBundle.LoadFromFileAsync(assetBundlePath);
            }

            return AssetBundle.LoadFromFile(assetBundlePath);
        }

        public bool Update()
        {
            if (isDone)
            {
                return false;
            }

            if (!createRequest.isDone)
            {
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
            isError = assetBundle == null;
        }

        public override void Dispose()
        {
            if (assetBundle != null)
            {
                assetBundle.Unload(true);
                assetBundle = null;
            }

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