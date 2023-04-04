using Platformer;
using UnityEngine;

namespace Platformer.Example
{
    public class StandardFadable : Fadable
    {
        protected override void Start()
        {
            base.Start();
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

        protected override void UpdateMaterial()
        {
            base.UpdateMaterial();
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