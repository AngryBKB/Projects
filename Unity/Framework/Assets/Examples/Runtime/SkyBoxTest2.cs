using UnityEngine;

namespace Examples
{
    public class SkyBoxTest2 : MonoBehaviour
    {
        [SerializeField]
        private Material material;
        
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

        private void Start()
        {
            RenderSettings.skybox = material;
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
            RenderSettings.skybox = null;
            RenderSettings.sun = null;
            RenderSettings.fog = false;
        }
    }
}