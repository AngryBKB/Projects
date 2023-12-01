using UnityEngine;

namespace Examples
{
    public abstract class Blur : ScriptableObject
    {
        public Shader shader;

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
            if (shader != null)
            {
                return new Material(shader);
            }

            return null;
        }
    }
}