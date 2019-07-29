using UnityEngine.EventSystems;
using UnityEngine.UI;

public class XButton : Button {
    public string buttonSoundPath;
    
    public override void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
            return;
        
        if (!IsActive() || !IsInteractable())
            return;

        if (!string.IsNullOrEmpty(buttonSoundPath)) {
            AudioManager.Instance.PlayEffect(buttonSoundPath);
        }

        base.OnPointerClick(eventData);
    } 
}