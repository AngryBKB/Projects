using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Framework.Core {
    public class XButton : Button {
        public string buttonSoundPath = "Audios/SimpleButton";
        public bool enableButtonSound = true;
    
        public override void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left || !IsActive() || !IsInteractable()) {
                return;
            }

            if (enableButtonSound && !string.IsNullOrEmpty(buttonSoundPath)) {
                AudioManager.Instance.PlayEffect(buttonSoundPath);
            }

#if UNITY_EDITOR
            UISystemProfilerApi.AddMarker("XButton.onClick", this);
#endif
        
            onClick.Invoke();
        } 
    }
}