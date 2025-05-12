using System.Collections;
using Framework.Core;
using Framework.GameplayTags;
using UnityEngine;
using UnityEngine.UI;

namespace Examples
{
    public class RPGTipsView : MonoSingleton<RPGTipsView>
    {
        public GameObject tipGo;
        public Text tipText;
        public float showTime = 3;

        private Coroutine coroutine;
        private WaitForSeconds waitForSeconds;

        protected override void Init()
        {
            waitForSeconds = new WaitForSeconds(showTime);
            tipGo.SetActive(false);
        }

        public void ShowTip(GameplayTagContainer gameplayTagContainer)
        {
            foreach (var gameplayTag in gameplayTagContainer)
            {
                if (RPGSystemGlobals.Get().GetGameplayTagUI(gameplayTag, out var gameplayTagUI))
                {
                    if (coroutine != null)
                    {
                        StopCoroutine(coroutine);
                    }
                
                    coroutine = StartCoroutine(ShowTip(gameplayTagUI.failure));
                    break;
                }
            }
        }
        
        public IEnumerator ShowTip(string tip)
        {
            tipGo.SetActive(true);
            tipText.text = tip;
            yield return waitForSeconds;
            
            tipGo.SetActive(false);
        }
    }
}