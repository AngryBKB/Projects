using UnityEngine;
using UnityEngine.Rendering;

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

        protected override void OnBlur(CommandBuffer cmd, RTHandle src, Material material)
        {
            material.SetFloat(rangeId, range);
            var temps = new RenderTargetIdentifier[sampleCount + 1];
            temps[0] = new RenderTargetIdentifier(src);

            var instanceID = GetInstanceID();
            var width = src.rt.width / 2;
            var height = src.rt.height / 2;
            for (var i = 0; i < sampleCount - 1; i++)
            {
                width = Mathf.Max(1, width);
                height = Mathf.Max(1, height);
                
                var temp0 = temps[i];
                cmd.GetTemporaryRT(instanceID + i, width, height, 0, FilterMode.Bilinear);
                
                var temp1 = new RenderTargetIdentifier(instanceID + i);
                temps[i + 1] = temp1;

                cmd.Blit(temp0, temp1, material, 0);
                
                width /= 2;
                height /= 2;
            }

            for (var i = sampleCount - 1; i >= 1; i--)
            {
                var temp0 = temps[i];
                var temp1 = temps[i - 1];
                cmd.Blit(temp0, temp1, material, 1);
            }

            for (var i = 1; i < sampleCount; i++)
            {
                cmd.ReleaseTemporaryRT(instanceID + i - 1);
            }
        }
    }
}