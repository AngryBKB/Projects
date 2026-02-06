using Framework.Core;
using UnityEngine;

namespace Examples
{
    public class FadingOperation : Operation
    {
        private readonly CanvasRenderer renderer;
        private float fadeTime;
        private float curTime;
        private int direction;

        public FadingOperation(CanvasRenderer renderer)
        {
            this.renderer = renderer;
            renderer.SetAlpha(0);
            renderer.gameObject.SetActive(false);
        }
        
        public void FadeIn(float time)
        {
            curTime = 0;
            direction = 1;
            fadeTime = time;
            isDone = false;
            renderer.SetAlpha(0);
            renderer.gameObject.SetActive(true);
        }

        public void FadeOut(float time)
        {
            fadeTime = time;
            direction = -1;
            curTime = fadeTime;
            isDone = false;
            renderer.SetAlpha(1);
            renderer.gameObject.SetActive(true);
        }

        public void Update()
        {
            if (isDone)
            {
                return;
            }
            
            if (curTime >= 0 && curTime <= fadeTime && fadeTime != 0)
            {
                curTime += Time.deltaTime * direction;
                renderer.SetAlpha(curTime / fadeTime);
            }
            else
            {
                fadeTime = 0;
                curTime = 0;
                isDone = true;
                
                if (direction == -1)
                {
                    renderer.SetAlpha(0);
                    renderer.gameObject.SetActive(false);
                }
                else
                {
                    renderer.SetAlpha(1);
                }
                
                InvokeComplete();
            }
        }
    }
    
    public class FadingUI : UIBase
    {
        [Min(0.001f)]
        public float defaultTime = 0.35f;
        private FadingOperation operation;

        protected override void OnInit()
        {
            base.OnInit();
            var canvasRenderer = transform.Find("Mask").GetComponent<CanvasRenderer>();
            operation = new FadingOperation(canvasRenderer);
            canvasRenderer.gameObject.SetActive(false);
        }

        public Operation FadeIn(float time = 0)
        {
            if (time <= 0)
            {
                time = defaultTime;
            }

            operation.FadeIn(time);
            return operation;
        }

        public Operation FadeOut(float time = 0)
        {
            if (time <= 0)
            {
                time = defaultTime;
            }

            operation.FadeOut(time);
            return operation;
        }

        private void Update()
        {
            operation.Update();
        }
    }
}