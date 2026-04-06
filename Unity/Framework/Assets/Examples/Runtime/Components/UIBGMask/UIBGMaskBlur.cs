using DG.Tweening;
using UnityEngine;

namespace Examples
{
    [RequireComponent(typeof(CameraCapture))]
    public class UIBGMaskBlur : UIBGMask
    {
        [SerializeField]
        protected  Color color = new Color(0.6f, 0.6f, 0.6f, 1f);

        [SerializeField]
        private Blur blur;

        [SerializeField]
        private float fadeTime;
        
        private CameraCapture cameraCapture;

        protected override void Awake()
        {
            base.Awake();
            cameraCapture = GetComponent<CameraCapture>();
        }

        public override void OnSetup(UIBGMaskHandler inHandler)
        {
            base.OnSetup(inHandler);
            cameraCapture.onCapturedEvent += OnCaptured;
        }
        
        public override void OnActive()
        {
            base.OnActive();
            cameraCapture.onCapturedEvent += OnCaptured;
            handler.image.color = Color.clear;
        }
        
        private void OnCaptured(RenderTexture texture)
        {
            blur.Run(texture);
            handler.image.texture = texture;
            handler.image.color = color;

            if (fadeTime > 0)
            {
                handler.canvasGroup.alpha = 0;
                handler.canvasGroup.DOFade(1, fadeTime);
            }
        }

        public override void OnDeactive()
        {
            handler.image.texture = null;
            handler.image.color = Color.white;
            handler.canvasGroup.alpha = 1;
            cameraCapture.onCapturedEvent -= OnCaptured;
            base.OnDeactive();
        }
    }
}