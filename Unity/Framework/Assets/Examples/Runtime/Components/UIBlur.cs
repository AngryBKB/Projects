using UnityEngine;
using UnityEngine.Rendering;

namespace Examples
{
    public class UIBlur : UICapture
    {
        [SerializeField]
        private Blur blur;

        protected override void OnCaptured(RTHandle src)
        {
            blur.Run(src);
            rawImage.texture = src.rt;
        }
    }
}