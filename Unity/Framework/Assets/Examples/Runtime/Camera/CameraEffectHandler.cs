using System.Collections.Generic;
using UnityEngine;

namespace Examples
{
    [RequireComponent(typeof(Camera))]
    public class CameraEffectHandler : MonoBehaviour
    {
        private Camera cachedCamera;
        private RenderTexture temp0;
        private RenderTexture temp1;
        private readonly List<CameraEffect> effects = new List<CameraEffect>();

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

        internal void ExecuteEffects(RenderTexture src, RenderTexture dest)
        {
            EnsureTargets(src.width, src.height, src.format);

            var source = src;
            var target = temp0;
            foreach (var effect in effects)
            {
                target.DiscardContents();
                effect.OnRender(source, target);
                source = target;
                target = target == temp0 ? temp1 : temp0;
            }

            Graphics.Blit(source, dest);
            if (effects.Count == 0)
            {
                enabled = false;
            }
        }

        private void EnsureTargets(int width, int height, RenderTextureFormat format)
        {
            if (temp0 != null && (temp0.width != width || temp0.height != height || temp0.format != format))
            {
                ReleaseTargets();
            }

            if (temp0 == null)
            {
                temp0 = RenderTexture.GetTemporary(width, height, 0, format);
                temp1 = RenderTexture.GetTemporary(width, height, 0, format);
            }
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
                RenderTexture.ReleaseTemporary(temp0);
                temp0 = null;
            }

            if (temp1 != null)
            {
                RenderTexture.ReleaseTemporary(temp1);
                temp1 = null;
            }
        }
    }
}
