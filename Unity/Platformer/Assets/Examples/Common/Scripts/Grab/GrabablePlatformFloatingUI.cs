using System.Collections;
using UnityEngine;

namespace Platformer.Example
{
    public class GrabablePlatformFloatingUI : FloatingUI
    {
        private CanvasGroup group;

        private void Awake()
        {
            group = GetComponent<CanvasGroup>();
            group.alpha = 0;
        }

        public override void OnCreate()
        {
            base.OnCreate();
            StartCoroutine(CreateCoroutine());
        }

        private IEnumerator CreateCoroutine()
        {
            const float time = 0.2f;
            var now = 0f;
            while (now < time)
            {
                now += Time.deltaTime;
                group.alpha = now / time;
                yield return null;
            }

            group.alpha = 1;
        }

        public override void OnRemove()
        {
            base.OnRemove();
            StopAllCoroutines();
            StartCoroutine(RemoveCoroutine());
        }

        private IEnumerator RemoveCoroutine()
        {
            const float time = 0.2f;
            var now = time;
            while (now > 0)
            {
                now -= Time.deltaTime;
                group.alpha = now / time;
                yield return null;
            }

            group.alpha = 0;
            Destroy(gameObject);
        }
    }
}