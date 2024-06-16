using UnityEngine;

namespace Framework.Core
{
    public class UIFullscreen : MonoBehaviour
    {
        private void Awake()
        {
            var rect = (RectTransform)transform;
            rect.sizeDelta = UIRoot.GetScreenSize();
        }
    }
}