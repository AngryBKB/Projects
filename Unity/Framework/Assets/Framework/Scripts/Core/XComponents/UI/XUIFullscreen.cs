using UnityEngine;

namespace Framework.Core
{
    [DisallowMultipleComponent]
    public class XUIFullscreen : MonoBehaviour
    {
        private void Awake()
        {
            var rect = (RectTransform)transform;
            rect.sizeDelta = UIRoot.GetScreenSize();
        }
    }
}