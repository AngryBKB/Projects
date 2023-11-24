using Framework.Core;
using UnityEngine;

namespace Examples
{
    public class CameraCapture : Operation
    {
        public RenderTexture texture;
        public Material material;

        public CameraCapture()
        {
            
        }

        public CameraCapture(int width, int height)
        {
            texture = RenderTexture.GetTemporary(width, height, 0);
        }

        public override void Dispose()
        {
            RenderTexture.ReleaseTemporary(texture);
            texture = null;
        }

        public void SetResult()
        {
            isDone = true;
            InvokeComplete();
        }
    }
}