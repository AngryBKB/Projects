using Framework.Core;
using UnityEngine;
using UnityEngine.Events;

namespace Examples
{
    public class UIBGMask : MonoBehaviour
    {
        [SerializeField]
        private UnityEvent onMaskClicked;

        private void OnEnable()
        {
            UIBGMaskManager.Add(this);
        }
        
        public void OnActive(RectTransform bg)
        {
            bg.SetParent(transform.parent);
            //bg.Identity();
            bg.SetSiblingIndex(transform.GetSiblingIndex());
        }

        public void OnDeactive(RectTransform bg)
        {
            
        }

        public void OnClicked()
        {
            if (onMaskClicked != null)
            {
                onMaskClicked.Invoke();
            }
        }

        private void OnDisable()
        {
            UIBGMaskManager.Remove(this);
        }
    }
}