using UnityEngine;

namespace Examples
{
    [CreateAssetMenu(menuName = "Examples/Blur/Dual", fileName = nameof(DualBlur))]
    public class DualBlur : Blur
    {
        [Range(0.01f, 10)]
        public float range = 1;

        [Range(1, 5)]
        public int sampleCount = 2;

        private static readonly int rangeId = Shader.PropertyToID("_Range");

        protected override void OnBlur(RenderTexture texture, Material material)
        {
            material.SetFloat(rangeId, range);
            var temps = new RenderTexture[sampleCount + 1];
            temps[0] = texture;
            
            var width = texture.width / 2;
            var height = texture.height / 2;
            for (var i = 0; i < sampleCount - 1; i++)
            {
                width = Mathf.Max(1, width);
                height = Mathf.Max(1, height);
                
                var temp0 = temps[i];
                var temp1 = RenderTexture.GetTemporary(width, height);
                temps[i + 1] = temp1;

                Graphics.Blit(temp0, temp1, material, 0);
                
                width /= 2;
                height /= 2;
            }

            for (var i = sampleCount - 1; i >= 1; i--)
            {
                var temp0 = temps[i];
                var temp1 = temps[i - 1];
                temp1.DiscardContents();
                Graphics.Blit(temp0, temp1, material, 1);
            }

            for (var i = 1; i < sampleCount; i++)
            {
                RenderTexture.ReleaseTemporary(temps[i]);
            }
        }
    }
}