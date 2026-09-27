using UnityEngine;

namespace Examples
{
    public static class RenderTextureHelper
    {
        public static RenderTexture CreateRenderTextureWithMipTextures(Texture2D[] mipmaps, RenderTextureFormat format) {
            var mip0 = mipmaps[0];
            var descriptor = new RenderTextureDescriptor(mip0.width, mip0.height, format, 0, mipmaps.Length);
            descriptor.autoGenerateMips = false;
            descriptor.useMipMap = true;
            var rt = new RenderTexture(descriptor);
            rt.filterMode = mip0.filterMode;
            rt.Create();
            for (var i = 0; i < mipmaps.Length; i++) {
                Graphics.CopyTexture(mipmaps[i], 0, 0, rt, 0, i);
            }

            return rt;
        }

        public static RenderTexture CreateRenderTexture(int width, int height, RenderTextureFormat format) {
            var descriptor = new RenderTextureDescriptor(width, height, format, 0, 1);
            descriptor.autoGenerateMips = false;
            descriptor.useMipMap = false;
            descriptor.enableRandomWrite = true;
            var rt = new RenderTexture(descriptor);
            rt.filterMode = FilterMode.Point;
            rt.Create();
            return rt;
        }
    }
}