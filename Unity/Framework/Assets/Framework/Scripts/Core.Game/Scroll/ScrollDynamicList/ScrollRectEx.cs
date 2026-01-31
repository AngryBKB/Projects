using UnityEngine;
using UnityEngine.UI;

namespace Framework.Core.Game
{
    public class ScrollRectEx : ScrollRect {
        public void MoveContentPosition(Vector2 offset) {
            if (offset != Vector2.zero) {
                content.anchoredPosition += offset;
                m_ContentStartPosition += offset;

                var prevPosition = PrivateFieldAccessor.GetFieldValue<ScrollRect, Vector2>(this, "m_PrevPosition");
                PrivateFieldAccessor.SetFieldValue<ScrollRect, Vector2>(this, "m_PrevPosition", prevPosition + offset);
            }
        }
    }
}