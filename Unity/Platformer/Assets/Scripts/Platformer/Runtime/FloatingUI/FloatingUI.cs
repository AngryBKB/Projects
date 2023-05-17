using UnityEngine;

namespace Platformer
{
    public class FloatingUI : MonoBehaviour
    {
        [SerializeField]
        private UpdateMethod updateMethod = UpdateMethod.LateUpdate;
        
        [SerializeField]
        private Transform target;

        [SerializeField]
        private Vector3 offset;

        [SerializeField]
        private Vector3 screenOffset;
   
        private Camera cameraCache;

        public virtual void OnCreate()
        {
            
        }

        public virtual void OnShow()
        {
            gameObject.SetActive(true);
        }

        public virtual void OnHide()
        {
            gameObject.SetActive(false);
        }
        
        public virtual void OnRemove()
        {
            Destroy(gameObject);
        }

        public void OnUpdate(float deltaTime)
        {
            if (cameraCache == null)
            {
                return;
            }
            
            Vector3 position = cameraCache.WorldToScreenPoint(target.position + offset) + (screenOffset - new Vector3(Screen.width / 2f, Screen.height / 2f, 0));
            transform.localPosition = position;
        }

        public UpdateMethod GetUpdateMethod()
        {
            return updateMethod;
        }

        public void SetUpdateMethod(UpdateMethod value)
        {
            updateMethod = value;
        }

        public Transform GetTarget()
        {
            return target;
        }

        public void SetTaret(Transform value)
        {
            target = value;
        }

        public Camera GetCamera()
        {
            return cameraCache;
        }

        public void SetCamera(Camera value)
        {
            cameraCache = value;
        }
    }
}