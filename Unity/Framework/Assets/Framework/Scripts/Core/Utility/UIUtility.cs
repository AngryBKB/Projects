using UnityEngine;

namespace Framework.Core
{
    public static class UIUtility
    {
        public static void SetUIOffset(RectTransform transform, Vector4 offset)
        {
            transform.offsetMin = new Vector2(offset.x, offset.z);
            transform.offsetMax = new Vector2(-offset.y, -offset.w);
        }

        public static void SetFullScreen(RectTransform transform)
        {
            transform.sizeDelta = UIRoot.GetMatchedScreenSize();
        }
    }
}