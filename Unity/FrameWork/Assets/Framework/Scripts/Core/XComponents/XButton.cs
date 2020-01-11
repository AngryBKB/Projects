using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Framework.Core {
    public class XButton : Button {
        public string buttonSoundPath = "Audios/SimpleButton";
    
        public override void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left)
                return;
        
            if (!IsActive() || !IsInteractable())
                return;

            if (!string.IsNullOrEmpty(buttonSoundPath)) {
                AudioManager.Instance.PlayEffect(buttonSoundPath);
            }

#if UNITY_EDITOR
            UISystemProfilerApi.AddMarker("Button.onClick", this);
#endif
        
            onClick.Invoke();
        } 
    }
}