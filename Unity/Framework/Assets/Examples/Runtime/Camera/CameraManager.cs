using System.Collections.Generic;
using Framework.Core;
using UnityEngine;

namespace Examples
{
    [RequireComponent(typeof(Camera))]
    public class CameraManager : MonoSingletonNoCreate<CameraManager>
    {
        public Camera main { get; private set; }
        private readonly List<CameraCapture> captures = new List<CameraCapture>();

        protected override void Awake()
        {
            base.Awake();
            main = GetComponent<Camera>();
        }

        private void OnRenderImage(RenderTexture src, RenderTexture dest)
        {
            Graphics.Blit(src, dest);

            foreach (var capture in captures)
            {
                if (capture.material == null)
                {
                    Graphics.Blit(src, capture.texture);
                }
                else
                {
                    Graphics.Blit(src, capture.texture, capture.material);
                }
                
                capture.SetResult();
            }
            
            captures.Clear();
        }

        public CameraCapture Capture()
        {
            return Capture(Screen.width, Screen.height);
        }

        public CameraCapture Capture(int width, int height)
        {
            var capture = new CameraCapture(width, height);
            captures.Add(capture);
            return capture;
        }
    }
}