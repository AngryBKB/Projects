using UnityEngine;

namespace Examples
{
    public class GrayCameraEffect : CameraEffect
    {
        [SerializeField]
        protected Shader shader;
        
        [SerializeField, Range(0, 1)]
        private float r = 0.21f;

        [SerializeField, Range(0, 1)]
        private float g = 0.71f;

        [SerializeField, Range(0, 1)]
        private float b = 0.08f;

        private static readonly int rgbId = Shader.PropertyToID("_RGB");
        
        private Material material;

        public Material GetRenderMaterial()
        {
            if (shader != null)
            {
                if (material == null || material.shader != shader)
                {
                    material = new Material(shader);
                }
            }
            else
            {
                material = null;
            }

            return material;
        }
        
        public override void OnRender(RenderTexture src, RenderTexture dest)
        {
            var mat = GetRenderMaterial();
            if (mat == null)
            {
                Graphics.Blit(src, dest);
            }
            else
            {
                mat.SetVector(rgbId, new Vector4(r, g, b, 0));
                Graphics.Blit(src, dest, mat);
            }
        }
    }
}