using Framework.Core;
using UnityEngine;

namespace Examples
{
    public class SkyBoxTest : MonoBehaviour
    {
        private Skybox skybox;
        private Asset asset;
        
        private void Start()
        {
            var cam = CameraManager.Instance.main;
            skybox = cam.gameObject.RequireComponent<Skybox>();
            
            asset = GameEntry.assets.LoadAssetAsync<Material>("Materials/Skybox Cubemap Extended Night.mat");
            asset.OnComplete += _ =>
            {
                if (this == null)
                {
                    asset.Release();
                    asset = null;
                    return;
                }

                skybox.material = asset.material;
            };
        }

        private void OnDestroy()
        {
            if (asset != null)
            {
                asset.Release();
                asset = null;
            }

            if (skybox != null)
            {
                skybox.material = null;
            }
        }
    }
}