using UnityEngine;
using UnityEngine.Rendering;

namespace Examples
{
    public abstract class Blur : ScriptableObject
    {
        public Shader shader;

        private Material cachedMaterial;

        public void Run(RTHandle src)
        {
            var cmd = CommandBufferPool.Get(nameof(Blur));
            Run(cmd, src);
            Graphics.ExecuteCommandBuffer(cmd);
            CommandBufferPool.Release(cmd);
        }
        
        public void Run(CommandBuffer cmd, RTHandle src)
        {
            var material = GetRenderMaterial();
            if (material == null)
            {
                return;
            }

            OnBlur(cmd, src, material);
        }

        protected abstract void OnBlur(CommandBuffer cmd, RTHandle src, Material material);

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

        protected virtual void OnDestroy()
        {
            if (cachedMaterial != null)
            {
                Destroy(cachedMaterial);
            }
        }
    }
}