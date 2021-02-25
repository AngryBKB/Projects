using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace Framework.Core {
    public class XButton : Button {
        public string soundPath = "Audios/SimpleButton";
        public bool enableSound = true;
    
        public override void OnPointerClick(PointerEventData eventData) {
            if (eventData.button != PointerEventData.InputButton.Left || !IsActive() || !IsInteractable()) {
                return;
            }

            if (enableSound && !string.IsNullOrEmpty(soundPath)) {
                AudioManager.Instance.PlayEffect(soundPath);
            }

#if UNITY_EDITOR
            UISystemProfilerApi.AddMarker("XButton.onClick", this);
#endif
        
            onClick.Invoke();
        } 
    }
}