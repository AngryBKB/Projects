using System.Collections.Generic;
using UnityEngine;

namespace Platformer
{
    public class Fadable : MonoBehaviour, IFadable
    {
        [SerializeField]
        private float fadeAlpha = 0.2f;

        [SerializeField]
        private float fadeInTime = 0.2f;

        [SerializeField]
        private float fadeOutTime = 0.15f;
        
        private readonly List<Renderer> renderers = new List<Renderer>();

        private int flag;
        private float alpha = 1;
        private float fadeInVelocity;
        private float fadeOutVelocity;

        private void Start()
        {
            gameObject.GetComponentsInChildren(renderers);

            for (var i = 0; i < renderers.Count; i++)
            {
                var mat = renderers[i].sharedMaterial;
                if (mat.shader.name == "Standard" && (int)mat.GetFloat("_Mode") == 0)
                {
                    continue;
                }

                renderers.RemoveAt(i);
                i -= 1;
            }
        }

        private void LateUpdate()
        {
            if (flag == 0 && alpha < 1)
            {
                alpha = Mathf.SmoothDamp(alpha, 1, ref fadeOutVelocity, fadeOutTime);
                UpdateRender();
            }
            
            flag = 0;
        }

        public void FadeIn()
        {
            if (flag == 0 && Mathf.Approximately(alpha, 1))
            {
                fadeInVelocity = 0;
            }

            alpha = Mathf.SmoothDamp(alpha, fadeAlpha, ref fadeInVelocity, fadeInTime);
            UpdateRender();
            flag = 1;
            fadeOutVelocity = 0;
        }

        public void FadeOut()
        {
            
        }

        private void UpdateRender()
        {
            var mode = RenderingMode.Transparent;
            if (alpha >= 0.999f)
            {
                alpha = 1;
                mode = RenderingMode.Opaque;
            }
            
            foreach (var r in renderers)
            {
                var mat = r.sharedMaterial;
                if (mat.shader.name == "Standard")
                {
                    mat = r.material;
                    SetMaterialRenderingMode(mat, mode);

                    var color = mat.color;
                    color.a = alpha;
                    mat.color = color;
                    
                    r.material = mat;
                }
            }
        }

        private static void SetMaterialRenderingMode(Material mat, RenderingMode mode)
        {
            mat.SetFloat("_Mode", (float)mode);

            int srcBlend;
            int dstBlend;
            int zwrite;
            bool alphaTest;
            bool alphaBlend;
            bool alphaPreMul;
            int renderQueue;

            switch (mode)
            {
                case RenderingMode.Opaque:
                    srcBlend = (int)UnityEngine.Rendering.BlendMode.One;
                    dstBlend = (int)UnityEngine.Rendering.BlendMode.Zero;
                    zwrite = 1;
                    alphaTest = false;
                    alphaBlend = false;
                    alphaPreMul = false;
                    renderQueue = -1;
                    break;
                case RenderingMode.Cutout:
                    srcBlend = (int)UnityEngine.Rendering.BlendMode.One;
                    dstBlend = (int)UnityEngine.Rendering.BlendMode.Zero;
                    zwrite = 1;
                    alphaTest = true;
                    alphaBlend = false;
                    alphaPreMul = false;
                    renderQueue = 2450;
                    break;
                case RenderingMode.Fade:
                    srcBlend = (int)UnityEngine.Rendering.BlendMode.SrcAlpha;
                    dstBlend = (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha;
                    zwrite = 0;
                    alphaTest = false;
                    alphaBlend = true;
                    alphaPreMul = false;
                    renderQueue = 3000;
                    break;
                case RenderingMode.Transparent:
                    srcBlend = (int)UnityEngine.Rendering.BlendMode.One;
                    dstBlend = (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha;
                    zwrite = 0;
                    alphaTest = false;
                    alphaBlend = false;
                    alphaPreMul = true;
                    renderQueue = 3000;
                    break;
                default:
                    srcBlend = 0;
                    dstBlend = 0;
                    zwrite = 0;
                    alphaTest = false;
                    alphaBlend = false;
                    alphaPreMul = false;
                    renderQueue = 0;
                    break;
            }

            mat.SetInt("_SrcBlend", srcBlend);
            mat.SetInt("_DstBlend", dstBlend);
            mat.SetInt("_ZWrite", zwrite);
            if (alphaTest)
            {
                mat.EnableKeyword("_ALPHATEST_ON");
            }
            else
            {
                mat.DisableKeyword("_ALPHATEST_ON");
            }

            if (alphaBlend)
            {
                mat.EnableKeyword("_ALPHABLEND_ON");
            }
            else
            {
                mat.DisableKeyword("_ALPHABLEND_ON");
            }

            if (alphaPreMul)
            {
                mat.EnableKeyword("_ALPHAPREMULTIPLY_ON");
            }
            else
            {
                mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            }
            
            mat.renderQueue = renderQueue;
        }

        public enum RenderingMode
        {
            Opaque,
            Cutout,
            Fade,
            Transparent
        }
    }
}