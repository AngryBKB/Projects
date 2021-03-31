using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace Framework.Core
{
    public class XButton : Button
    {
        public bool enableSound = true;
        public string soundPath = "Audios/uiClickBtn";

        public override void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left || !IsActive() || !IsInteractable())
            {
                return;
            }

            if (enableSound)
            {
                AudioManager.Instance.PlayEffect(soundPath);
            }

#if UNITY_EDITOR
            UISystemProfilerApi.AddMarker("XButton.onClick", this);
#endif

            onClick.Invoke();
        }
    }
}