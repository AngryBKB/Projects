using UnityEngine;

namespace Examples
{
    public abstract class CameraEffect : MonoBehaviour
    {
        [SerializeField]
        private CameraType cameraType = CameraType.UI;

        private void OnEnable()
        {
            CameraManager.AddEffect(cameraType, this);
        }

        public virtual void OnRender(RenderTexture src, RenderTexture dest)
        {
            
        }

        private void OnDisable()
        {
            CameraManager.RemoveEffect(cameraType, this);
        }
    }
}