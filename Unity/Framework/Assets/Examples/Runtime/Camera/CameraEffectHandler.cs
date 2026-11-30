using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Examples
{
    [RequireComponent(typeof(Camera))]
    public class CameraEffectHandler : MonoBehaviour
    {
        private Camera cachedCamera;
        private RTHandle temp0;
        private RTHandle temp1;
        private readonly List<CameraEffect> effects = new List<CameraEffect>();

        private const string Name0 = nameof(CameraEffectHandler) + nameof(temp0);
        private const string Name1 = nameof(CameraEffectHandler) + nameof(temp1);

        private void OnEnable()
        {
            if (cachedCamera == null)
            {
                cachedCamera = GetComponent<Camera>();
            }

            CameraRenderPassRegistry.Register(cachedCamera, this);
            if (effects.Count == 0)
            {
                enabled = false;
            }
        }

        private void OnDisable()
        {
            CameraRenderPassRegistry.Unregister(cachedCamera, this);
        }

        internal bool HasActiveEffects => effects.Count > 0;

        internal void ExecuteEffects(CommandBuffer cmd, in RenderTextureDescriptor desc, RTHandle src, RTHandle dest)
        {
            RenderingUtils.ReAllocateIfNeeded(ref temp0, desc, FilterMode.Bilinear, TextureWrapMode.Clamp, name: Name0);
            RenderingUtils.ReAllocateIfNeeded(ref temp1, desc, FilterMode.Bilinear, TextureWrapMode.Clamp, name: Name1);

            var source = src;
            var a = temp0;
            var b = temp1;

            foreach (var effect in effects)
            {
                effect.OnRender(cmd, source, a);
                source = a;
                (a, b) = (b, a);
            }

            Blitter.BlitCameraTexture(cmd, source, dest);
        }

        public void AddEffect(CameraEffect effect)
        {
            effects.Add(effect);
            enabled = true;
        }
        
        public void RemoveEffect(CameraEffect effect)
        {
            effects.Remove(effect);
            if (effects.Count == 0)
            {
                enabled = false;
            }
        }

        private void OnDestroy()
        {
            ReleaseTargets();
        }

        private void ReleaseTargets()
        {
            if (temp0 != null)
            {
                temp0.Release();
                temp0 = null;
            }
            
            if (temp1 != null)
            {
                temp1.Release();
                temp1 = null;
            }
        }
    }
}
