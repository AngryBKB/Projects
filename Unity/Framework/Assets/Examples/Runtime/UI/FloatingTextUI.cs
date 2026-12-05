using UnityEngine;
using TMPro;
using UnityEngine.UI;
using DG.Tweening;
using Framework.Core.Game;

namespace Examples
{
    public class FloatingTextUI : UIBase
    {
        [SerializeField]
        private CanvasGroup canvasGroup;
        
        [SerializeField]
        private TextMeshProUGUI text;

        private Sequence sequence;
        private static FloatingTextUI instance;

        protected override void OnInit()
        {
            base.OnInit();
            instance = this;
            
            sequence = DOTween.Sequence();
            sequence.SetAutoKill(false);
            sequence.Append(canvasGroup.DOFade(1, 0.4f));
            sequence.Append(canvasGroup.DOFade(0, 0.5f).SetDelay(2f));
            sequence.Pause();
            
            canvasGroup.alpha = 0;
        }

        public static void ShowFloatingText(string txt)
        {
            if (instance != null)
            {
                instance.ShowFloatingTextInternal(txt);
            }
        }

        public static void ShowFloatingTextByKey(string key)
        {
            ShowFloatingText(GameContext.localization.Get(key));
        }

        private void ShowFloatingTextInternal(string txt)
        {
            text.text = txt;

            canvasGroup.alpha = 0;
            sequence.Restart();
        }

        private void OnDestroy()
        {
            if (sequence != null)
            {
                sequence.Kill();
                sequence = null;
            }
            
            instance = null;
        }
    }
}