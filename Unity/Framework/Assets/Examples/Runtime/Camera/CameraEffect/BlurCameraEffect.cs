using UnityEngine;
using UnityEngine.Rendering;

namespace Examples
{
    public class BlurCameraEffect : CameraEffect
    {
        [SerializeField]
        private Blur blur;
        
        public override void OnRender(CommandBuffer cmd, RTHandle src, RTHandle dest)
        {
            blur.Run(cmd, src);
            Blitter.BlitCameraTexture(cmd, src, dest);
        }
    }
}