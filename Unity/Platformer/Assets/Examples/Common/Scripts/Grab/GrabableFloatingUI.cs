using System;
using System.Collections;
using UnityEngine;

namespace Platformer.Example
{
    public class GrabableFloatingUI : FloatingUI
    {
        private CanvasGroup group;

        private void Awake()
        {
            group = GetComponent<CanvasGroup>();
            group.alpha = 0;
        }

        public override void OnShow()
        {
            base.OnShow();
            StopAllCoroutines();
            StartCoroutine(FadeCoroutine(0, 1, 0.2f));
        }

        public override void OnHide()
        {
            StopAllCoroutines();
            StartCoroutine(FadeCoroutine(1, 0, 0.2f, () => base.OnHide()));
        }

        private IEnumerator FadeCoroutine(float from, float to, float duration, Action action = null)
        {
            if (duration > 0)
            {
                var time = Mathf.Abs((group.alpha - from) / (to - from)) * duration;
                time = Mathf.Max(time, 0);
                while (time < duration)
                {
                    time += Time.unscaledDeltaTime;
                    group.alpha = Mathf.Lerp(from, to, time / duration);
                    yield return null;
                }
            }

            group.alpha = to;
            action?.Invoke();
        }
    }
}