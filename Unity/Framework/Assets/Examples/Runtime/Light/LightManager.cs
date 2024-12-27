using System.Collections.Generic;
using Framework.Core;
using Framework.Logger;
using UnityEngine;

namespace Examples
{
    public class LightManager : MonoSingleton<LightManager>
    {
        private Light mainLight;

        private LightProxy currentProxy;
        private readonly List<LightProxy> lightProxies = new List<LightProxy>();
        
        protected override void Init()
        {
            var go = new GameObject(nameof(Light));
            go.transform.SetParent(transform);
            mainLight = go.AddComponent<Light>();
            mainLight.lightmapBakeType = LightmapBakeType.Realtime;
            mainLight.type = LightType.Directional;
            SetShadowType(LightShadows.Soft);

            RenderSettings.sun = mainLight;
        }

        public void SetColor(Color color)
        {
            mainLight.color = color;
            mainLight.shadows = LightShadows.Soft;
        }

        public void SetShadowType(LightShadows shadows)
        {
            mainLight.shadows = shadows;
        }

        public void SetIntensity(float intensity)
        {
            mainLight.intensity = intensity;
        }
        
        private void SetLight(LightProxy proxy)
        {
            var cachedLight = proxy.GetLight();
            mainLight.transform.rotation = cachedLight.transform.rotation;
            mainLight.color = cachedLight.color;
            mainLight.intensity = cachedLight.intensity;
            mainLight.bounceIntensity = cachedLight.bounceIntensity;
            mainLight.cookie = cachedLight.cookie;
            mainLight.cookieSize = cachedLight.cookieSize;
            mainLight.flare = cachedLight.flare;
            mainLight.cullingMask = cachedLight.cullingMask;
            mainLight.renderMode = cachedLight.renderMode;

            var shadows = cachedLight.shadows;
            mainLight.shadows = shadows;
            
            if (shadows != LightShadows.None)
            {
                mainLight.shadowStrength = cachedLight.shadowStrength;
                mainLight.shadowResolution = cachedLight.shadowResolution;
                mainLight.shadowCustomResolution = cachedLight.shadowCustomResolution;
                mainLight.shadowBias = cachedLight.shadowBias;
                mainLight.shadowNormalBias = cachedLight.shadowNormalBias;
                mainLight.shadowNearPlane = cachedLight.shadowNearPlane;
            }
        }
        
        public void AddLight(LightProxy proxy)
        {
            var cachedLight = proxy.GetLight();
            if (cachedLight.type != LightType.Directional)
            {
                Log.Warning("only support directional light!");
                return;
            }

            var type = cachedLight.lightmapBakeType;
            if (type == LightmapBakeType.Baked)
            {
                Log.Warning("not support backed light!");
                return;
            }

            lightProxies.Add(proxy);
            CheckCurrentProxy();
        }

        public void RemoveLight(LightProxy proxy)
        {
            if (lightProxies.Remove(proxy))
            {
                CheckCurrentProxy();
            }
        }

        private void CheckCurrentProxy()
        {
            var count = lightProxies.Count;
            if (count == 0)
            {
                currentProxy = null;
                return;
            }

            var proxy = lightProxies[count - 1];
            if (proxy == currentProxy)
            {
                return;
            }

            currentProxy = proxy;
            SetLight(currentProxy);
        }
    }
}