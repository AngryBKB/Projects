using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

namespace Platformer
{
    public class UISystem : MonoBehaviour
    {
        [SerializeField]
        private EventSystem eventSystem;
        
        [SerializeField]
        private InputSystemUIInputModule inputModule;
        
        [SerializeField]
        private Camera uiCamera;

        [SerializeField]
        private Canvas canvas;

        public T CreateUI<T>(Controller controller, string path) where T : UI
        {
            return CreateUI(controller, path) as T;
        }
        
        public UI CreateUI(Controller controller, string path)
        {
            var prefab = Resources.Load<GameObject>(path);
            if (prefab != null)
            {
                var go = Instantiate(prefab, canvas.transform, false);
                var t = go.GetComponent<UI>();
                if (t == null)
                {
                    Destroy(go);
                    return null;
                }

                t.SetOwner(controller);
                return t;
            }

            return null;
        }
        
        public void SetSelectedGameObject(GameObject go)
        {
            if (eventSystem != null)
            {
                eventSystem.SetSelectedGameObject(go);
            }
        }
        
        public Canvas GetCanvas()
        {
            return canvas;
        }
    }
}