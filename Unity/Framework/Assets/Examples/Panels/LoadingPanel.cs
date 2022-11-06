using Framework.Core;
using UnityEngine;

namespace Examples
{
    public class LoadingOperation : Operation
    {
        private readonly CanvasGroup group;
        private float fadeTime;
        private float curTime;
        private int direction;

        public LoadingOperation(CanvasGroup group)
        {
            isDone = true;
            this.group = group;
            group.alpha = 0;
            group.blocksRaycasts = false;
        }
        
        public void FadeIn(float time = 0)
        {
            curTime = 0;
            direction = 1;
            group.alpha = 0;
            fadeTime = time;
            isDone = false;
            group.blocksRaycasts = true;
        }

        public void FadeOut(float time = 0)
        {
            fadeTime = time;
            curTime = fadeTime;
            direction = -1;
            group.alpha = 1;
            isDone = false;
            group.blocksRaycasts = true;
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
                group.alpha = curTime / fadeTime;
            }
            else
            {
                fadeTime = 0;
                curTime = 0;
                isDone = true;
                group.alpha = (direction + 1f) / 2;
                group.blocksRaycasts = false;
                InvokeComplete();
            }
        }
    }
    
    public class LoadingPanel : UI
    {
        private CanvasGroup group;
        public float defaultTime = 0.35f;
        private LoadingOperation operation;

        protected override void OnInit()
        {
            base.OnInit();
            group = transform.Find("Mask").GetComponent<CanvasGroup>();
            operation = new LoadingOperation(group);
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