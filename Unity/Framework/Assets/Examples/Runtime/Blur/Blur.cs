using UnityEngine;

namespace Examples
{
    public abstract class Blur : ScriptableObject
    {
        public Shader shader;

        private Material cachedMaterial;

        public void Run(RenderTexture texture)
        {
            var material = GetRenderMaterial();
            if (material == null)
            {
                return;
            }

            OnBlur(texture, material);
        }

        protected abstract void OnBlur(RenderTexture texture, Material material);

        protected Material GetRenderMaterial()
        {
            if (cachedMaterial != null)
            {
                if (cachedMaterial.shader == shader)
                {
                    return cachedMaterial;
                }

                Destroy(cachedMaterial);
                cachedMaterial = null;
            }
            
            if (shader != null)
            {
                cachedMaterial = new Material(shader);
            }

            return cachedMaterial;
        }

        private void OnDestroy()
        {
            if (cachedMaterial != null)
            {
                Destroy(cachedMaterial);
            }
        }
    }
}