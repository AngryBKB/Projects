using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;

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
        
        [SerializeField]
        private bool useOverrideSample = true;
        
        [SerializeField, Range(0.01f, 2)]
        public float overrideSample = 0.7f;
        
        private CameraCapture cameraCapture;

        protected override void Awake()
        {
            base.Awake();
            cameraCapture = GetComponent<CameraCapture>();
            if (useOverrideSample && cameraCapture != null)
            {
                cameraCapture.SetSample(overrideSample);
            }
        }

        public override void OnActive()
        {
            base.OnActive();
            handler.image.color = Color.clear;
            cameraCapture.onCapturedEvent += OnCaptured;
            cameraCapture.Recapture();
        }
        
        private void OnCaptured(RTHandle src)
        {
            blur.Run(src);

            handler.image.texture = src.rt;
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