using System.Collections.Generic;
using UnityEngine;

namespace Examples
{
    [RequireComponent(typeof(Camera))]
    public class CameraEffectHandler : MonoBehaviour
    {
        private RenderTexture temp;
        private readonly List<CameraEffect> effects = new List<CameraEffect>();

        private void OnEnable()
        {
            if (temp == null)
            {
                temp = RenderTexture.GetTemporary(Screen.width, Screen.height);
            }

            if (effects.Count == 0)
            {
                enabled = false;
            }
        }  

        private void OnRenderImage(RenderTexture src, RenderTexture dest)
        {
            foreach (var effect in effects)
            {
                temp.DiscardContents();
                effect.OnRender(src, temp);
                (src, temp) = (temp, src);
            }

            Graphics.Blit(src, dest);
            if (effects.Count == 0)
            {
                enabled = false;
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
            if (temp != null)
            {
                RenderTexture.ReleaseTemporary(temp);
            }
        }
    }
}