// using UnityEngine;
//
// namespace Platformer.Common
// {
//     public class GameManager : MonoBehaviour
//     {
//         [Range(0, 10)] public float timeScale = 1;
//         [Range(1, 300)] public int frameRate = 100;
//         
//         private static GameManager instance;
//         public static GameManager Instance => instance;
//
//         private void Awake()
//         {
//             instance = this;
//             Time.timeScale = timeScale;
//             Application.targetFrameRate = frameRate;
//         }
//     }
// }