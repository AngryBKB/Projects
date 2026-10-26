using UnityEngine;

namespace Framework.Core.Game
{
    public class XCoroutineUpdater : MonoBehaviour
    {
        private void Awake()
        {
            XCoroutineManager.SetupInstance();
        }

        private void Update()
        {
            if (XCoroutineManager.hasInstance)
            {
                XCoroutineManager.Instance.Update(Time.deltaTime);
            }
        }
    }
}