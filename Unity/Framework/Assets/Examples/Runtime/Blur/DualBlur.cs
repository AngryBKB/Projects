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
        // 专属名字，避开 Blitter 共享 MaterialPropertyBlock 对 _BlitTexture/_BlitTextureSize 的覆盖
        private static readonly int blurSourceId = Shader.PropertyToID("_BlurSource");
        private static readonly int blurTexelId = Shader.PropertyToID("_BlurTexelSize");
        private static readonly Vector4 identityScaleBias = new Vector4(1, 1, 0, 0);

        private static Vector4 TexelOf(Vector4 size)
        {
            return new Vector4(1f / size.x, 1f / size.y, 0f, 0f);
        }

        protected override void OnBlur(CommandBuffer cmd, RTHandle src, Material material)
        {
            material.SetFloat(rangeId, range);

            var blurParams = new BlurParam[sampleCount + 1];
            blurParams[0] = new BlurParam(src.nameID, new Vector4(src.rt.width, src.rt.height));

            var instanceID = GetInstanceID();
            var width = Mathf.Max(1, src.rt.width / 2);
            var height = Mathf.Max(1, src.rt.height / 2);

            // 下采样
            for (var i = 0; i < sampleCount - 1; i++)
            {
                var id = instanceID + i;
                cmd.GetTemporaryRT(id, width, height, 0, FilterMode.Bilinear);

                var blurParam = new BlurParam(new RenderTargetIdentifier(id), new Vector4(width, height));
                blurParams[i + 1] = blurParam;

                cmd.SetGlobalTexture(blurSourceId, blurParams[i].identifier);
                cmd.SetGlobalVector(blurTexelId, TexelOf(blurParams[i].size));
                cmd.SetRenderTarget(blurParams[i + 1].identifier);
                Blitter.BlitTexture(cmd, blurParams[i].identifier, identityScaleBias, material, 0);

                width = Mathf.Max(1, width / 2);
                height = Mathf.Max(1, height / 2);
            }

            // 上采样
            for (var i = sampleCount - 1; i >= 1; i--)
            {
                cmd.SetGlobalTexture(blurSourceId, blurParams[i].identifier);
                cmd.SetGlobalVector(blurTexelId, TexelOf(blurParams[i].size));
                cmd.SetRenderTarget(blurParams[i - 1].identifier);
                Blitter.BlitTexture(cmd, blurParams[i].identifier, identityScaleBias, material, 1);
            }

            for (var i = 1; i < sampleCount; i++)
            {
                cmd.ReleaseTemporaryRT(instanceID + i - 1);
            }
        }
    }

    public readonly struct BlurParam
    {
        public readonly RenderTargetIdentifier identifier;
        public readonly Vector4 size;

        public BlurParam(RenderTargetIdentifier identifier, Vector4 size)
        {
            this.identifier = identifier;
            this.size = size;
        }
    }
}
