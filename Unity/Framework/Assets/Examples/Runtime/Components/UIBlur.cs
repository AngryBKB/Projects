using UnityEngine;

namespace Examples
{
    public class UIBlur : UICapture
    {
        [SerializeField]
        private Blur blur;

        protected override void OnCaptured(RenderTexture texture)
        {
            blur.Run(texture);
            rawImage.texture = texture;
        }
    }
}