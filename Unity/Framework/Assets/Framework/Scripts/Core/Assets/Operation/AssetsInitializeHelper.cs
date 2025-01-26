using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using Framework.Cryptography;
using Framework.Hash;

namespace Framework.Core
{
    public static class AssetsInitializeHelper
    {
        private static UnityWebRequest webRequest;
        
        public static IEnumerator InitAssetsManifest(AssetsManifest assetsManifest, string path)
        {
            webRequest = UnityWebRequest.Get(path);
            yield return webRequest.SendWebRequest();

            if (webRequest.IsError())
            {
                Debug.LogError(webRequest.error);
            }
            else
            {
                var data = webRequest.downloadHandler.data;
                if (data != null)
                {
                    var hash = Crc32Utility.Value(data);
                    if (hash != assetsManifest.GetAssetsManifestHash())
                    {
                        using var holder = BinaryBufferPool.GetHolder(data);
                        assetsManifest.OnDeserialize(holder.buffer);
                    }
                }
            }

            Dispose();
        }

        public static IEnumerator InitAssetsCatalog(AssetsManifest assetsManifest, string path)
        {
            webRequest = UnityWebRequest.Get(path);
            yield return webRequest.SendWebRequest();
            if (webRequest.responseCode != 404)
            {
                if (webRequest.IsError())
                {
                    Debug.LogWarning(webRequest.error);
                }
                else
                {
                    var data = webRequest.downloadHandler.data;
                    if (data != null)
                    {
                        var hash = Crc32Utility.Value(data);
                        if (hash != assetsManifest.GetAssetsCatalogHash())
                        {
                            using var holder = BinaryBufferPool.GetHolder(data);
                            assetsManifest.UpdateAssetsCatalog(holder.buffer);
                        }
                    }
                }
            }

            Dispose();
        }

        public static void Dispose()
        {
            if (webRequest != null)
            {
                webRequest.Dispose();
                webRequest = null;
            }
        }
    }
}