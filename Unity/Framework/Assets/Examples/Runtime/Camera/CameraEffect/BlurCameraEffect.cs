using UnityEngine;

namespace Examples
{
    public class BlurCameraEffect : CameraEffect
    {
        [SerializeField]
        private Blur blur;
        
        public override void OnRender(RenderTexture src, RenderTexture dest)
        {
            blur.Run(src);
            Graphics.Blit(src, dest);
        }
    }
}