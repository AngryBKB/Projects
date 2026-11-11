using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using Framework.Cryptography;
using Framework.Hash;
using Framework.Buffers;

namespace Framework.Core
{
    public static class AssetsInitializeHelper
    {
        private static UnityWebRequest webRequest;
        
        public static IEnumerator InitAssetsManifest(AssetsManifest assetsManifest, string path)
        {
            ClearWebRequest();
            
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
                        using var buffer = BinaryBufferPool.Get(data);
                        assetsManifest.OnDeserialize(buffer);
                    }
                }
            }

            Dispose();
        }

        public static IEnumerator InitAssetsCatalog(AssetsManifest assetsManifest, string path)
        {
            ClearWebRequest();
            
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
                            using var buffer = BinaryBufferPool.Get(data);
                            assetsManifest.UpdateAssetsCatalog(buffer);
                        }
                    }
                }
            }

            Dispose();
        }

        private static void ClearWebRequest()
        {
            if (webRequest != null)
            {
                webRequest.Dispose();
                webRequest = null;
            }
        }
        
        public static void Dispose()
        {
            ClearWebRequest();
        }
    }
}