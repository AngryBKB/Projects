using UnityEngine;

namespace Framework.Core.Game
{
    [DisallowMultipleComponent]
    public class XDontDestroy : MonoBehaviour
    {
        private void Awake()
        {
#if UNITY_EDITOR
            if (Application.isPlaying)
            {
                DontDestroyOnLoad(gameObject);
            }
#else
            DontDestroyOnLoad(gameObject);
#endif
        }
    }
}