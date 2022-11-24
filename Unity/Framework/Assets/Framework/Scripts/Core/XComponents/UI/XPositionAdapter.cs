// using UnityEngine;
//
// namespace Framework.Core
// {
//     [RequireComponent(typeof(RectTransform))]
//     public class XPositionAdapter : MonoBehaviour
//     {
//         private void Awake()
//         {
//             var rectTransform = transform as RectTransform;
// #if UNITY_EDITOR
//             if (Application.isPlaying && Game.Instance.isStarted)
//             {
//                 var offset = GameEntry.ui.offset;
//                 var offsetV = (offset.w - offset.z) / 2;
//                 rectTransform.localPosition = new Vector3(0, offsetV, 0);
//             }
// #else
//             if (Game.Instance.isStarted)
//             {
//                 var offset = GameEntry.ui.offset;
//                 var offsetV = (offset.w - offset.z) / 2;
//                 rectTransform.localPosition = new Vector3(0, offsetV, 0);
//             }
// #endif
//         }
//     }
// }