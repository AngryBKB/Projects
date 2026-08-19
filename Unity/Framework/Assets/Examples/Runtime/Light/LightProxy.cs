using UnityEngine;

namespace Examples
{
    [RequireComponent(typeof(Light))]
    public class LightProxy : MonoBehaviour
    {
        private Light cachedLight;

        private void Awake()
        {
            cachedLight = GetComponent<Light>();
            cachedLight.enabled = false;
        }

        private void OnEnable()
        {
            if (LightManager.hasInstance)
            {
                LightManager.Instance.AddLight(this);
            }
        }

        private void OnDisable()
        {
            if (LightManager.hasInstance)
            {
                LightManager.Instance.RemoveLight(this);
            }
        }

        public Light GetLight()
        {
            return cachedLight;
        }
    }
}