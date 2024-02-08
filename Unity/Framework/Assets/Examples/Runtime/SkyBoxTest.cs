using Framework.Core;
using UnityEngine;

namespace Examples
{
    public class SkyBoxTest : MonoBehaviour
    {
        [SerializeField]
        private string material;
        
        [SerializeField]
        private bool fog = true;

        [SerializeField] 
        private Color color = new Color(0.5f, 0.5f, 0.5f, 1);

        [SerializeField]
        private FogMode mode = FogMode.Linear;

        [SerializeField]
        private float start;
        
        [SerializeField]
        private float end = 300;
        
        [SerializeField, Min(0)]
        private float density = 0.01f;
        
        private Asset asset;

        private void Start()
        {
            if (!string.IsNullOrEmpty(material))
            {
                asset = GameEntry.assets.LoadAssetAsync<Material>(material);
                asset.OnComplete += _ =>
                {
                    if (this == null)
                    {
                        asset.Release();
                        asset = null;
                        return;
                    }

                    RenderSettings.skybox = asset.material;
                };
            }

            RenderSettings.sun = FindObjectOfType<Light>();

            RenderSettings.fog = fog;
            RenderSettings.fogMode = mode;
            RenderSettings.fogColor = color;
            RenderSettings.fogStartDistance = start;
            RenderSettings.fogEndDistance = end;
            RenderSettings.fogDensity = density;
        }

        private void OnDestroy()
        {
            if (asset != null)
            {
                asset.Release();
                asset = null;
            }

            RenderSettings.skybox = null;
            RenderSettings.sun = null;
            RenderSettings.fog = false;
        }
    }
}