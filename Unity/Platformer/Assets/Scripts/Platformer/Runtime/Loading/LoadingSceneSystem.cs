using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Platformer
{
    public class LoadingSceneSystem : MonoBehaviour
    {
        [SerializeField]
        private CanvasGroup back;

        [SerializeField]
        private CanvasGroup fader;

        [SerializeField]
        private CanvasGroup loading;

        [SerializeField]
        private Image fill;

        [SerializeField, Min(0)]
        private float fadeInDuration = 0.2f;

        [SerializeField, Min(0)]
        private float fadeOutDuration = 0.2f;

        [SerializeField, Min(0)]
        private float loadCompleteDelay = 0.5f;

        [SerializeField, Min(0)]
        private float fillSpeed = 2f;
        
        private float targetFill;

        private void Awake()
        {
            gameObject.SetActive(false);
            back.gameObject.SetActive(true);
            loading.gameObject.SetActive(true);
            fader.gameObject.SetActive(true);
        }

        public void LoadScene(string scene)
        {
            gameObject.SetActive(true);
            if (!string.IsNullOrEmpty(scene))
            {
                StartCoroutine(LoadingCoroutine(scene));
            }
        }

        private void Update()
        {
            var value = fill.fillAmount + Time.unscaledDeltaTime * fillSpeed;
            if (value > targetFill)
            {
                value = targetFill;
            }

            fill.fillAmount = value;
        }

        private IEnumerator LoadingCoroutine(string scene)
        {
            fill.fillAmount = 0;
            loading.alpha = 0;
            fader.alpha = 0;
            back.alpha = 0;
            targetFill = 0;
            
            yield return FadeCoroutine(fader, 0, 1, fadeInDuration);

            back.alpha = 1;
            fader.alpha = 0;
            loading.alpha = 1;
            
            var asyncOperation = SceneManager.LoadSceneAsync(scene, LoadSceneMode.Single);
            while (!asyncOperation.isDone)
            {
                targetFill = asyncOperation.progress;
                yield return null;
            }

            targetFill = 1;
            while (fill.fillAmount < targetFill)
            {
                yield return null;
            }

            if (loadCompleteDelay > 0)
            {
                yield return new WaitForSecondsRealtime(loadCompleteDelay);
            }

            yield return FadeCoroutine(fader, 0, 1, fadeOutDuration);

            loading.alpha = 0;
            back.alpha = 0;
            
            yield return FadeCoroutine(fader, 1, 0, fadeOutDuration);

            gameObject.SetActive(false);
        }

        private static IEnumerator FadeCoroutine(CanvasGroup target, float from, float to, float duration)
        {
            if (duration > 0)
            {
                target.alpha = from;
                float time = 0;
                while (time < duration)
                {
                    time += Time.unscaledDeltaTime;
                    target.alpha = Mathf.Lerp(from, to, time / duration);
                    yield return null;
                }
            }

            target.alpha = to;
        }
    }
}