using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace Framework.Core.Game
{
    public class XButton : Button
    {
        public bool enableSound = true;
        public int soundID = 2;

        public override void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left || !IsActive() || !IsInteractable())
            {
                return;
            }

            if (enableSound)
            {
                GameContext.sound.PlaySound(soundID);
            }

#if UNITY_EDITOR
            UISystemProfilerApi.AddMarker("XButton.onClick", this);
#endif

            onClick.Invoke();
        }
    }
}