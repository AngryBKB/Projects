using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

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
        // 专属名，避开 Blitter 共享 MaterialPropertyBlock 对标准 _BlitTextureSize 的覆盖
        private static readonly int blurSizeId = Shader.PropertyToID("_BlurTextureSize");

        // 金字塔各级 RT（不含 src）
        private RTHandle[] m_Pyramid;

        // 传纹理尺寸 (w,h)，shader 用 rcp 得到 texel (1/w,1/h)
        private static Vector4 SizeOf(RTHandle rt)
        {
            return new Vector4(rt.rt.width, rt.rt.height, 0f, 0f);
        }

        protected override void OnBlur(CommandBuffer cmd, RTHandle src, Material material)
        {
            material.SetFloat(rangeId, range);

            var levels = Mathf.Max(0, sampleCount - 1);
            EnsurePyramid(src, levels);

            var source = src;
            // 下采样
            for (var i = 0; i < levels; i++)
            {
                var dst = m_Pyramid[i];
                cmd.SetGlobalVector(blurSizeId, SizeOf(source));
                Blitter.BlitCameraTexture(cmd, source, dst, material, 0);
                source = dst;
            }

            // 上采样（最后一级写回 src）
            for (var i = levels - 1; i >= 0; i--)
            {
                var dst = i == 0 ? src : m_Pyramid[i - 1];
                cmd.SetGlobalVector(blurSizeId, SizeOf(source));
                Blitter.BlitCameraTexture(cmd, source, dst, material, 1);
                source = dst;
            }
        }

        private void EnsurePyramid(RTHandle src, int levels)
        {
            if (m_Pyramid == null || m_Pyramid.Length != levels)
            {
                ReleasePyramid();
                if (levels > 0)
                {
                    m_Pyramid = new RTHandle[levels];
                }
            }

            if (levels == 0)
            {
                return;
            }

            var desc = src.rt.descriptor;
            desc.depthBufferBits = 0;
            var w = src.rt.width;
            var h = src.rt.height;
            // name 参与 RTHandle 资源池的复用 key，带上实例 id 避免多个 DualBlur 资产共享同一组 RT
            var namePrefix = $"DualBlur{GetInstanceID()}_";
            for (var i = 0; i < levels; i++)
            {
                w = Mathf.Max(1, w / 2);
                h = Mathf.Max(1, h / 2);
                desc.width = w;
                desc.height = h;
                RenderingUtils.ReAllocateIfNeeded(ref m_Pyramid[i], desc, FilterMode.Bilinear, TextureWrapMode.Clamp, name: namePrefix + i);
            }
        }

        private void ReleasePyramid()
        {
            if (m_Pyramid == null)
            {
                return;
            }
            
            foreach (var rt in m_Pyramid)
            {
                if (rt != null)
                {
                    rt.Release();
                }
            }
            
            m_Pyramid = null;
        }

        protected override void OnDestroy()
        {
            ReleasePyramid();
            base.OnDestroy();
        }
    }
}
